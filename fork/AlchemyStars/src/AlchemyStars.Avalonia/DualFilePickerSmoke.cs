using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.VisualTree;

namespace AlchemyStars.Avalonia;

internal static class DualFilePickerSmoke
{
    internal static async Task RunAsync(string directory, MainWindow? window = null)
    {
        var folder = Path.Combine(directory, "dual-file-picker");
        Directory.CreateDirectory(folder);
        var paths = new[] { "manual_l_idle.cast", "manual_r_idle.cast", "replacement.cast" }
            .Select(name => Path.Combine(folder, name)).ToArray();
        // File-picker tests use placeholders; they do not invoke the animation decoder.
        foreach (var path in paths) File.WriteAllBytes(path, []);
        var picker = new Picker();
        var store = new WorkspaceProjectStore();
        using var vm = new MainWindowViewModel(new AnimationExportEngine(), store,
            new ApplicationPreferencesStore(Path.Combine(folder, "settings.json")), picker);
        var originalContext = window?.DataContext;
        try
        {
            if (window is not null) window.DataContext = vm;
            vm.SelectPage(WorkspacePage.DualAnimations);
            vm.Animations.Add(new WorkspaceAnimation { Name = paths[2] });
            vm.AddDualTask();
            var pair = vm.SelectedDual!;
            Require(pair.LeftAnimationId == "" && pair.RightAnimationId == "", "New pair selected sources automatically.");
            await vm.ChooseDualSourceAsync(true);
            Require(pair.LeftAnimationId == "" && vm.Animations.Count == 1, "Cancel changed the workspace.");
            picker.Files = [paths[0]];
            if (window is null) await vm.ChooseDualSourceAsync(true);
            else
            {
                await Task.Delay(80);
                var view = window.GetVisualDescendants().OfType<DualWieldView>().Single();
                view.FindControl<Button>("LeftSourceBrowse")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(80);
                view.VerifySourceSelection();
            }
            var left = vm.DualLeftSource!;
            Require(left.Name == paths[0] && vm.DualRightSource is null, "Left file selection targeted the wrong side.");
            Require(!left.EnableLeftHandIK && !left.EnableRightHandIK && left.Layers.Count == 0, "New source has unwanted processing.");
            left.Layers.Add(new WorkspaceLayer { Name = paths[2], Offset = 9 });
            left.EnableRightHandIK = true;
            Require(vm.DualSourceSummary.Contains(Path.GetFileName(paths[0])), "Source summary shows a layer instead of the selected file.");
            await vm.ChooseDualSourceAsync(true);
            Require(ReferenceEquals(left, vm.DualLeftSource) && left.Layers[0].Offset == 9 && left.EnableRightHandIK,
                "Re-selecting a file discarded its existing settings.");
            picker.Files = [paths[1]];
            if (window is null) await vm.ChooseDualSourceAsync(false);
            else
            {
                var view = window.GetVisualDescendants().OfType<DualWieldView>().Single();
                view.FindControl<Button>("RightSourceBrowse")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Task.Delay(80);
                view.VerifySourceSelection();
            }
            var right = vm.DualRightSource!;
            Require(right.Name == paths[1] && pair.LeftAnimationId == left.Id, "Right selection changed the left reference.");
            pair.OutputFolder = Path.Combine(folder, "export");
            var project = Path.Combine(folder, "selected-files.aprj");
            store.Save(vm.Workspace, project);
            var reopened = store.Load(project);
            Require(reopened.Animations.Single(a => a.Id == reopened.DualAnimations[0].LeftAnimationId).Name == paths[0]
                && reopened.Animations.Single(a => a.Id == reopened.DualAnimations[0].RightAnimationId).Name == paths[1],
                "Selected files did not survive project reload.");
            Require(DualWieldEngine.GetOutputFiles(WorkspaceProjectStore.Snapshot(vm.Workspace), pair).Count == 2,
                "Selected files cannot resolve dual output destinations.");
            if (window is not null)
            {
                var sourceView = window.GetVisualDescendants().OfType<DualWieldView>().Single();
                var combo = sourceView.FindControl<ComboBox>("RightSourcePicker")!;
                combo.SelectedItem = vm.Animations[0];
                await Task.Delay(80);
                Require(pair.RightAnimationId == vm.Animations[0].Id, "Right source picker did not reference the selected animation task.");
                sourceView.VerifySourceSelection();
                combo.SelectedItem = right;
                await Task.Delay(80);
                Require(pair.RightAnimationId == right.Id, "Right source picker did not restore the original task.");
                sourceView.VerifySourceSelection();
            }
            if (window is not null && Program.RenderSmokePath is { } imagePath)
            {
                window.GetVisualDescendants().OfType<DualWieldView>().Single()
                    .FindControl<ComboBox>("RightSourcePicker")!.BringIntoView();
                await Task.Delay(100);
                window.UpdateLayout();
                using var image = new RenderTargetBitmap(new PixelSize((int)window.ClientSize.Width, (int)window.ClientSize.Height));
                image.Render(window);
                image.Save(Path.Combine(Path.GetDirectoryName(imagePath)!, "dual-selected-files.png"), PngBitmapEncoderOptions.Default);
            }
            vm.AddDualTask();
            var secondPair = vm.SelectedDual!;
            picker.Files = [paths[0]];
            await vm.ChooseDualSourceAsync(true);
            Require(ReferenceEquals(vm.DualLeftSource, left), "Configured source was not reused.");
            await vm.ChooseDualSourceAsync(false);
            Require(secondPair.LeftAnimationId != secondPair.RightAnimationId && vm.DualRightSource!.Name == paths[0],
                "Same-file sources must use independent tasks for each side.");
            picker.Files = [paths[2]];
            await vm.ChooseDualSourceAsync(true);
            Require(pair.LeftAnimationId == left.Id && left.Name == paths[0] && left.Layers.Count == 1,
                "Replacing one pair mutated a source shared with another pair.");
            vm.SelectedDual = pair;
            picker.Pending = new TaskCompletionSource<IReadOnlyList<string>>();
            var switching = vm.ChooseDualSourceAsync(false);
            vm.SelectedDual = secondPair;
            var secondRightId = secondPair.RightAnimationId;
            picker.Pending.SetResult([paths[2]]);
            await switching;
            Require(vm.Animations.Single(a => a.Id == pair.RightAnimationId).Name == paths[2]
                && secondPair.RightAnimationId == secondRightId, "Picker retargeted a different pair after selection changed.");
            picker.Pending = new TaskCompletionSource<IReadOnlyList<string>>();
            var pending = vm.ChooseDualSourceAsync(true);
            vm.NewProject();
            picker.Pending.SetResult([paths[1]]);
            await pending;
            Require(vm.Animations.Count == 0 && vm.DualAnimations.Count == 0, "A stale picker modified a new workspace.");
            picker.Pending = null;
            vm.AddDualTask();
            picker.Pending = new TaskCompletionSource<IReadOnlyList<string>>();
            pending = vm.ChooseDualSourceAsync(false);
            vm.RemoveDualTask();
            picker.Pending.SetResult([paths[1]]);
            await pending;
            Require(vm.Animations.Count == 0, "Picker imported a file for a removed pair.");
            Console.WriteLine("PASS dual file picker: manual sources, cancellation, side isolation, settings, reuse, same-file independence, persistence and stale-dialog guards");
        }
        finally { if (window is not null) window.DataContext = originalContext; }
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    private sealed class Picker : IWorkspaceFilePicker
    {
        public IReadOnlyList<string> Files { get; set; } = [];
        public TaskCompletionSource<IReadOnlyList<string>>? Pending { get; set; }
        public Task<IReadOnlyList<string>> PickFilesAsync(FilePickerPurpose purpose, bool allowMultiple)
        {
            Require(purpose == FilePickerPurpose.Animation && !allowMultiple, "Dual file picker must select one animation file.");
            return Pending?.Task ?? Task.FromResult(Files);
        }
        public Task<string?> PickProjectDestinationAsync(string? currentPath) => Task.FromResult<string?>(null);
        public Task<string?> PickFolderAsync(string? currentPath) => Task.FromResult<string?>(null);
        public Task<bool> OpenUriAsync(Uri uri) => Task.FromResult(false);
    }
}
