using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AlchemyStars.Avalonia;

public sealed partial class MainWindow : Window
{
    private bool waitingForMergerShutdown;
    private readonly List<ModelMergerPreviewWindow> mergerPreviews = [];
    public MainWindow()
    {
        InitializeComponent();
        ModelMergerWorkspace.PreviewRequested += path =>
        {
            var preview = new ModelMergerPreviewWindow(path, ModelMergerWorkspace.Language);
            mergerPreviews.Add(preview);
            preview.Closed += (_, _) => mergerPreviews.Remove(preview);
            preview.Show(this);
        };
        ModelMergerWorkspace.LanguageChanged += language =>
        {
            foreach (var preview in mergerPreviews) preview.UpdateLanguage(language);
        };
        InitializeAccessibility();
        AddHandler(KeyDownEvent, WindowKeyDown, RoutingStrategies.Tunnel);
        PropertyChanged += (_, e) =>
        {
            if (e.Property == WindowStateProperty)
                WindowZoomIcon.Kind = WindowState == WindowState.Maximized ? "window-restore" : "window-maximize";
        };
        SizeChanged += (_, _) => KeepEditorsWithinWindow();
    }

    private void KeepEditorsWithinWindow()
    {
        // Fixed side panes need to give space back after a user narrows the window.
        // Keep the center usable without discarding the user's normal splitter positions.
        if (ClientSize.Width < MinWidth) return;
        var navigationWidth = ClientSize.Width < 1180 ? 56 : 172;
        ShellGrid.ColumnDefinitions[0].Width = new GridLength(navigationWidth);
        Classes.Set("compact", navigationWidth == 56);
        // Leave room for the page margins and vertical scrollbar at narrow widths.
        SettingsContent.MaxWidth = Math.Min(1080, ClientSize.Width - navigationWidth - 44);
        AboutContent.MaxWidth = Math.Min(900, ClientSize.Width - navigationWidth - 76);
        foreach (var editor in new[] { AnimationEditor, PartsEditor, DualWorkspace.EditorGrid })
        {
            var columns = editor.ColumnDefinitions;
            var overflow = columns[0].Width.Value + columns[4].Width.Value
                - (ClientSize.Width - navigationWidth - 8 - columns[2].MinWidth);
            if (overflow <= 0) continue;
            var libraryReduction = Math.Min(overflow, columns[0].Width.Value - columns[0].MinWidth);
            columns[0].Width = new GridLength(columns[0].Width.Value - libraryReduction);
            columns[4].Width = new GridLength(Math.Max(columns[4].MinWidth, columns[4].Width.Value - overflow + libraryReduction));
        }
    }

    private void RestoreLayoutClick(object? sender, RoutedEventArgs e)
    {
        foreach (var editor in new[] { AnimationEditor, PartsEditor })
        {
            editor.ColumnDefinitions[0].Width = new GridLength(240);
            editor.ColumnDefinitions[4].Width = new GridLength(320);
        }
        AnimationEditor.RowDefinitions[0].Height = new GridLength(3, GridUnitType.Star);
        AnimationEditor.RowDefinitions[2].Height = new GridLength(2, GridUnitType.Star);
        DualWorkspace.EditorGrid.ColumnDefinitions[0].Width = new GridLength(240);
        DualWorkspace.EditorGrid.ColumnDefinitions[4].Width = new GridLength(320);
        KeepEditorsWithinWindow();
    }

    public MainWindowViewModel InitializeWorkspace(
        IAnimationExportEngine engine,
        WorkspaceProjectStore projectStore,
        ApplicationPreferencesStore preferences,
        Func<Uri, Task<bool>>? externalUriLaunch = null)
    {
        var viewModel = new MainWindowViewModel(
            engine,
            projectStore,
            preferences,
            new AvaloniaFilePickerAdapter(this, preferences, externalUriLaunch));
        DataContext = viewModel;
        InitializeShortcuts();
        Closing += (_, eventArgs) =>
        {
            if (viewModel.IsUpdateHandoffInProgress) eventArgs.Cancel = true;
            if (ModelMergerWorkspace.HasActiveTasks)
            {
                eventArgs.Cancel = true;
                if (!waitingForMergerShutdown) _ = CloseAfterMergerAsync();
            }
        };
        EventHandler appearanceChanged = (_, _) => viewModel.RefreshAppearanceLabel();
        ActualThemeVariantChanged += appearanceChanged;
        Closed += (_, _) => ActualThemeVariantChanged -= appearanceChanged;
        Closed += (_, _) => viewModel.Dispose();
        viewModel.PropertyChanged += (_, eventArgs) =>
        {
            if (eventArgs.PropertyName == nameof(MainWindowViewModel.SelectedLayer) && viewModel.SelectedLayer is { } selectedLayer)
                Dispatcher.UIThread.Post(() =>
                {
                    if (!ReferenceEquals(viewModel.SelectedLayer, selectedLayer)) return;
                    SelectedLayerSection.IsExpanded = true;
                    SelectedLayerSection.UpdateLayout();
                    SelectedLayerSection.BringIntoView();
                }, DispatcherPriority.Loaded);
            if (eventArgs.PropertyName is nameof(MainWindowViewModel.IsDialogOpen) or nameof(MainWindowViewModel.IsBusy))
                UpdateOverlayFocus();
        };
        return viewModel;
    }

