namespace AlchemyStars.Avalonia;

public sealed partial class MainWindowViewModel
{
    private long outputDirectorySelectionVersion;
    public string UnifiedOutputDirectory => preferences.Snapshot().UnifiedOutputDirectory;
    public bool HasUnifiedOutputDirectory => !string.IsNullOrWhiteSpace(UnifiedOutputDirectory);
    public string UnifiedOutputDirectoryStatus => HasUnifiedOutputDirectory ? UnifiedOutputDirectory : Text.NoUnifiedOutputDirectory;

    public async Task ChooseUnifiedOutputDirectoryAsync()
    {
        var selection = ++outputDirectorySelectionVersion;
        var path = await picker.PickFolderAsync(UnifiedOutputDirectory);
        if (string.IsNullOrWhiteSpace(path) || selection != outputDirectorySelectionVersion) return;
        try
        {
            preferences.SaveUnifiedOutputDirectory(path);
            RefreshOutputDirectorySettings();
        }
        catch (Exception error) { ShowDialog(Text.UnifiedOutputDirectoryLabel, error.Message, true); }
    }

    public void ClearUnifiedOutputDirectory()
    {
        outputDirectorySelectionVersion++;
        preferences.SaveUnifiedOutputDirectory(null);
        RefreshOutputDirectorySettings();
    }

    private void RefreshOutputDirectorySettings()
    {
        OnPropertyChanged(nameof(UnifiedOutputDirectory));
        OnPropertyChanged(nameof(HasUnifiedOutputDirectory));
        OnPropertyChanged(nameof(UnifiedOutputDirectoryStatus));
        OnPropertyChanged(nameof(SelectedOutputDirectory));
    }

    public string ExportProjectName
    {
        get
        {
            if (string.IsNullOrWhiteSpace(CurrentProjectPath)) return "Untitled";
            var invalid = Path.GetInvalidFileNameChars();
            var stem = Path.GetFileNameWithoutExtension(CurrentProjectPath);
            var name = new string(stem.Select(c => Array.IndexOf(invalid, c) >= 0 ? '_' : c).ToArray()).Trim().TrimEnd('.');
            return string.IsNullOrWhiteSpace(name) ? "Untitled" : name;
        }
    }

    internal string ResolveBlendOutputDirectory(string source, string configuredFolder) =>
        Path.Combine(HasUnifiedOutputDirectory ? Path.GetFullPath(UnifiedOutputDirectory)
            : WorkspacePaths.ResolveAnimationOutputFolder(source, configuredFolder), ExportProjectName);

    internal AnimationExportRequest ApplyUnifiedOutputDirectory(AnimationExportRequest request) => request with
    {
        Animations = request.Animations.Select(job => job with
        { OutputFolder = ResolveBlendOutputDirectory(job.SourceFile, job.OutputFolder) }).ToArray(),
    };

}

public sealed partial class UiText
{
    public string UnifiedOutputDirectoryLabel => L("统一输出目录", "Unified output folder");
    public string UnifiedOutputDirectoryHelp => L("动画混合和双持均在输出根目录下按工程文件名建立子目录。清除后使用各条目的输出根目录。未保存工程使用 Untitled。预览仍使用缓存。", "Animation blend and dual exports create a subfolder named after the project. Clear to use each item's output root. Unsaved projects use Untitled. Previews still use their cache.");
    public string NoUnifiedOutputDirectory => L("未设置，将在各条目的输出根目录下建立工程子目录。", "Uses a project subfolder under each item's output root.");
    public string ChooseUnifiedOutputDirectory => L("选择统一目录…", "Choose unified folder…");
    public string ClearUnifiedOutputDirectory => L("清除统一目录", "Clear unified folder");
}
