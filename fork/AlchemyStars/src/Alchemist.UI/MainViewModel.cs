using Alchemist.InverseKinematics;
using Microsoft.Win32;
using RedFox.Graphics3D;
using RedFox.Graphics3D.Skeletal;
using RedFox.Graphics3D.Translation;
using RedFox.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.IO.Enumeration;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;

namespace Alchemist.UI
{
    public class MainViewModel : LoggableMVVMObject
    {
        public string FileVersion { get; } = typeof(MainViewModel).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
            ?? typeof(MainViewModel).Assembly.GetName().Version?.ToString(3)
            ?? "Unknown";
        public AnimationConverter Converter { get; set; } = new();
        public MVVMItemList<Animation> Animations { get; set; } = [];
        public MVVMItemList<Part> Parts { get; set; } = [];
        public MVVMItemList<Script> Scripts { get; set; } = [];

        [JsonIgnore]
        public HashSet<Animation> SelectedAnimations { get; set; } = [];
        [JsonIgnore]
        public HashSet<Part> SelectedParts { get; set; } = [];
        public HashSet<AnimationLayer> SelectedLayers { get; set; } = [];

        public List<Animation> Clipboard { get; set; } = [];

        public ICommand AddAnimationsCommand { get; set; }
        public ICommand SaveAnimationsCommand { get; set; }
        public ICommand SetOutputFolderCommand { get; set; }
        public ICommand RemoveAnimationsCommand { get; set; }
        public ICommand ToggleLeftHandIKCommand { get; set; }
        public ICommand ToggleRightHandIKCommand { get; set; }
        public ICommand SetPoseFileCommand { get; set; }
        public ICommand AddLayerCommand { get; set; }
        public ICommand AddLayersForAnimationCommand { get; set; }
        public ICommand RemoveLayerCommand { get; set; }
        public ICommand MoveLayerCommand { get; set; }
        public ICommand ImportProjectCommand { get; set; }
        public ICommand SaveProjectCommand { get; set; }
        public ICommand SaveProjectAsCommand { get; set; }
        public ICommand AddPartsCommand { get; set; }
        public ICommand RemovePartsCommand { get; set; }

        public ICommand RunScriptCommand { get; set; }

        public int SelectedIndex { get; set; }

        public IReadOnlyList<LocalizedEnumOption<AnimationLayerType>> LayerTypeOptions { get; } =
        [
            new(AnimationLayerType.Normal, "LayerTypeNormal"),
            new(AnimationLayerType.Additive, "LayerTypeAdditive"),
            new(AnimationLayerType.Gesture, "LayerTypeGesture"),
            new(AnimationLayerType.GesturePose, "LayerTypeGesturePose"),
        ];
        public IReadOnlyList<LocalizedEnumOption<PartType>> PartTypeOptions { get; } =
        [
            new(PartType.ViewHands, "PartTypeViewHands"),
            new(PartType.Weapon, "PartTypeWeapon"),
            new(PartType.Attachment, "PartTypeAttachment"),
        ];

        public int FileColumnWith { get => GetValue(0); set => SetValue(value); }
        public int IKSettingsColumnWith { get => GetValue(0); set => SetValue(value); }
        public int LayersColumnWith { get => GetValue(0); set => SetValue(value); }
        public int OutputColumnWith { get => GetValue(0); set => SetValue(value); }
        public int PartsFileColumnWith { get => GetValue(0); set => SetValue(value); }
        public int PartsSettingsWidth { get => GetValue(0); set => SetValue(value); }
        public int PartsSortWidth { get => GetValue(156); set => SetValue(value); }