    private MainWindowViewModel ViewModel => (MainWindowViewModel)DataContext!;
    private async void ChooseUnifiedOutputDirectoryClick(object? sender, RoutedEventArgs e) => await ViewModel.ChooseUnifiedOutputDirectoryAsync();
    private void ClearUnifiedOutputDirectoryClick(object? sender, RoutedEventArgs e) => ViewModel.ClearUnifiedOutputDirectory();
    private async void ChooseSavedArmsClick(object? sender, RoutedEventArgs e) => await ViewModel.ChooseSavedArmsAsync();
    private void ForgetSavedArmsClick(object? sender, RoutedEventArgs e) => ViewModel.ForgetSavedArms();
    private async void CheckUpdateClick(object? sender, RoutedEventArgs e) => await ViewModel.CheckForUpdatesAsync(false);
    private async void DownloadUpdateClick(object? sender, RoutedEventArgs e) => await ViewModel.DownloadUpdateAsync();
    private async void InstallUpdateClick(object? sender, RoutedEventArgs e)
    {
        if (!ViewModel.CanInstallUpdate) return;
        await ModelMergerWorkspace.ShutdownAsync();
        await ViewModel.InstallUpdateAsync();
    }

    private async Task CloseAfterMergerAsync()
    {
        waitingForMergerShutdown = true;
        try { await ModelMergerWorkspace.ShutdownAsync(); Close(); }
        finally { waitingForMergerShutdown = false; }
    }
    private void SkipUpdateClick(object? sender, RoutedEventArgs e) => ViewModel.SkipUpdate();
    private void CancelUpdateClick(object? sender, RoutedEventArgs e) => ViewModel.CancelUpdate();
    private void ToggleAppearanceClick(object? sender, RoutedEventArgs e) => ViewModel.ToggleAppearance();
    private async void ImportThemeClick(object? sender, RoutedEventArgs e) => await ImportAppearanceAsync(false);
    private async void ImportIconsClick(object? sender, RoutedEventArgs e) => await ImportAppearanceAsync(true);
    private void ResetThemeClick(object? sender, RoutedEventArgs e) => ResetAppearance(false);
    private void ResetIconsClick(object? sender, RoutedEventArgs e) => ResetAppearance(true);

