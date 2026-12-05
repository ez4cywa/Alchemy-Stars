using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AlchemyStars.Engine;

namespace AlchemyStars.Avalonia;

internal static class OutputDirectorySmoke
{
	private sealed class CaptureEngine : IAnimationExportEngine
	{
		public EngineCapabilities Capabilities => new AnimationExportEngine().Capabilities;

		public AnimationExportRequest? Request { get; private set; }

		public AnimationExportResult Export(AnimationExportRequest request)
		{
			Request = request;
			throw new InvalidOperationException("Expected capture-only export.");
		}
	}

	private sealed class TestPicker : IWorkspaceFilePicker
	{
		public string? Folder { get; set; }

		public string? Destination { get; set; }

		public TaskCompletionSource<string?>? Pending { get; set; }

		public Task<IReadOnlyList<string>> PickFilesAsync(FilePickerPurpose purpose, bool allowMultiple)
		{
			return Task.FromResult((IReadOnlyList<string>)Array.Empty<string>());
		}

		public Task<string?> PickProjectDestinationAsync(string? currentPath)
		{
			return Task.FromResult(Destination);
		}

		public Task<string?> PickFolderAsync(string? currentPath)
		{
			return Pending?.Task ?? Task.FromResult(Folder);
		}

		public Task<bool> OpenUriAsync(Uri uri)
		{
			return Task.FromResult(result: false);
		}
	}

