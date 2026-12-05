using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

namespace AlchemyStars.Avalonia;

public sealed partial class MainWindowViewModel
{
    private WorkspaceDualAnimation? selectedDual;
    private long dualRevision;
    private readonly List<INotifyPropertyChanged> dualProperties = [];
    private readonly List<INotifyCollectionChanged> dualCollections = [];
    public ObservableCollection<WorkspaceDualAnimation> DualAnimations => Workspace.DualAnimations;
    public bool IsDualPage => SelectedPage == WorkspacePage.DualAnimations;
    public string CurrentExportLabel => IsDualPage ? Text.DualExportSelected : Text.Export;
    public bool HasSelectedDual => SelectedDual is not null;
    public int DualLeftIndex => DualLeftSource is { } a ? Animations.IndexOf(a) : -1;
    public int DualRightIndex => DualRightSource is { } a ? Animations.IndexOf(a) : -1;
    public WorkspaceDualAnimation? SelectedDual
    {
        get => selectedDual;
        set { selectedDual = value; Preview.Clear(); OnPropertyChanged(); RaiseDualSelection(); }
    }
    public WorkspaceAnimation? DualLeftSource
    {
        get => Animations.FirstOrDefault(a => a.Id == SelectedDual?.LeftAnimationId);
        set { if (SelectedDual is not null && value is not null) SelectedDual.LeftAnimationId = value.Id; RaiseDualSelection(); }
    }
    public WorkspaceAnimation? DualRightSource
    {
        get => Animations.FirstOrDefault(a => a.Id == SelectedDual?.RightAnimationId);
        set { if (SelectedDual is not null && value is not null) SelectedDual.RightAnimationId = value.Id; RaiseDualSelection(); }
    }
    public bool HasDualLeftSource => DualLeftSource is not null;
    public bool HasDualRightSource => DualRightSource is not null;
    public string DualLeftFileName => Path.GetFileName(DualLeftSource?.Name ?? "");
    public string DualRightFileName => Path.GetFileName(DualRightSource?.Name ?? "");

    public async Task ChooseDualSourceAsync(bool left)
    {
        if (IsBusy || SelectedDual is not { } task) return;
        var workspace = Workspace;
        try
        {
            var path = (await picker.PickFilesAsync(FilePickerPurpose.Animation, false)).FirstOrDefault();
            if (string.IsNullOrWhiteSpace(path) || IsBusy || !ReferenceEquals(workspace, Workspace)
                || !DualAnimations.Contains(task)) return;
            path = Path.GetFullPath(path);
            WorkspacePaths.RequireCastAnimation(path);
            if (!File.Exists(path)) throw new FileNotFoundException("动画文件不存在 / Animation file is missing", path);
            var currentId = left ? task.LeftAnimationId : task.RightAnimationId;
            var otherId = left ? task.RightAnimationId : task.LeftAnimationId;
            bool Matches(WorkspaceAnimation a) => string.Equals(a.Name, path, StringComparison.OrdinalIgnoreCase);
            // Preserve configured sources without changing a task shared by another dual pair.
            var source = Animations.FirstOrDefault(a => a.Id == currentId && a.Id != otherId && Matches(a))
                ?? Animations.FirstOrDefault(a => a.Id != otherId && Matches(a));
            if (source is null)
            {
                source = new WorkspaceAnimation
                {
                    Name = path,
                    HandChoiceOverrides = HandChoiceFields.None,
                    EnableLeftHandIK = false,
                    EnableRightHandIK = false,
                };
                ApplyHandChoices(source);
                Animations.Add(source);
            }
            if (left) task.LeftAnimationId = source.Id;
            else task.RightAnimationId = source.Id;
            preferences.RememberDirectory("animation", path);
            RaiseDualSelection();
        }
        catch (Exception ex) { ShowDialog(Text.DualSources, ex.Message, true); }
    }

    public string DualSourceSummary => $"{Text.DualLeft}: {(HasDualLeftSource ? DualLeftFileName : "—")}\n{Text.DualRight}: {(HasDualRightSource ? DualRightFileName : "—")}";