        public Action<string> OnCommandFailure { get; set; }
        public bool EnableAnimationTrimming { get; set; }
        public string LeftIKStartBoneName { get => GetValue(string.Empty); set => SetValue(value); }
        public string LeftIKMidBoneName { get => GetValue(string.Empty); set => SetValue(value); }
        public string LeftIKEndBoneName { get => GetValue(string.Empty); set => SetValue(value); }
        public string LeftIKTargetBoneName { get => GetValue(string.Empty); set => SetValue(value); }
        public string RightIKStartBoneName { get => GetValue(string.Empty); set => SetValue(value); }
        public string RightIKMidBoneName { get => GetValue(string.Empty); set => SetValue(value); }
        public string RightIKEndBoneName { get => GetValue(string.Empty); set => SetValue(value); }
        public string RightIKTargetBoneName { get => GetValue(string.Empty); set => SetValue(value); }
        public string OutputPrefix { get => GetValue(string.Empty); set => SetValue(value); }
        public string OutputSuffix { get => GetValue(string.Empty); set => SetValue(value); }

        public string? CurrentProjectFile { get => GetValue<string?>(null); set => SetValue(value); }

        public int LocalizationRevision { get => GetValue(0); private set => SetValue(value); }

        public string Title => $"{LocalizationManager.Get("AppDisplayName")} | {CurrentProjectFile ?? LocalizationManager.Get("UntitledBatch")} | {LocalizationManager.Get("VersionLabel")}: {FileVersion}";

        public string LanguageModeLabel => LocalizationManager.LanguagePreference switch
        {
            LocalizationManager.ChineseCulture => LocalizationManager.Get("LanguageModeChinese"),
            LocalizationManager.EnglishCulture => LocalizationManager.Get("LanguageModeEnglish"),
            _ => LocalizationManager.Get("LanguageModeSystem"),
        };

        public string OutputFormat { get => GetValue(LocalizationManager.DefaultOutputFormat); set => SetValue(OutputFormatCatalog.Normalize(value)); }

        public bool CastAnimationOnly { get => GetValue(AppPreferences.DefaultCastAnimationOnly); set => SetValue(value); }

        public bool BakeRelevantBonesOnly { get => GetValue(AppPreferences.DefaultBakeRelevantBonesOnly); set => SetValue(value); }

        [JsonIgnore]
        public bool IsCastOutput => string.Equals(OutputFormat, ".cast", StringComparison.OrdinalIgnoreCase);

        [JsonIgnore]
        public bool IsFbxOutput => string.Equals(OutputFormat, ".fbx", StringComparison.OrdinalIgnoreCase);

        [JsonIgnore]
        public bool IsSmdOutput => string.Equals(OutputFormat, ".smd", StringComparison.OrdinalIgnoreCase);

        [JsonIgnore]
        public bool IsSeanimOutput => string.Equals(OutputFormat, ".seanim", StringComparison.OrdinalIgnoreCase);

        public string[] OutputFormats { get; } = OutputFormatCatalog.All;

        public Visibility IsVisible { get => GetValue(Visibility.Visible); set => SetValue(value); }

        public bool MatchOldCallOfDuty { get => GetValue(false); set => SetValue(value); }