	internal static async Task RunAsync(string directory)
	{
		string settings = Path.Combine(directory, "output-directory-settings.json");
		string unified = Path.Combine(directory, "unified-output");
		string original = Path.Combine(directory, "item-output");
		ApplicationPreferencesStore preferences = new ApplicationPreferencesStore(settings);
		CaptureEngine engine = new CaptureEngine();
		TestPicker picker = new TestPicker
		{
			Folder = unified
		};
		WorkspaceProjectStore store = new WorkspaceProjectStore();
		using MainWindowViewModel vm = new MainWindowViewModel(engine, store, preferences, picker);
		Require(!vm.HasUnifiedOutputDirectory, "Unified output must be opt-in.");
		vm.Animations.Add(new WorkspaceAnimation
		{
			Name = "base.cast",
			OutputName = "first",
			OutputFolder = original
		});
		vm.SelectedAnimation = vm.Animations[0];
		vm.DualAnimations.Add(new WorkspaceDualAnimation
		{
			Name = "dual",
			OutputFolder = original
		});
		await vm.ExportAsync();
		Require(engine.Request!.Animations[0].OutputFolder == Path.Combine(original, "Untitled"), "Unset preferences changed an export path.");
		await vm.ChooseUnifiedOutputDirectoryAsync();
		Require(vm.HasUnifiedOutputDirectory && vm.UnifiedOutputDirectory == unified, "Directory selection was not applied.");
		vm.Animations.Add(new WorkspaceAnimation
		{
			Name = "later.cast",
			OutputName = "later"
		});
		vm.CloseDialog();
		await vm.ExportAsync();
		Require(engine.Request!.Animations.All((AnimationExportJob job) => job.OutputFolder == Path.Combine(unified, "Untitled")), "Current and future animations were not redirected.");
		Require(new ApplicationPreferencesStore(settings).Snapshot().UnifiedOutputDirectory == unified, "Unified output did not persist across store restart.");
		using (MainWindowViewModel mainWindowViewModel = new MainWindowViewModel(engine, store, new ApplicationPreferencesStore(settings), picker))
		{
			Require(mainWindowViewModel.UnifiedOutputDirectory == unified, "Restarted view model lost unified output.");
		}
		await vm.BuildPreviewAsync();
		Require(engine.Request!.Animations.Single().OutputFolder != unified && engine.Request!.Animations.Single().OutputName == "composition", "Normal preview used the permanent export folder.");
		Require(vm.Animations[0].OutputFolder == original && vm.Animations[1].OutputFolder == string.Empty && vm.DualAnimations[0].OutputFolder == original, "Preference changed project folder fields.");
		string filePath = Path.Combine(directory, "output-directory-project.alchemystars");
		store.Save(vm.Workspace, filePath);
		WorkspaceDocument workspaceDocument2 = store.Load(filePath);
		Require(workspaceDocument2.Animations[0].OutputFolder == original && workspaceDocument2.DualAnimations[0].OutputFolder == original, "Saving a project serialized overridden paths.");
		vm.ClearUnifiedOutputDirectory();
		vm.CloseDialog();
		await vm.ExportAsync();
		Require(engine.Request!.Animations[0].OutputFolder == Path.Combine(original, "Untitled") && engine.Request!.Animations[1].OutputFolder == Path.Combine(WorkspacePaths.ResolveAnimationOutputFolder("later.cast"), "Untitled"), "Clearing did not restore per-item paths.");
		Require(new ApplicationPreferencesStore(settings).Snapshot().UnifiedOutputDirectory == string.Empty, "Clear was not persisted.");
		picker.Pending = new TaskCompletionSource<string?>();
		Task task = vm.ChooseUnifiedOutputDirectoryAsync();
		vm.ClearUnifiedOutputDirectory();
		picker.Pending.SetResult(unified);
		await task;
		Require(!vm.HasUnifiedOutputDirectory, "Pending selection undid a newer clear.");
		picker.Destination = Path.Combine(directory, "MP7.aprj");
		await vm.SaveProjectAsync(saveAs: true);
		Require(vm.ExportProjectName == "MP7" && vm.SelectedOutputDirectory == Path.Combine(original, "MP7"), "Save did not update the displayed output folder.");
		vm.CloseDialog();
		await vm.ExportAsync();
		Require(engine.Request!.Animations[0].OutputFolder == Path.Combine(original, "MP7"), "Saved project name was not used for export.");
		picker.Destination = Path.Combine(directory, "测试 MP7.aprj");
		await vm.SaveProjectAsync(saveAs: true);
		Require(vm.SelectedOutputDirectory == Path.Combine(original, "测试 MP7"), "Save As kept the old project subfolder.");
		vm.CloseDialog();
		vm.LoadProject(picker.Destination);
		Require(vm.SelectedOutputDirectory == Path.Combine(original, "测试 MP7"), "Reopening lost project folder grouping.");
		await vm.ChooseUnifiedOutputDirectoryAsync();
		Require(vm.SelectedOutputDirectory == Path.Combine(unified, "测试 MP7"), "Unified root omitted the project name.");
		Require(vm.Animations[0].OutputFolder == original, "Project grouping rewrote stored root fields.");
		string text = Path.Combine(directory, "magazine folder");
		Directory.CreateDirectory(text);
		string text2 = Path.Combine(text, "att_rex_vm_sm_mpapa7_mag_LOD0.cast");
		File.WriteAllText(text2, "source sentinel");
		string text3 = ModelMergerNaming.FillOutputPath(text2);
		Require(Path.IsPathFullyQualified(text3) && Path.GetDirectoryName(text3) == text && text3 != text2, "Filled magazine output is not beside its source.");
		File.WriteAllText(text3, "existing output");
		Require(ModelMergerNaming.FillOutputPath(text2) != text3 && File.ReadAllText(text3) == "existing output" && File.ReadAllText(text2) == "source sentinel", "Filled magazine default overwrote or reused existing files.");
		Require(ModelMergerNaming.FillOutputPath("") == "", "Clearing the magazine source kept an old destination.");
		Console.WriteLine("Project output directories: saved name, Save As, reopen, default/explicit/unified roots, Unicode, original paths and magazine sibling/no overwrite PASS");
		Console.WriteLine("Unified output: opt-in, choose, restart, all/new exports, dual, preview isolation, unchanged project, clear, selection race PASS");
	}

	private static void Require(bool value, string message)
	{
		if (!value)
		{
			throw new InvalidOperationException(message);
		}
	}
}