    private void RaiseDualSelection()
    {
        OnPropertyChanged(nameof(HasSelectedDual)); OnPropertyChanged(nameof(DualLeftSource));
        OnPropertyChanged(nameof(DualRightSource)); OnPropertyChanged(nameof(DualSourceSummary));
        OnPropertyChanged(nameof(HasDualLeftSource)); OnPropertyChanged(nameof(HasDualRightSource));
        OnPropertyChanged(nameof(DualLeftFileName)); OnPropertyChanged(nameof(DualRightFileName));
        OnPropertyChanged(nameof(DualLeftIndex)); OnPropertyChanged(nameof(DualRightIndex));
    }

    public void AddDualTask()
    {
        var task = new WorkspaceDualAnimation
        {
            Name = "dual_" + (DualAnimations.Count + 1),
        };
        DualAnimations.Add(task); SelectedDual = task;
    }

    public void RemoveDualTask()
    {
        if (SelectedDual is null) return;
        DualAnimations.Remove(SelectedDual); SelectedDual = DualAnimations.FirstOrDefault();
    }

    public void PairDualTasks()
    {
        try
        {
            var groups = new Dictionary<string, (List<WorkspaceAnimation> Left, List<WorkspaceAnimation> Right)>(StringComparer.OrdinalIgnoreCase);
            foreach (var animation in Animations)
            {
                var stem = Path.GetFileNameWithoutExtension(animation.Name);
                var index = stem.IndexOf("_l_", StringComparison.OrdinalIgnoreCase);
                var left = index >= 0;
                if (!left) index = stem.IndexOf("_r_", StringComparison.OrdinalIgnoreCase);
                if (index < 0) continue;
                var key = stem[..index] + "_" + stem[(index + 3)..];
                if (!groups.TryGetValue(key, out var group)) groups[key] = group = ([], []);
                (left ? group.Left : group.Right).Add(animation);
            }
            if (groups.Values.Any(g => g.Left.Count > 1 || g.Right.Count > 1))
                throw new InvalidDataException(Text.DualAmbiguousPairs);
            var added = 0;
            foreach (var (name, group) in groups.Where(g => g.Value.Left.Count == 1 && g.Value.Right.Count == 1))
            {
                var l = group.Left[0]; var r = group.Right[0];
                if (DualAnimations.Any(t => t.LeftAnimationId == l.Id && t.RightAnimationId == r.Id)) continue;
                var task = new WorkspaceDualAnimation
                {
                    Name = name + "_dual",
                    LeftAnimationId = l.Id,
                    RightAnimationId = r.Id,
                    // Akimbo clips provide their own arm poses and weapon-mount tracks.
                    ApplySourceHandIk = !name.Contains("_akimbo_", StringComparison.OrdinalIgnoreCase),
                };
                DualAnimations.Add(task); SelectedDual = task; added++;
            }
            var missing = groups.Count(g => g.Value.Left.Count == 0 || g.Value.Right.Count == 0);
            FooterStatus = string.Format(Text.DualPairResult, added, missing);
            if (added == 0 || missing > 0) ShowDialog(Text.DualAnimations, FooterStatus, false);
        }
        catch (Exception ex) { ShowDialog(Text.DualAnimations, ex.Message, true); }
    }

    public async Task SetDualOutputAsync(bool all = false)
    {
        if (SelectedDual is null) return;
        var path = await picker.PickFolderAsync(SelectedDual.OutputFolder);
        if (path is null) return;
        foreach (var task in all ? DualAnimations.ToArray() : [SelectedDual]) task.OutputFolder = path;
    }

