using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AlchemyStars.Avalonia;

public partial class DualWieldView : UserControl
{
    public DualWieldView() => InitializeComponent();
    internal Grid EditorGrid => DualEditor;
    internal void VerifySourceSelection()
    {
        if (DataContext is not MainWindowViewModel viewModel)
            throw new InvalidOperationException($"DualWieldView has unexpected DataContext {DataContext?.GetType().FullName ?? "null"}.");
        if (LeftSourcePicker is null || RightSourcePicker is null)
            throw new InvalidOperationException("Dual source pickers are missing from the visual tree.");
        if (!ReferenceEquals(LeftSourcePicker.SelectedItem, viewModel.DualLeftSource)
            || !ReferenceEquals(RightSourcePicker.SelectedItem, ViewModel.DualRightSource))
            throw new InvalidOperationException("Dual source pickers do not match the selected animation tasks.");
    }
    internal void VerifySourceInteraction()
    {
        VerifySourceSelection();
        var selected = ViewModel.SelectedDual;
        if (selected is not null)
        {
            var mode = selected.ModeIndex;
            DualModePicker.SelectedIndex = 1 - mode;
            if (selected.ModeIndex != 1 - mode) throw new InvalidOperationException("Dual mode selector did not update task.");
            DualModePicker.SelectedIndex = mode;
        }
        if (selected is null || ViewModel.Animations.Count < 3) return;
        var originalId = selected.LeftAnimationId;
        ViewModel.DualLeftSource = ViewModel.Animations.First(a => a.Id != originalId);
        VerifySourceSelection();
        selected.LeftAnimationId = originalId;
        if (ViewModel.DualAnimations.Count > 1)
        {
            ViewModel.SelectedDual = ViewModel.DualAnimations.First(t => t != selected);
            VerifySourceSelection();
            ViewModel.SelectedDual = selected;
        }
        VerifySourceSelection();
    }
    private MainWindowViewModel ViewModel => (MainWindowViewModel)DataContext!;
    internal void VerifyCameraModeInteraction()
    {
        if (!OrbitModeButton.IsEffectivelyVisible || !ViewModel.Preview.HasScene) return;
        CameraModeButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        if (!ViewModel.Preview.IsFirstPerson || CameraModeButton.IsChecked != true || OrbitModeButton.IsChecked != false)
            throw new InvalidOperationException("The camera segment did not select first-person view.");
        OrbitModeButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        if (ViewModel.Preview.IsFirstPerson || OrbitModeButton.IsChecked != true || CameraModeButton.IsChecked != false)
            throw new InvalidOperationException("The orbit segment did not restore orbit view.");
    }

    private void AddClick(object? sender, RoutedEventArgs e) => ViewModel.AddDualTask();
    private void PairClick(object? sender, RoutedEventArgs e) => ViewModel.PairDualTasks();
    private void RemoveClick(object? sender, RoutedEventArgs e) => ViewModel.RemoveDualTask();
    private async void PreviewClick(object? sender, RoutedEventArgs e) => await ViewModel.ProcessDualAsync(true);
    private async void ExportClick(object? sender, RoutedEventArgs e) => await ViewModel.ProcessDualAsync(false);
    private void OrbitViewClick(object? sender, RoutedEventArgs e) => ViewModel.Preview.SetFirstPerson(false);
    private void CameraViewClick(object? sender, RoutedEventArgs e) => ViewModel.Preview.SetFirstPerson(true);
    private async void ExportAllClick(object? sender, RoutedEventArgs e) => await ViewModel.ProcessDualAsync(false, true);
    private async void FolderClick(object? sender, RoutedEventArgs e) => await ViewModel.SetDualOutputAsync();
    private async void AllFolderClick(object? sender, RoutedEventArgs e) => await ViewModel.SetDualOutputAsync(true);
    private async void ChooseLeftClick(object? sender, RoutedEventArgs e) => await ViewModel.ChooseDualSourceAsync(true);
    private async void ChooseRightClick(object? sender, RoutedEventArgs e) => await ViewModel.ChooseDualSourceAsync(false);
    private void EditLeftClick(object? sender, RoutedEventArgs e) => Edit(ViewModel.DualLeftSource);
    private void EditRightClick(object? sender, RoutedEventArgs e) => Edit(ViewModel.DualRightSource);
    private void Edit(WorkspaceAnimation? source)
    {
        if (source is null) return;
        ViewModel.SelectedAnimation = source; ViewModel.SelectPage(WorkspacePage.Animations);
    }
}