        public MainViewModel(Action<string> onCommandFailure, string appSettingsDirectory)
        {
            // Scripts
            Scripts.Add(new GenerateSprintAnimsScript());
            // Columns
            AutoAdjustColumns(1200);
            // Binds
            AddBinds(nameof(CurrentProjectFile), nameof(Title));
            AddBinds(nameof(LocalizationRevision), nameof(Title));
            AddBinds(nameof(LocalizationRevision), nameof(LanguageModeLabel));
            AddBinds(nameof(OutputFormat), nameof(IsCastOutput));
            AddBinds(nameof(OutputFormat), nameof(IsFbxOutput));
            AddBinds(nameof(OutputFormat), nameof(IsSmdOutput));
            AddBinds(nameof(OutputFormat), nameof(IsSeanimOutput));
            RefreshLocalization();
            // Callbacks
            OnCommandFailure = onCommandFailure;
            // Data
            EnableAnimationTrimming = false;
            LeftIKStartBoneName     = "j_shoulder_le";
            LeftIKMidBoneName       = "j_elbow_le";
            LeftIKEndBoneName       = "j_wrist_le";
            LeftIKTargetBoneName    = "tag_ik_loc_le";
            RightIKStartBoneName    = "j_shoulder_ri";
            RightIKMidBoneName      = "j_elbow_ri";
            RightIKEndBoneName      = "j_wrist_ri";
            RightIKTargetBoneName   = "tag_ik_loc_ri";
            // IO Commands
            AddAnimationsCommand = new ButtonCommand((obj) =>
            {
                ImportAnimationFiles();
            });
            // Parts Commands
            AddPartsCommand = new ButtonCommand((obj) =>
            {
                ImportPartFiles();
            });
            SaveAnimationsCommand = new ButtonCommand((obj) =>
            {
                try
                {
                    var outputs = ExportAnimations();
                    UiDialogService.Show(
                        LocalizationManager.Format("ExportCompleteMessage", outputs.Count),
                        LocalizationManager.Get("ExportCompleteTitle"),
                        MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    Logging.Logger.Error("Animation export failed.", ex);
                    OnCommandFailure(ex.Message);
                    UiDialogService.Show(
                        ex.Message,
                        LocalizationManager.Get("ExportFailedTitle"),
                        MessageBoxImage.Error);
                }
            });
            RemoveAnimationsCommand = new ButtonCommand((obj) =>
            {
                var removal = new List<Animation>();

                foreach (var anim in SelectedAnimations)
                    removal.Add(anim);

                removal.ForEach(x => Animations.Remove(x));
            });
            RemovePartsCommand = new ButtonCommand((obj) =>
            {
                var removal = new List<Part>();

                foreach (var part in SelectedParts)
                    removal.Add(part);

                removal.ForEach(x => Parts.Remove(x));
            });
            SetOutputFolderCommand = new ButtonCommand((obj) =>
            {
                var folder = FileBrowserService.ChooseFolder(Application.Current?.MainWindow);
                if (folder is null)
                    return;

                foreach (var anim in SelectedAnimations)
                    anim.OutputFolder = folder;
            });
            // IK Commands
            ToggleLeftHandIKCommand = new ButtonCommand((obj) =>
            {
                var value = "Enable".Equals(obj);

                foreach (var anim in SelectedAnimations)
                    anim.EnableLeftHandIK = value;
            });
            ToggleRightHandIKCommand = new ButtonCommand((obj) =>
            {
                var value = "Enable".Equals(obj);

                foreach (var anim in SelectedAnimations)
                    anim.EnableRightHandIK = value;
            });
            SetPoseFileCommand = new ButtonCommand((obj) =>
            {
                // TODO: Move to a service for multi-plat/Avalonia/etc
                var isLeft = "Left".Equals(obj);
                var path = FileBrowserService.ChooseCastFile(
                    Application.Current?.MainWindow,
                    isLeft ? "DialogLeftPose" : "DialogRightPose");
                if (path is not null)
                {
                    foreach (var anim in SelectedAnimations)
                    {
                        if(isLeft)
                        {
                            anim.LeftHandPoseFile = path;
                        }
                        else
                        {
                            anim.RightHandPoseFile = path;
                        }
                    }
                }
            });
            // Layers
            AddLayerCommand = new ButtonCommand((obj) =>
            {
                ImportLayerFiles(SelectedAnimations);
            });
            AddLayersForAnimationCommand = new ButtonCommand((obj) =>
            {
                if (obj is Animation animation)
                    ImportLayerFiles([animation]);
            });
            RemoveLayerCommand = new ButtonCommand((obj) =>
            {
                var removal = new List<AnimationLayer>();

                foreach (var anim in SelectedLayers)
                {
                    if (anim.Owner is null)
                        continue;

                    anim.Owner.Layers.Remove(anim);
                    removal.Add(anim);
                }

                removal.ForEach(x => SelectedLayers.Remove(x));
            });
            MoveLayerCommand = new ButtonCommand((obj) =>
            {
                var value = "Up".Equals(obj);

                // Cannot move multiple
                if (SelectedLayers.Count > 1)
                    return;

                foreach (var anim in SelectedLayers)
                {
                    if (anim.Owner is null)
                        continue;

                    var idx = anim.Owner.Layers.IndexOf(anim);

                    if (idx == 0 && value)
                        continue;
                    if (idx == anim.Owner.Layers.Count - 1 && !value)
                        continue;

                    var newIdx = value ? idx - 1 : idx + 1;
                    var currAnim = anim.Owner.Layers[newIdx];

                    anim.Owner.Layers[newIdx] = anim;
                    anim.Owner.Layers[idx] = currAnim;
                }
            });
            ImportProjectCommand = new ButtonCommand((obj) =>
            {
                // TODO: Move to a service for multi-plat/Avalonia/etc
                var path = FileBrowserService.ChooseProject(Application.Current?.MainWindow);
                if (path is not null)
                    LoadProjectFile(path);
            });
            SaveProjectCommand = new ButtonCommand((obj) =>
            {
                if (string.IsNullOrWhiteSpace(CurrentProjectFile) || (obj is bool saveAs && saveAs))
                {
                    // TODO: Move to a service for multi-plat/Avalonia/etc
                    var path = FileBrowserService.ChooseProjectDestination(Application.Current?.MainWindow, CurrentProjectFile);
                    if (path is null)
                        return;

                    CurrentProjectFile = path;
                    SaveProject(this, path);
                }
                else
                {
                    SaveProject(this, CurrentProjectFile);
                }
            });
            SaveProjectAsCommand = new ButtonCommand((obj) =>
            {
                // TODO: Move to a service for multi-plat/Avalonia/etc
                var path = FileBrowserService.ChooseProjectDestination(Application.Current?.MainWindow, CurrentProjectFile);
                if (path is null)
                    return;

                CurrentProjectFile = path;
                SaveProject(this, path);
            });
            RunScriptCommand = new ButtonCommand((obj) =>
            {
                if (obj is not Script script)
                    return;

                script.Run(this);
            });
        }

        public IReadOnlyList<string> ExportAnimations()
        {
            if (Animations.Count == 0)
                throw new InvalidOperationException(LocalizationManager.Get("NeedAnimation"));
            if (Animations.Any(animation => string.IsNullOrWhiteSpace(animation.OutputFolder)))
                throw new InvalidOperationException(LocalizationManager.Get("NeedOutputFolder"));
            if (Parts.Count == 0)
                throw new InvalidOperationException(LocalizationManager.Get("NeedPart"));

            var mergePlan = SkeletonMergePlan.Build(Parts, MatchOldCallOfDuty);
            var outputs = new List<string>(Animations.Count);
            foreach (var anim in Animations)
            {
                IKSettings leftHandIKSettings = new(
                    LeftIKStartBoneName,
                    LeftIKMidBoneName,
                    LeftIKEndBoneName,
                    LeftIKTargetBoneName);
                IKSettings rightHandIKSettings = new(
                    RightIKStartBoneName,
                    RightIKMidBoneName,
                    RightIKEndBoneName,
                    RightIKTargetBoneName);

                if (!string.IsNullOrWhiteSpace(anim.LeftIKTargetBoneName))
                    leftHandIKSettings.TargetBoneName = anim.LeftIKTargetBoneName;
                if (!string.IsNullOrWhiteSpace(anim.RightIKTargetBoneName))
                    rightHandIKSettings.TargetBoneName = anim.RightIKTargetBoneName;

                outputs.Add(AnimationConverter.Convert(
                    mergePlan,
                    anim,
                    leftHandIKSettings,
                    rightHandIKSettings,
                    OutputPrefix,
                    OutputSuffix,
                    OutputFormat,
                    CastAnimationOnly,
                    BakeRelevantBonesOnly,
                    MatchOldCallOfDuty));
            }

            return outputs;
        }

        public void RefreshLocalization()
        {
            foreach (var option in LayerTypeOptions)
                option.Refresh();
            foreach (var option in PartTypeOptions)
                option.Refresh();
            LocalizationRevision++;
        }

        public void SetDefaultOutputFormat(string? format)
        {
            OutputFormat = OutputFormatCatalog.Normalize(format);
            LocalizationManager.SetDefaultOutputFormat(OutputFormat);
        }

        public void SetDefaultCastAnimationOnly(bool enabled)
        {
            CastAnimationOnly = enabled;
            AppPreferences.DefaultCastAnimationOnly = enabled;
        }

        public void SetDefaultBakeRelevantBonesOnly(bool enabled)
        {
            BakeRelevantBonesOnly = enabled;
            AppPreferences.DefaultBakeRelevantBonesOnly = enabled;
        }

        public static int AddLayerFiles(IEnumerable<Animation> animations, IEnumerable<string> filePaths)
        {
            var targets = animations.Distinct().ToArray();
            var files = filePaths.Where(path => !string.IsNullOrWhiteSpace(path)).ToArray();
            foreach (var animation in targets)
            {
                foreach (var file in files)
                    animation.Layers.Add(new AnimationLayer(file, animation));
            }

            return targets.Length * files.Length;
        }

        public int AddAnimationFiles(IEnumerable<string> filePaths)
        {
            var files = filePaths.Where(path => !string.IsNullOrWhiteSpace(path)).ToArray();
            foreach (var file in files)
                Animations.Add(new Animation(file));

            return files.Length;
        }

        public int AddPartFiles(IEnumerable<string> filePaths)
        {
            var files = filePaths.Where(path => !string.IsNullOrWhiteSpace(path)).ToArray();
            foreach (var file in files)
                Parts.Add(new Part(this, file));

            return files.Length;
        }

        private void ImportAnimationFiles()
        {
            var files = FileBrowserService.ChooseCastFiles(Application.Current?.MainWindow, "DialogAddAnimation");
            AddAnimationFiles(files);
        }

        private static void ImportLayerFiles(IEnumerable<Animation> animations)
        {
            var targets = animations.Distinct().ToArray();
            if (targets.Length == 0)
                return;

            var files = FileBrowserService.ChooseCastFiles(Application.Current?.MainWindow, "DialogAddLayer");
            AddLayerFiles(targets, files);
        }

        private void ImportPartFiles()
        {
            var files = FileBrowserService.ChooseCastFiles(Application.Current?.MainWindow, "DialogAddPart");
            AddPartFiles(files);
        }

        public void LoadProjectFile(string filePath)
        {
            Logging.Logger.Info($"Loading project file: {filePath}");

            var prjFile = JsonSerializer.Deserialize<AlchemistProjectFile>(File.ReadAllText(filePath), new JsonSerializerOptions()
            {
                WriteIndented = true,
                ReferenceHandler = ReferenceHandler.Preserve
            });

            if (prjFile is null)
                return;

            EnableAnimationTrimming = prjFile.EnableAnimationTrimming;
            LeftIKStartBoneName     = prjFile.LeftIKStartBoneName;
            LeftIKMidBoneName       = prjFile.LeftIKMidBoneName;
            LeftIKEndBoneName       = prjFile.LeftIKEndBoneName;
            LeftIKTargetBoneName    = prjFile.LeftIKTargetBoneName;
            RightIKStartBoneName    = prjFile.RightIKStartBoneName;
            RightIKMidBoneName      = prjFile.RightIKMidBoneName;
            RightIKEndBoneName      = prjFile.RightIKEndBoneName;
            RightIKTargetBoneName   = prjFile.RightIKTargetBoneName;
            OutputPrefix            = prjFile.OutputPrefix;
            OutputSuffix            = prjFile.OutputSuffix;
            OutputFormat            = OutputFormatCatalog.Normalize(prjFile.OutputFormat);
            CastAnimationOnly       = prjFile.CastAnimationOnly;
            BakeRelevantBonesOnly   = prjFile.BakeRelevantBonesOnly;
            MatchOldCallOfDuty      = prjFile.MatchOldCallOfDuty;

            CurrentProjectFile = filePath;

            Animations.Clear();
            Parts.Clear();

            if (prjFile.Animations is not null)
            {
                foreach (var anim in prjFile.Animations)
                {
                    foreach (var layer in anim.Layers)
                    {
                        layer.Owner = anim;
                    }
                    Animations.Add(anim);
                }
            }

            if (prjFile.Parts is not null)
            {
                foreach (var part in prjFile.Parts)
                {
                    Parts.Add(part);

                    part.Owner = this;
                }
            }

            Logging.Logger.Info($"Loaded project file: {filePath}");
        }

        private void Worker_DoWork(object? sender, DoWorkEventArgs e)
        {
            if (sender is not BackgroundWorker worker)
                return;
            if (e.Argument is not MVVMItemList<Animation> animations)
                return;

            // Build IK Settings
            IKSettings leftHandIKSettings = new(
                LeftIKStartBoneName,
                LeftIKMidBoneName,
                LeftIKEndBoneName,
                LeftIKTargetBoneName);
            IKSettings rightHandIKSettings = new(
                RightIKStartBoneName,
                RightIKMidBoneName,
                RightIKEndBoneName,
                RightIKTargetBoneName);


            //foreach (var anim in animations)
            //{
            //    Converter.Convert(anim, leftHandIKSettings, rightHandIKSettings, OutputPrefix, OutputSuffix, OutputFormat);
            //    worker.ReportProgress(0);
            //}
        }

        private void Worker_ProgressChanged(object? sender, ProgressChangedEventArgs e)
        {
            Debug.WriteLine(e.ProgressPercentage);
        }

        public static void SaveProject(MainViewModel viewModel, string? fileName)
        {
            Logging.Logger.Info($"Saving project file: {fileName}");

            if (fileName is null)
                return;

            var prjFile = new AlchemistProjectFile()
            {
                EnableAnimationTrimming = viewModel.EnableAnimationTrimming,
                LeftIKStartBoneName = viewModel.LeftIKStartBoneName,
                LeftIKMidBoneName = viewModel.LeftIKMidBoneName,
                LeftIKEndBoneName = viewModel.LeftIKEndBoneName,
                LeftIKTargetBoneName = viewModel.LeftIKTargetBoneName,
                RightIKStartBoneName = viewModel.RightIKStartBoneName,
                RightIKMidBoneName = viewModel.RightIKMidBoneName,
                RightIKEndBoneName = viewModel.RightIKEndBoneName,
                RightIKTargetBoneName = viewModel.RightIKTargetBoneName,
                OutputPrefix = viewModel.OutputPrefix,
                OutputSuffix = viewModel.OutputSuffix,
                OutputFormat = viewModel.OutputFormat,
                CastAnimationOnly = viewModel.CastAnimationOnly,
                BakeRelevantBonesOnly = viewModel.BakeRelevantBonesOnly,
                MatchOldCallOfDuty = viewModel.MatchOldCallOfDuty,
                Animations = [.. viewModel.Animations],
                Parts = [.. viewModel.Parts]
            };

            File.WriteAllText(fileName, JsonSerializer.Serialize(prjFile, new JsonSerializerOptions()
            {
                WriteIndented = true,
                ReferenceHandler = ReferenceHandler.Preserve
            }));

            Logging.Logger.Info($"Saved project file: {fileName}");
        }

        public void AutoAdjustColumns(double width)
        {
            // Preserve usable editors on small windows; the list's horizontal
            // scrollbar exposes the remainder instead of shrinking fields to zero.
            var available = Math.Max(1180, width - 40);
            FileColumnWith = (int)(available * 0.25);
            IKSettingsColumnWith = (int)(available * 0.18);
            LayersColumnWith = (int)(available * 0.34);
            OutputColumnWith = (int)available - FileColumnWith - IKSettingsColumnWith - LayersColumnWith;
            var partsAvailable = Math.Max(820, width - 40);
            PartsSortWidth = 156;
            PartsFileColumnWith = (int)((partsAvailable - PartsSortWidth) * 0.60);
            PartsSettingsWidth = (int)partsAvailable - PartsFileColumnWith - PartsSortWidth;
        }

        public void Undo()
        {

        }

        public void Redo()
        {

        }

        public bool TryFindAnimation(string searchString, [NotNullWhen(true)] out Animation? animation)
        {
            animation = null;

            foreach (var anim in Animations)
            {
                if (FileSystemName.MatchesSimpleExpression(searchString, anim.Name, true))
                {
                    animation = anim;
                    return true;
                }
            }

            return false;
        }
    }
}
