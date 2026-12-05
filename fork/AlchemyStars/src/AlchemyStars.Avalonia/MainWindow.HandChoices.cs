using Avalonia.Interactivity;
namespace AlchemyStars.Avalonia;
public sealed partial class MainWindow
{
    private void RefreshHandCandidatesClick(object? sender, RoutedEventArgs e)
    { if (DataContext is MainWindowViewModel vm) vm.RefreshHandCandidates(); }
}