    private async Task ImportAppearanceAsync(bool icons)
    {
        try
        {
            var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = icons ? ViewModel.Text.ImportIcons : ViewModel.Text.ImportTheme,
                AllowMultiple = false,
                FileTypeFilter = [new FilePickerFileType(icons ? "PNG icon pack" : "Alchemy Stars theme") { Patterns = icons ? ["*.zip"] : ["*.json"] }],
            });
            if (files.Count == 0) return;
            var path = files[0].TryGetLocalPath() ?? throw new IOException("Select a local file.");
            ViewModel.ImportAppearance(path, icons);
        }
        catch (Exception error) { ViewModel.ReportAppearanceError(error); }
    }

    private void ResetAppearance(bool icons)
    {
        try { ViewModel.ResetCustomAppearance(icons); }
        catch (Exception error) { ViewModel.ReportAppearanceError(error); }
    }

    internal void VerifyToolbarLayout()
    {
        UpdateLayout();
        var titleOrigin = ProductTitle.TranslatePoint(default, this)
            ?? throw new InvalidOperationException("Product title is not attached.");
        var shellOrigin = ShellGrid.TranslatePoint(default, this)
            ?? throw new InvalidOperationException("The workspace shell is not attached.");
        var shellCenter = shellOrigin.X + ShellGrid.Bounds.Width / 2;
        var expectedTitleX = CaptionGlyph.IsEffectivelyVisible
            ? shellOrigin.X + 42
            : shellCenter - ProductTitle.Bounds.Width / 2;
        if (ProductTitle.Text != ViewModel.Text.ProductName || titleOrigin.Y > 16
            || Math.Abs(titleOrigin.X - expectedTitleX) > 1)
            throw new InvalidOperationException(
                $"Product title is misplaced: text='{ProductTitle.Text}', " +
                $"expected='{ViewModel.Text.ProductName}', origin={titleOrigin}, size={ProductTitle.Bounds.Size}, shell={ShellGrid.Bounds}.");
        foreach (var button in new[] { CloseCaptionButton, MainExportButton })
        {
            if (!button.IsEffectivelyVisible) continue;
            var right = button.TranslatePoint(new Point(button.Bounds.Width, 0), this)?.X;
            if (right is null || right > ClientSize.Width + 1)
                throw new InvalidOperationException($"The command '{button.Name}' exceeds the window width: {right} > {ClientSize.Width}.");
        }
        var buttons = this.GetVisualDescendants().OfType<Button>().Where(button => button.Classes.Contains("toolbar")).ToArray();
        if (buttons.Length != 4) throw new InvalidOperationException("The project toolbar must expose four commands.");
        foreach (var button in buttons)
        {
            if (!button.IsEffectivelyVisible) continue; // Model merger has its own task toolbar.
            var themedIcon = button.GetVisualDescendants().OfType<ThemedIcon>().SingleOrDefault();
            if (themedIcon is not null)
            {
                var iconOrigin = themedIcon.TranslatePoint(default, button)
                    ?? throw new InvalidOperationException("Toolbar theme icon is not attached to its button.");
                if (!themedIcon.HasLegacyBitmap || button.Bounds.Width < 44 || button.Bounds.Height < 44
                    || themedIcon.Bounds.Width < themedIcon.Width || themedIcon.Bounds.Height < themedIcon.Height
                    || iconOrigin.X < 2 || iconOrigin.Y < 2
                    || iconOrigin.X + themedIcon.Bounds.Width > button.Bounds.Width - 2
                    || iconOrigin.Y + themedIcon.Bounds.Height > button.Bounds.Height - 2)
                    throw new InvalidOperationException("A toolbar theme icon or hit target is clipped.");
                continue;
            }
            var productIcon = button.GetVisualDescendants().OfType<Image>().SingleOrDefault();
            if (productIcon is not null)
            {
                var imageOrigin = productIcon.TranslatePoint(default, button)
                    ?? throw new InvalidOperationException("Toolbar image is not attached to its button.");
                if (productIcon.Source is null || button.Bounds.Width < 44 || button.Bounds.Height < 44
                    || productIcon.Bounds.Width < productIcon.Width || productIcon.Bounds.Height < productIcon.Height
                    || imageOrigin.X < 2 || imageOrigin.Y < 2
                    || imageOrigin.X + productIcon.Bounds.Width > button.Bounds.Width - 2
                    || imageOrigin.Y + productIcon.Bounds.Height > button.Bounds.Height - 2)
                    throw new InvalidOperationException("A toolbar image or hit target is clipped.");
                continue;
            }
            var glyph = button.GetVisualDescendants().OfType<global::Avalonia.Controls.Shapes.Path>().Single();
            var ink = glyph.Data!.Bounds.Inflate(glyph.StrokeThickness / 2);
            var origin = glyph.TranslatePoint(default, button)
                ?? throw new InvalidOperationException("Toolbar glyph is not attached to its button.");
            if (button.Bounds.Width < 44 || button.Bounds.Height < 44
                || ink.Left < 0 || ink.Top < 0 || ink.Right > glyph.Width || ink.Bottom > glyph.Height
                || glyph.Bounds.Width < glyph.Width || glyph.Bounds.Height < glyph.Height
                || origin.X + ink.Left < 2 || origin.Y + ink.Top < 2
                || origin.X + ink.Right > button.Bounds.Width - 2 || origin.Y + ink.Bottom > button.Bounds.Height - 2)
                throw new InvalidOperationException("A toolbar icon or hit target is clipped.");
        }
        VerifyContextMenuLocalization(AnimationDropZone, ViewModel.Text.ImportAnimationsMenu);
        VerifyContextMenuLocalization(LayerDropZone, ViewModel.Text.ImportLayersMenu);
        VerifyContextMenuLocalization(PartDropZone, ViewModel.Text.ImportPartsMenu);
        foreach (var preview in this.GetVisualDescendants().OfType<CastPreviewView>())
            preview.VerifyContextMenuLocalization();
    }

    private static void VerifyContextMenuLocalization(Control target, string expected)
    {
        var menu = target.ContextMenu ?? throw new InvalidOperationException("A workspace context menu is missing.");
        menu.Open(target);
        var item = menu.Items.OfType<MenuItem>().Single();
        var actual = item.Header?.ToString();
        menu.Close();
        if (!string.Equals(actual, expected, StringComparison.Ordinal))
            throw new InvalidOperationException($"A workspace context menu is not localized: '{actual}'.");
    }

    private void NewProjectClick(object? sender, RoutedEventArgs e) => ViewModel.NewProject();
    private void WindowCloseClick(object? sender, RoutedEventArgs e) => Close();
    private void WindowMinimizeClick(object? sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;
    private void WindowZoomClick(object? sender, RoutedEventArgs e) => ToggleWindowZoom();
    private void ToggleWindowZoom() => WindowState = WindowState == WindowState.Maximized
        ? WindowState.Normal : WindowState.Maximized;

    private void TitleBarPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        if (e.Source is Visual source && source.GetVisualAncestors().Prepend(source).Any(v => v is Button)) return;
        if (e.ClickCount == 2) ToggleWindowZoom();
        else BeginMoveDrag(e);
        e.Handled = true;
    }
    private async void OpenProjectClick(object? sender, RoutedEventArgs e) => await ViewModel.OpenProjectAsync();
    private async void SaveProjectClick(object? sender, RoutedEventArgs e) => await ViewModel.SaveProjectAsync(false);
    private async void SaveProjectAsClick(object? sender, RoutedEventArgs e) => await ViewModel.SaveProjectAsync(true);
    private async void ExportClick(object? sender, RoutedEventArgs e) => await ViewModel.ExportAsync();
    private async void BuildPreviewClick(object? sender, RoutedEventArgs e) => await ViewModel.BuildPreviewAsync();
    private async void OpenPreviewClick(object? sender, RoutedEventArgs e) => await ViewModel.OpenPreviewAsync();
    private async void AddAnimationClick(object? sender, RoutedEventArgs e) => await ViewModel.AddAnimationsAsync();
    private async void AddPartClick(object? sender, RoutedEventArgs e) => await ViewModel.AddPartsAsync();
    private async void ExportBoundModelClick(object? sender, RoutedEventArgs e) => await ViewModel.ExportBoundModelAsync();
    private async void AddLayerClick(object? sender, RoutedEventArgs e) => await ViewModel.AddLayersAsync();
    private void RemoveAnimationClick(object? sender, RoutedEventArgs e) => ViewModel.RemoveSelectedAnimation();
    private void GenerateSprintBatchClick(object? sender, RoutedEventArgs e) => ViewModel.GenerateSprintBatch();
    private async void SharedBaseBatchClick(object? sender, RoutedEventArgs e)
    {
        try { await ViewModel.AddSharedBaseBatchAsync(); }
        catch (Exception error) { ViewModel.ReportSharedBaseBatchError(error); }
    }
    private void RemovePartClick(object? sender, RoutedEventArgs e) => ViewModel.RemoveSelectedPart();
    private void RemoveLayerClick(object? sender, RoutedEventArgs e) => ViewModel.RemoveSelectedLayer();
    private void MovePartUpClick(object? sender, RoutedEventArgs e) => ViewModel.MoveSelectedPart(-1);
    private void MovePartDownClick(object? sender, RoutedEventArgs e) => ViewModel.MoveSelectedPart(1);
    private void MoveLayerUpClick(object? sender, RoutedEventArgs e) => ViewModel.MoveSelectedLayer(-1);
    private void MoveLayerDownClick(object? sender, RoutedEventArgs e) => ViewModel.MoveSelectedLayer(1);
    private async void BrowseAnimationClick(object? sender, RoutedEventArgs e) { if (ViewModel.SelectedAnimation is { } item) await ViewModel.ReplaceAnimationSourceAsync(item); }
    private async void BrowsePartClick(object? sender, RoutedEventArgs e) { if (ViewModel.SelectedPart is { } item) await ViewModel.ReplacePartSourceAsync(item); }
    private async void BrowseLayerClick(object? sender, RoutedEventArgs e) { if (ViewModel.SelectedLayer is { } item) await ViewModel.ReplaceLayerSourceAsync(item); }
    private async void BrowseLeftPoseClick(object? sender, RoutedEventArgs e) { if (ViewModel.SelectedAnimation is { } item) await ViewModel.SetPoseAsync(item, true); }
    private async void BrowseRightPoseClick(object? sender, RoutedEventArgs e) { if (ViewModel.SelectedAnimation is { } item) await ViewModel.SetPoseAsync(item, false); }
    private async void BrowseOutputFolderClick(object? sender, RoutedEventArgs e) { if (ViewModel.SelectedAnimation is { } item) await ViewModel.SetOutputFolderAsync(item); }
    private void AnimationsPageClick(object? sender, RoutedEventArgs e) => ViewModel.SelectPage(WorkspacePage.Animations);
    private void DualPageClick(object? sender, RoutedEventArgs e) => ViewModel.SelectPage(WorkspacePage.DualAnimations);
    private void PartsPageClick(object? sender, RoutedEventArgs e) => ViewModel.SelectPage(WorkspacePage.ModelParts);
    private void SettingsPageClick(object? sender, RoutedEventArgs e) => ViewModel.SelectPage(WorkspacePage.Settings);
    private void AboutPageClick(object? sender, RoutedEventArgs e) => ViewModel.SelectPage(WorkspacePage.About);
    private void CommonSectionClick(object? sender, RoutedEventArgs e) => ViewModel.ToggleCommonSection();
    private void OtherSectionClick(object? sender, RoutedEventArgs e) => ViewModel.ToggleOtherSection();
    private void CodWeaponDbPageClick(object? sender, RoutedEventArgs e) => ViewModel.SelectPage(WorkspacePage.CodWeaponDb);
    private void ModelMergerPageClick(object? sender, RoutedEventArgs e) => ViewModel.SelectPage(WorkspacePage.ModelMerger);
    private void LanguageClick(object? sender, RoutedEventArgs e) => ViewModel.ToggleLanguage();
    private void SystemLanguageClick(object? sender, RoutedEventArgs e) => ViewModel.UseSystemLanguage();
    private void SaveDefaultsClick(object? sender, RoutedEventArgs e) => ViewModel.SaveDefaults();
    private void CloseDialogClick(object? sender, RoutedEventArgs e) => ViewModel.CloseDialog();
    private async void ExportSelectedAnimationClick(object? sender, RoutedEventArgs e) => await ViewModel.ExportSelectedAnimationAsync();
    private async void OpenUpstreamClick(object? sender, RoutedEventArgs e) => await ViewModel.OpenUpstreamAsync();
    private async void OpenProjectRepositoryClick(object? sender, RoutedEventArgs e) => await ViewModel.OpenProjectRepositoryAsync();

    private void DropZoneDragOver(object? sender, DragEventArgs e) =>
        e.DragEffects = HasFiles(e) ? DragDropEffects.Copy : DragDropEffects.None;

    private void PathDragOver(object? sender, DragEventArgs e) =>
        e.DragEffects = HasFiles(e) ? DragDropEffects.Copy : DragDropEffects.None;

    private void AnimationDrop(object? sender, DragEventArgs e)
    {
        var paths = GetDroppedPaths(e);
        if (paths.Count == 1 && string.Equals(Path.GetExtension(paths[0]), ".aprj", StringComparison.OrdinalIgnoreCase))
            ViewModel.LoadProject(paths[0]);
        else
            ViewModel.AddAnimationPaths(paths);
        e.DragEffects = DragDropEffects.Copy;
    }

    private async void PartDrop(object? sender, DragEventArgs e)
    {
        await ViewModel.AddPartPathsAsync(GetDroppedPaths(e));
        e.DragEffects = DragDropEffects.Copy;
        e.Handled = true;
    }

    private void LayerDrop(object? sender, DragEventArgs e)
    {
        // This dedicated target intentionally wins over the surrounding animation page.
        ViewModel.AddLayerPaths(GetDroppedPaths(e));
        e.DragEffects = DragDropEffects.Copy;
        e.Handled = true;
    }

    private void AnimationPathDrop(object? sender, DragEventArgs e) => SetDroppedPath(ViewModel.SelectedAnimation, "animation", e);
    private void LeftPosePathDrop(object? sender, DragEventArgs e) => SetDroppedPath(ViewModel.SelectedAnimation, "leftPose", e);
    private void RightPosePathDrop(object? sender, DragEventArgs e) => SetDroppedPath(ViewModel.SelectedAnimation, "rightPose", e);
    private void OutputPathDrop(object? sender, DragEventArgs e) => SetDroppedPath(ViewModel.SelectedAnimation, "output", e);
    private async void PartPathDrop(object? sender, DragEventArgs e)
    {
        var path = GetDroppedPaths(e).FirstOrDefault();
        if (ViewModel.SelectedPart is { } part && path is not null)
        {
            await ViewModel.SetPartPathFromDropAsync(part, path);
            e.DragEffects = DragDropEffects.Copy;
        }
        else
        {
            e.DragEffects = DragDropEffects.None;
        }
        e.Handled = true;
    }

    private async void PartPathLostFocus(object? sender, RoutedEventArgs e)
    {
        if (ViewModel.SelectedPart is { } part)
            await ViewModel.ReclassifyPartAsync(part);
    }
    private void LayerPathDrop(object? sender, DragEventArgs e) => SetDroppedPath(ViewModel.SelectedLayer, "layer", e);

    private void SetDroppedPath(object? target, string role, DragEventArgs e)
    {
        var path = GetDroppedPaths(e).FirstOrDefault();
        if (target is not null && path is not null)
        {
            ViewModel.SetPathFromDrop(target, path, role);
            e.DragEffects = DragDropEffects.Copy;
        }
        else
        {
            e.DragEffects = DragDropEffects.None;
        }
        e.Handled = true;
    }

    private void WindowKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape && ViewModel.IsDialogOpen)
        {
            ViewModel.CloseDialog();
            e.Handled = true;
            return;
        }
        if (!e.Handled && e.KeyModifiers == KeyModifiers.Control && e.Key is Key.C or Key.V
            && CanHandleResourceClipboard(e.Source as Visual))
        {
            e.Handled = true;
            _ = HandleResourceClipboardAsync(e.Key);
            return;
        }
        if (!e.Handled) e.Handled = HandleListShortcut(e.Key, e.KeyModifiers, e.Source as Visual);
    }

    private bool CanHandleResourceClipboard(Visual? source)
    {
        if (ViewModel.IsBusy || ViewModel.IsDialogOpen || source is null) return false;
        var ancestors = source.GetVisualAncestors().Prepend(source).ToArray();
        if (ancestors.Any(item => item is TextBox)) return false;
        var list = ancestors.OfType<ListBox>().FirstOrDefault(item => item.IsEffectivelyVisible);
        if (list is null || !(ReferenceEquals(list.ItemsSource, ViewModel.Animations) || ReferenceEquals(list.ItemsSource, ViewModel.Parts))) return false;
        if (list.SelectedItem is WorkspaceAnimation animation) ViewModel.SelectedAnimation = animation;
        if (list.SelectedItem is WorkspacePart part) ViewModel.SelectedPart = part;
        if (list is null || (ReferenceEquals(list.ItemsSource, ViewModel.Animations) && !ViewModel.IsAnimationsPage)
            || (ReferenceEquals(list.ItemsSource, ViewModel.Parts) && !ViewModel.IsModelPartsPage)) return false;
        return TopLevel.GetTopLevel(this)?.Clipboard is not null;
    }

    private async Task HandleResourceClipboardAsync(Key key)
    {
        try
        {
            var clipboard = TopLevel.GetTopLevel(this)?.Clipboard;
            if (clipboard is null) return;
        if (key == Key.C)
        {
            var payload = ViewModel.CopySelectedResource();
            if (payload is null) return;
            await clipboard.SetTextAsync(payload);
            return;
        }
            var workspace = ViewModel.Workspace;
            var page = ViewModel.SelectedPage;
            var pastedPayload = await clipboard.TryGetTextAsync();
            if (ReferenceEquals(workspace, ViewModel.Workspace) && page == ViewModel.SelectedPage
                && !ViewModel.IsBusy && !ViewModel.IsDialogOpen)
                ViewModel.PasteResource(pastedPayload);
        }
        catch (Exception error) { ViewModel.ReportShortcutError(error); }
    }

    private void DialogKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            ViewModel.CloseDialog();
            e.Handled = true;
        }
    }

    private static bool HasFiles(DragEventArgs e) => e.DataTransfer.Formats.Contains(DataFormat.File);

    private static IReadOnlyList<string> GetDroppedPaths(DragEventArgs e) => e.DataTransfer.TryGetFiles()?
        .Select(item => item.Path.LocalPath)
        .Where(path => !string.IsNullOrWhiteSpace(path))
        .ToArray() ?? [];
}