    public async Task ProcessDualAsync(bool preview, bool all = false)
    {
        if (IsBusy || (SelectedDual is null && (preview || !all))) return;
        var selection = SelectedDual;
        var revision = dualRevision;
        var cache = Path.Combine(Path.GetTempPath(), "AlchemyStarsDualPreview", Guid.NewGuid().ToString("N"));
        try
        {
            IsBusy = true; Preview.Pause(); BusyMessage = preview ? Text.BuildingPreview : Text.Exporting;
            var snapshot = WorkspaceProjectStore.Snapshot(Workspace);
            var sources = snapshot.Animations.ToDictionary(a => a.Id);
            var tasks = all && !preview
                ? snapshot.DualAnimations.Where(t => t.LeftAnimationId != t.RightAnimationId
                    && sources.ContainsKey(t.LeftAnimationId) && sources.ContainsKey(t.RightAnimationId)).ToArray()
                : [snapshot.DualAnimations[DualAnimations.IndexOf(selection!)]];
            if (tasks.Length == 0)
                throw new InvalidDataException(Text.DualNoCompletePairs);
            foreach (var task in tasks)
            {
                if (preview) task.OutputFolder = cache;
                else if (sources.TryGetValue(task.LeftAnimationId, out var source))
                    task.OutputFolder = ResolveBlendOutputDirectory(source.Name, task.OutputFolder);
            }
            var destinations = tasks.Select(task => DualWieldEngine.GetOutputFiles(snapshot, task, preview)).ToArray();
            if (all && !preview)
            {
                var modelBatches = Enumerable.Range(0, tasks.Length)
                    .Where(i => tasks[i].ExportWeaponModels &&
                        (tasks[i].Mode != DualModelMode.CombinedWeapons ||
                            (!string.IsNullOrEmpty(tasks[i].LeftWeaponBranch) && !string.IsNullOrEmpty(tasks[i].RightWeaponBranch))))
                    .GroupBy(i =>
                    {
                        var t = tasks[i];
                        return (t.OutputFolder.ToUpperInvariant(), t.Mode, t.LeftMount, t.RightMount,
                            t.SourceMount, t.LeftWeaponBranch, t.RightWeaponBranch);
                    })
                    .Where(batch => batch.Count() > 1).ToArray();
                foreach (var batch in modelBatches)
                {
                    var first = batch.First();
                    foreach (var index in batch.Skip(1)) destinations[index] = [destinations[index][0]];
                    if (modelBatches.Length == 1)
                        destinations[first] = [destinations[first][0], Path.Combine(tasks[first].OutputFolder, ExportProjectName + "_dual_model.cast")];
                }
            }
            var paths = destinations.SelectMany(files => files).ToArray();
            if (paths.Distinct(StringComparer.OrdinalIgnoreCase).Count() != paths.Length)
                throw new InvalidDataException(Text.DualDuplicateOutputs);
            var engine = new DualWieldEngine();
            var results = await Task.Run(() => tasks.Select((task, i) =>
                engine.Export(snapshot, task, preview, destinations[i])).ToArray());
            if (preview && revision == dualRevision && ReferenceEquals(selection, SelectedDual))
                await Preview.LoadAsync(results[0].OutputFile, Text.PreviewSnapshot + " · " + selection!.Name);
            var warnings = results.SelectMany(r => r.UnmappedTargets).Distinct().ToArray();
            FooterStatus = string.Format(Text.ExportComplete, results.Length)
                + (warnings.Length == 0 ? "" : " · " + Text.DualUnmapped + ": " + string.Join(", ", warnings));
            if (!preview) ShowDialog(Text.ExportCompleteTitle,
                string.Join(Environment.NewLine, results.SelectMany(r => r.OutputFiles))
                + (warnings.Length == 0 ? "" : "\n\n" + Text.DualUnmapped + ": " + string.Join(", ", warnings)), false);
        }
        catch (Exception ex) { FooterStatus = Text.ExportFailed; ShowDialog(Text.ExportFailedTitle, ex.Message, true); }
        finally
        {
            IsBusy = false; BusyMessage = "";
            if (Directory.Exists(cache))
                try { Directory.Delete(cache, true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
        }
    }

    private void WatchDualSources()
    {
        void Watch(INotifyPropertyChanged item) { item.PropertyChanged += DualSourceChanged; dualProperties.Add(item); }
        void Collection(INotifyCollectionChanged item) { item.CollectionChanged += DualCollectionChanged; dualCollections.Add(item); }
        Watch(Workspace); Collection(Animations); Collection(Parts); Collection(DualAnimations);
        foreach (var part in Parts) Watch(part);
        foreach (var task in DualAnimations) Watch(task);
        foreach (var animation in Animations)
        {
            Watch(animation); Collection(animation.Layers);
            foreach (var layer in animation.Layers) Watch(layer);
        }
    }
    private void UnwatchDualSources()
    {
        foreach (var item in dualProperties) item.PropertyChanged -= DualSourceChanged;
        foreach (var item in dualCollections) item.CollectionChanged -= DualCollectionChanged;
        dualProperties.Clear(); dualCollections.Clear();
    }
    private void DualCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        UnwatchDualSources(); WatchDualSources(); DualSourceChanged(sender, new PropertyChangedEventArgs(null));
    }
    private void DualSourceChanged(object? sender, PropertyChangedEventArgs e)
    {
        dualRevision++;
        if (IsDualPage) { Preview.Clear(); FooterStatus = Text.DualStale; }
        RaiseDualSelection();
    }
}
