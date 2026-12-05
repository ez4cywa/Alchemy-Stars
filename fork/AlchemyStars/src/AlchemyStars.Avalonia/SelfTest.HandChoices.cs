#nullable disable warnings
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading.Tasks;
using AlchemyStars.Engine;
using Cast.NET;
using Cast.NET.Nodes;
using RedFox.Graphics3D;
using RedFox.Graphics3D.Translation;

namespace AlchemyStars.Avalonia;

internal static partial class SelfTest
{
	public static int RunAutomaticHandsTests(string directory, string? realFile)
	{
		directory = Path.GetFullPath(directory);
		Directory.CreateDirectory(directory);
		string text = FileAt("reload");
		string lp = FileAt("pose_l");
		string rp = FileAt("pose_r");
		string grip = FileAt("pose_gripang");
		string verticalGrip = FileAt("pose_gripvert");
		string rightWithSuffix = FileAt("pose_r_gripvert");
		string barrel = FileAt("barhvylng_pose_l_gripang");
		string nested = Path.Combine(directory, "variants", "rex_vm_sm_test_pose_l_gripvert.cast");
		string other = Path.Combine(directory, "rex_vm_sm_other_pose_l.cast");
		string akimboLeftSource = AkimboFileAt("akimbo_l_xmag_reload");
		string akimboRightSource = AkimboFileAt("akimbo_r_xmag_reload");
		string akimboLeftPose = AkimboFileAt("akimbo_l_pose_l");
		string akimboRightPose = AkimboFileAt("akimbo_r_pose_r");
		string legacyAkimboLeftPose = AkimboFileAt("l_pose_akimbo");
		string legacyAkimboRightPose = AkimboFileAt("r_pose_akimbo_sp");
		Save(text, new string[2] { "tag_ik_loc_le", "tag_ik_loc_ri" });
		Save(lp, new string[1] { "j_wrist_le" });
		Save(rp, new string[1] { "j_wrist_ri" });
		Save(grip, new string[1] { "j_wrist_le" });
		Save(verticalGrip, "j_wrist_le");
		Save(rightWithSuffix, "j_wrist_ri");
		Save(barrel, new string[1] { "j_wrist_le" });
		Save(nested, new string[1] { "j_wrist_le" });
		Save(other, new string[1] { "j_wrist_le" });
		string text2 = FileAt("fire");
		Save(text2, new string[1] { "tag_ik_loc_ri" });
		using (MainWindowViewModel mainWindowViewModel = new MainWindowViewModel(new AnimationExportEngine(), new WorkspaceProjectStore(), new ApplicationPreferencesStore(Path.Combine(directory, "isolated-settings.json")), new SelfTestFilePicker()))
		{
			mainWindowViewModel.AddAnimationPaths(new string[] { text });
			WorkspaceAnimation selectedAnimation = mainWindowViewModel.SelectedAnimation;
			Require(!selectedAnimation.EnableLeftHandIK && !selectedAnimation.EnableRightHandIK && selectedAnimation.LeftHandPoseFile == "" && selectedAnimation.RightHandPoseFile == "" && selectedAnimation.LeftIKTargetBoneName == "" && selectedAnimation.RightIKTargetBoneName == "", "Import automatically applied hand settings");
			Require(mainWindowViewModel.LeftPoseCandidates.Any((HandFileCandidate c) => c.Path == lp) && mainWindowViewModel.RightPoseCandidates.Any((HandFileCandidate c) => c.Path == rp), "L/R pose candidates missing");
			Require(mainWindowViewModel.LeftPoseCandidates.All((HandFileCandidate c) => c.Path != rp && c.Path != other), "Wrong-hand or unrelated weapon candidate");
			Require(mainWindowViewModel.RightPoseCandidates.Select(candidate => candidate.Path).SequenceEqual([rp])
				&& mainWindowViewModel.LeftPoseCandidates.Any(candidate => candidate.Path == rightWithSuffix)
				&& mainWindowViewModel.LeftPoseCandidates.Any(candidate => candidate.Path == verticalGrip),
				"Only the pose_r suffix belongs to the ordinary right-hand list");
			Require(mainWindowViewModel.LeftPoseCandidates.Any((HandFileCandidate c) => c.Path == grip) && mainWindowViewModel.LeftPoseCandidates.Any((HandFileCandidate c) => c.Path == barrel) && mainWindowViewModel.LeftPoseCandidates.Any((HandFileCandidate c) => c.Path == nested), "Attachment variants or subfolder hidden");
			Require(mainWindowViewModel.LeftIkCandidates.Contains("tag_ik_loc_le") && mainWindowViewModel.RightIkCandidates.Contains("tag_ik_loc_ri") && !mainWindowViewModel.LeftIkCandidates.Contains("tag_ik_loc_ri"), "IK candidates not read or wrong side");
			Require((object)mainWindowViewModel.SelectedLeftPoseCandidate == null && mainWindowViewModel.SelectedLeftIkCandidate == null, "First candidate implicitly selected");
			mainWindowViewModel.SelectedLeftPoseCandidate = mainWindowViewModel.LeftPoseCandidates.Single((HandFileCandidate c) => c.Path == grip);
			mainWindowViewModel.SelectedRightPoseCandidate = mainWindowViewModel.RightPoseCandidates.Single((HandFileCandidate c) => c.Path == rp);
			mainWindowViewModel.SelectedLeftIkCandidate = "tag_ik_loc_le";
			Require(selectedAnimation.LeftHandPoseFile == grip && selectedAnimation.RightHandPoseFile == rp && selectedAnimation.LeftIKTargetBoneName == "tag_ik_loc_le" && !selectedAnimation.EnableLeftHandIK && !selectedAnimation.EnableRightHandIK, "Manual candidate selection failed or enabled IK");
			selectedAnimation.EnableLeftHandIK = true;
			selectedAnimation.RightIKTargetBoneName = "manual_custom_target";
			mainWindowViewModel.RefreshHandCandidates();
			mainWindowViewModel.SelectedLeftPoseCandidate = null;
			mainWindowViewModel.SelectedLeftIkCandidate = null;
			Require(selectedAnimation.LeftHandPoseFile == grip && selectedAnimation.LeftIKTargetBoneName == "tag_ik_loc_le" && selectedAnimation.EnableLeftHandIK && selectedAnimation.RightIKTargetBoneName == "manual_custom_target", "Refresh or binding deselection overwrote manual values");
			mainWindowViewModel.AddAnimationPaths(new string[] { text2 });
			mainWindowViewModel.SelectedAnimation = selectedAnimation;
			selectedAnimation.Name = text2;
			mainWindowViewModel.RefreshHandCandidates();
			Require(selectedAnimation.LeftHandPoseFile == grip && selectedAnimation.EnableLeftHandIK && selectedAnimation.RightIKTargetBoneName == "manual_custom_target", "Switching/source edit changed choices");
			selectedAnimation.Name = text;
			string filePath = Path.Combine(directory, "weapon.cast");
			CastNode castNode = new CastNode(CastNodeIdentifier.Root)
			{
				Hash = 1uL
			};
			ModelNode parent = new ModelNode
			{
				Parent = castNode,
				Hash = 2uL
			};
			SkeletonNode parent2 = new SkeletonNode
			{
				Parent = parent,
				Hash = 3uL
			};
			BoneNode boneNode = new BoneNode();
			boneNode.Parent = parent2;
			boneNode.Hash = 4uL;
			boneNode.AddString("n", "tag_ik_loc_le_foregrip");
			boneNode.AddValue("p", uint.MaxValue);
			int num = 1;
			List<CastNode> list = new List<CastNode>(num);
			CollectionsMarshal.SetCount(list, num);
			CollectionsMarshal.AsSpan(list)[0] = castNode;
			CastWriter.Save(filePath, new Cast.NET.Cast(list));
			mainWindowViewModel.Parts.Add(new WorkspacePart
			{
				FilePath = filePath
			});
			mainWindowViewModel.RefreshHandCandidates();
			Require(mainWindowViewModel.LeftIkCandidates.Contains("tag_ik_loc_le_foregrip"), "Model foregrip bone not listed");
			string filePath2 = Path.Combine(directory, "hand-candidates.aprj");
			new WorkspaceProjectStore().Save(mainWindowViewModel.Workspace, filePath2);
			WorkspaceAnimation workspaceAnimation = new WorkspaceProjectStore().Load(filePath2).Animations[0];
			Require(workspaceAnimation.LeftHandPoseFile == grip && workspaceAnimation.RightIKTargetBoneName == "manual_custom_target" && workspaceAnimation.EnableLeftHandIK, "Project roundtrip lost choices");
			string[] array = Array.Empty<string>();
			string[] array2 = Array.Empty<string>();
			string[] array3 = Array.Empty<string>();
			if (realFile != null)
			{
				byte[] array4 = SHA256.HashData(File.ReadAllBytes(realFile));
				mainWindowViewModel.NewProject();
				mainWindowViewModel.AddAnimationPaths(new string[] { realFile });
				array = mainWindowViewModel.LeftPoseCandidates.Select((HandFileCandidate c) => c.Path).ToArray();
				array2 = mainWindowViewModel.RightPoseCandidates.Select((HandFileCandidate c) => c.Path).ToArray();
				array3 = mainWindowViewModel.LeftIkCandidates.Concat(mainWindowViewModel.RightIkCandidates).ToArray();
				string[] array5 = new string[3] { "rex_vm_sm_mpapa7_pose_l.cast", "rex_vm_sm_mpapa7_pose_gripang.cast", "rex_vm_sm_mpapa7_pose_gripvert.cast" };
				foreach (string name in array5)
				{
					Require(array.Any((string p) => Path.GetFileName(p) == name), "Real MP7 left variant missing: " + name);
				}
				Require(array2.Any((string p) => Path.GetFileName(p) == "rex_vm_sm_mpapa7_pose_r.cast"), "Real MP7 right pose missing");
				Require(((ReadOnlySpan<string>)array3).Contains("tag_ik_loc_le") && ((ReadOnlySpan<string>)array3).Contains("tag_ik_loc_ri"), "Real IK targets missing");
				Require(mainWindowViewModel.SelectedAnimation.LeftHandPoseFile == "" && !mainWindowViewModel.SelectedAnimation.EnableLeftHandIK, "Real-file import auto-applied choices");
				Require(((ReadOnlySpan<byte>)array4).SequenceEqual((ReadOnlySpan<byte>)SHA256.HashData(File.ReadAllBytes(realFile))), "Source CAST modified");
				new WorkspaceProjectStore().Save(mainWindowViewModel.Workspace, Path.Combine(directory, "real-mp7.aprj"));
			}
			Save(akimboLeftSource, "j_wrist_le");
			Save(akimboRightSource, "j_wrist_ri");
			Save(akimboLeftPose, "j_wrist_le");
			Save(akimboRightPose, "j_wrist_ri");
			Save(legacyAkimboLeftPose, "j_wrist_le");
			Save(legacyAkimboRightPose, "j_wrist_ri");
			mainWindowViewModel.NewProject();
			mainWindowViewModel.AddAnimationPaths([akimboLeftSource, akimboRightSource]);
			foreach (WorkspaceAnimation source in mainWindowViewModel.Animations)
			{
				mainWindowViewModel.SelectedAnimation = source;
				var leftPoses = mainWindowViewModel.LeftPoseCandidates.Select(candidate => candidate.Path).ToHashSet();
				var rightPoses = mainWindowViewModel.RightPoseCandidates.Select(candidate => candidate.Path).ToHashSet();
				Require(leftPoses.Contains(akimboLeftPose) && leftPoses.Contains(legacyAkimboLeftPose)
					&& rightPoses.Contains(akimboRightPose) && rightPoses.Contains(legacyAkimboRightPose)
					&& !leftPoses.Overlaps(rightPoses), "Both akimbo naming styles must resolve by hand from either source");
			}
			using (FileStream utf8Json = File.Create(Path.Combine(directory, "results.json")))
			{
				using Utf8JsonWriter utf8JsonWriter = new Utf8JsonWriter(utf8Json, new JsonWriterOptions
				{
					Indented = true
				});
				utf8JsonWriter.WriteStartObject();
				utf8JsonWriter.WriteBoolean("passed", value: true);
				utf8JsonWriter.WriteString("cases", "candidate-only import; exact pose_r suffix; grip variants; akimbo side and family matching; subfolders; weapon isolation; explicit selection; no auto-enable; refresh/switch preservation; model bones; persistence; source unchanged");
				utf8JsonWriter.WriteStartArray("realLeftPoses");
				string[] array5 = array;
				foreach (string value in array5)
				{
					utf8JsonWriter.WriteStringValue(value);
				}
				utf8JsonWriter.WriteEndArray();
				utf8JsonWriter.WriteStartArray("realRightPoses");
				array5 = array2;
				foreach (string value2 in array5)
				{
					utf8JsonWriter.WriteStringValue(value2);
				}
				utf8JsonWriter.WriteEndArray();
				utf8JsonWriter.WriteStartArray("realIkTargets");
				array5 = array3;
				foreach (string value3 in array5)
				{
					utf8JsonWriter.WriteStringValue(value3);
				}
				utf8JsonWriter.WriteEndArray();
				utf8JsonWriter.WriteEndObject();
			}
			Console.WriteLine("Hand candidate lists and manual selection: PASS");
			return 0;
		}
		string FileAt(string text3)
		{
			return Path.Combine(directory, "rex_vm_sm_test_" + text3 + ".cast");
		}
		string AkimboFileAt(string stem) => Path.Combine(directory, "rex_vm_pi_dualtest_" + stem + ".cast");
		static void Save(string path, params string[] targets)
		{
			Directory.CreateDirectory(Path.GetDirectoryName(path));
			CastNode castNode2 = new CastNode(CastNodeIdentifier.Root)
			{
				Hash = 1uL
			};
			AnimationNode animationNode = new AnimationNode
			{
				Parent = castNode2,
				Hash = 2uL
			};
			animationNode.AddValue("fr", 30f);
			ulong num2 = 3uL;
			foreach (string value4 in targets)
			{
				CurveNode curveNode = new CurveNode();
				curveNode.Parent = animationNode;
				curveNode.Hash = num2++;
				curveNode.AddString("nn", value4);
				curveNode.AddString("kp", "tx");
				curveNode.AddValue("kb", (byte)0);
				curveNode.AddValue("kv", 0f);
			}
			int i = 1;
			List<CastNode> list2 = new List<CastNode>(i);
			CollectionsMarshal.SetCount(list2, i);
			CollectionsMarshal.AsSpan(list2)[0] = castNode2;
			CastWriter.Save(path, new Cast.NET.Cast(list2));
		}
	}

	public static int RunHandChoiceMemoryTests(string directory)
	{
		directory = Path.GetFullPath(directory);
		Directory.CreateDirectory(directory);
		List<string> list = new List<string>();
		string text = Save("fire", new string[2] { "tag_ik_loc_le", "tag_ik_loc_ri" });
		string text2 = Save("reload", new string[2] { "tag_ik_loc_le", "tag_ik_loc_ri" });
		string text3 = Save("inspect", new string[2] { "tag_ik_loc_le", "tag_ik_loc_ri" });
		string text4 = Save("raise", new string[2] { "tag_ik_loc_le", "tag_ik_loc_ri" });
		string text5 = Save("drop", new string[2] { "tag_ik_loc_le", "tag_ik_loc_ri" });
		string grip = Save("pose_l_gripang", new string[1] { "j_wrist_le" });
		string vertical = Save("pose_l_gripvert", new string[1] { "j_wrist_le" });
		string right = Save("pose_r", new string[1] { "j_wrist_ri" });
		using (MainWindowViewModel mainWindowViewModel = Vm("original"))
		{
			mainWindowViewModel.AddAnimationPaths(new string[3] { text, text2, text3 });
			WorkspaceAnimation workspaceAnimation = (mainWindowViewModel.SelectedAnimation = mainWindowViewModel.Animations[0]);
			Require(mainWindowViewModel.Animations.All((WorkspaceAnimation a) => a.LeftHandPoseFile == "" && !a.EnableLeftHandIK), "Import chose hands before any user choice");
			mainWindowViewModel.SelectedLeftPoseCandidate = mainWindowViewModel.LeftPoseCandidates.Single((HandFileCandidate c) => c.Path == grip);
			mainWindowViewModel.SelectedRightPoseCandidate = mainWindowViewModel.RightPoseCandidates.Single((HandFileCandidate c) => c.Path == right);
			mainWindowViewModel.SelectedLeftIkCandidate = "tag_ik_loc_le";
			mainWindowViewModel.SelectedRightIkCandidate = "tag_ik_loc_ri";
			workspaceAnimation.EnableLeftHandIK = true;
			workspaceAnimation.EnableRightHandIK = true;
			Require(mainWindowViewModel.Animations.All((WorkspaceAnimation a) => a.LeftHandPoseFile == grip && a.RightHandPoseFile == right && a.LeftIKTargetBoneName == "tag_ik_loc_le" && a.RightIKTargetBoneName == "tag_ik_loc_ri" && a.EnableLeftHandIK && a.EnableRightHandIK), "Existing unconfigured rows did not inherit choices");
			list.Add("existing unconfigured rows inherit all six explicit choices without being visited");
			mainWindowViewModel.AddAnimationPaths(new string[2] { text4, text5 });
			Require(mainWindowViewModel.Animations.All((WorkspaceAnimation a) => a.LeftHandPoseFile == grip && a.EnableLeftHandIK && a.EnableRightHandIK), "Batch import did not inherit choices");
			foreach (WorkspaceAnimation animation in mainWindowViewModel.Animations)
			{
				mainWindowViewModel.SelectedAnimation = animation;
				mainWindowViewModel.RefreshHandCandidates();
				Require(mainWindowViewModel.SelectedLeftPoseCandidate?.Path == grip && mainWindowViewModel.SelectedRightPoseCandidate?.Path == right && mainWindowViewModel.SelectedLeftIkCandidate == "tag_ik_loc_le" && mainWindowViewModel.SelectedRightIkCandidate == "tag_ik_loc_ri", "Switch or refresh lost displayed selections");
			}
			list.Add("batch import, switching and refresh retain values and selected candidate display");
			WorkspaceAnimation workspaceAnimation3 = (mainWindowViewModel.SelectedAnimation = mainWindowViewModel.Animations[1]);
			mainWindowViewModel.SelectedLeftPoseCandidate = mainWindowViewModel.LeftPoseCandidates.Single((HandFileCandidate c) => c.Path == vertical);
			workspaceAnimation3.EnableRightHandIK = false;
			Require(workspaceAnimation.LeftHandPoseFile == grip && workspaceAnimation.EnableRightHandIK, "An individual prior choice was overwritten");
			Require(mainWindowViewModel.Animations[2].LeftHandPoseFile == vertical && !mainWindowViewModel.Animations[2].EnableRightHandIK, "Inherited fields did not follow changed defaults");
			AnimationExportRequest animationExportRequest = new WorkspaceProjectStore().CreateExportRequest(mainWindowViewModel.Workspace);
			Require(animationExportRequest.Animations[2].LeftHandPoseFile == vertical && !animationExportRequest.Animations[2].EnableRightHandIk, "Batch export request lost inherited settings");
			list.Add("individual overrides preserved; inherited rows follow changed pose and explicit IK off; export request agrees");
			WorkspaceAnimation workspaceAnimation5 = (mainWindowViewModel.SelectedAnimation = mainWindowViewModel.Animations[2]);
			workspaceAnimation5.LeftHandPoseFile = "";
			workspaceAnimation5.LeftIKTargetBoneName = "";
			workspaceAnimation5.EnableLeftHandIK = false;
			mainWindowViewModel.RefreshHandCandidates();
			mainWindowViewModel.SelectedAnimation = workspaceAnimation;
			mainWindowViewModel.SelectedAnimation = workspaceAnimation5;
			Require(workspaceAnimation5.LeftHandPoseFile == "" && workspaceAnimation5.LeftIKTargetBoneName == "" && !workspaceAnimation5.EnableLeftHandIK, "An explicit clear was refilled");
			list.Add("explicit empty pose, empty target and disabled IK survive switch and refresh");
			mainWindowViewModel.SelectedAnimation = workspaceAnimation3;
			workspaceAnimation3.LeftHandPoseFile = grip;
			workspaceAnimation3.LeftHandPoseFile = vertical;
			workspaceAnimation3.LeftIKTargetBoneName = "custom_saved_target";
			workspaceAnimation3.EnableLeftHandIK = true;
			string filePath = Path.Combine(directory, "hand-memory.aprj");
			new WorkspaceProjectStore().Save(mainWindowViewModel.Workspace, filePath);
			using MainWindowViewModel mainWindowViewModel2 = Vm("restored");
			mainWindowViewModel2.LoadProject(filePath);
			Require(mainWindowViewModel2.Workspace.HandChoices?.LeftPose == vertical && mainWindowViewModel2.Workspace.HandChoices.RightEnabled == false, "Project lost current defaults");
			Require(mainWindowViewModel2.Animations[0].LeftHandPoseFile == grip && mainWindowViewModel2.Animations[0].EnableRightHandIK, "Reload lost original individual overrides");
			Require(mainWindowViewModel2.Animations[2].LeftHandPoseFile == "" && !mainWindowViewModel2.Animations[2].EnableLeftHandIK, "Reload lost explicit cleared override");
			string item = Save("lower", new string[2] { "tag_ik_loc_le", "tag_ik_loc_ri" });
			mainWindowViewModel2.AddAnimationPaths(new string[] { item });
			Require(mainWindowViewModel2.SelectedAnimation.LeftHandPoseFile == vertical && mainWindowViewModel2.SelectedAnimation.LeftIKTargetBoneName == "custom_saved_target" && mainWindowViewModel2.SelectedAnimation.EnableLeftHandIK && !mainWindowViewModel2.SelectedAnimation.EnableRightHandIK, "New task after project reload did not inherit saved defaults");
			Require(SharedBaseAnimationBatch.Create(mainWindowViewModel2.SelectedAnimation, new string[] { text2 })[0].HandChoiceOverrides == mainWindowViewModel2.SelectedAnimation.HandChoiceOverrides, "Shared-base clone lost inheritance metadata");
			WorkspaceDocument workspaceDocument = WorkspaceProjectStore.Snapshot(mainWindowViewModel2.Workspace);
			Require(workspaceDocument.HandChoices?.LeftPose == vertical && workspaceDocument.Animations[2].HandChoiceOverrides == mainWindowViewModel2.Animations[2].HandChoiceOverrides, "Workspace snapshot lost hand metadata");
			list.Add("save/load, new task after reload, snapshots and shared-base clone retain defaults and overrides");
			string filePath2 = Path.Combine(directory, "legacy.aprj");
			WorkspaceDocument workspaceDocument2 = WorkspaceDocument.Create();
			workspaceDocument2.Animations.Add(new WorkspaceAnimation
			{
				Name = text,
				LeftHandPoseFile = grip,
				RightHandPoseFile = right,
				EnableLeftHandIK = true,
				EnableRightHandIK = false,
				LeftIKTargetBoneName = "tag_ik_loc_le"
			});
			workspaceDocument2.Animations.Add(new WorkspaceAnimation
			{
				Name = text2,
				EnableLeftHandIK = false,
				EnableRightHandIK = false
			});
			new WorkspaceProjectStore().Save(workspaceDocument2, filePath2);
			mainWindowViewModel2.LoadProject(filePath2);
			Require(mainWindowViewModel2.Animations[0].LeftHandPoseFile == grip && mainWindowViewModel2.Animations[1].LeftHandPoseFile == grip && mainWindowViewModel2.Animations[1].EnableLeftHandIK && !mainWindowViewModel2.Animations[1].EnableRightHandIK, "Old project did not preserve and reuse its configured hand settings");
			list.Add("legacy project preserves configured fields and supplies unconfigured rows");
			mainWindowViewModel2.NewProject();
			mainWindowViewModel2.AddAnimationPaths(new string[] { text });
			Require(mainWindowViewModel2.SelectedAnimation.LeftHandPoseFile == "" && mainWindowViewModel2.SelectedAnimation.RightHandPoseFile == "" && !mainWindowViewModel2.SelectedAnimation.EnableLeftHandIK && !mainWindowViewModel2.SelectedAnimation.EnableRightHandIK, "Choices leaked to a new project");
			mainWindowViewModel2.LoadProject(Path.Combine(directory, "missing.aprj"));
			Require(mainWindowViewModel2.Workspace.HandChoices == null, "Failed load reintroduced another project's defaults");
			list.Add("new projects remain independent; no automatic candidate guessing");
			using (FileStream utf8Json = File.Create(Path.Combine(directory, "results.json")))
			{
				using Utf8JsonWriter utf8JsonWriter = new Utf8JsonWriter(utf8Json, new JsonWriterOptions
				{
					Indented = true
				});
				utf8JsonWriter.WriteStartObject();
				utf8JsonWriter.WriteBoolean("passed", value: true);
				utf8JsonWriter.WriteStartArray("cases");
				foreach (string item2 in list)
				{
					utf8JsonWriter.WriteStringValue(item2);
				}
				utf8JsonWriter.WriteEndArray();
				utf8JsonWriter.WriteEndObject();
			}
			Console.WriteLine("Hand choices remembered and inherited: PASS");
			return 0;
		}
		string Save(string suffix, params string[] bones)
		{
			string text6 = Path.Combine(directory, "rex_vm_ar_test_" + suffix + ".cast");
			CastNode castNode = new CastNode(CastNodeIdentifier.Root)
			{
				Hash = 1uL
			};
			AnimationNode animationNode = new AnimationNode
			{
				Parent = castNode,
				Hash = 2uL
			};
			animationNode.AddValue("fr", 30f);
			ulong num = 3uL;
			foreach (string value in bones)
			{
				CurveNode curveNode = new CurveNode();
				curveNode.Parent = animationNode;
				curveNode.Hash = num++;
				curveNode.AddString("nn", value);
				curveNode.AddString("kp", "tx");
				curveNode.AddValue("kb", (byte)0);
				curveNode.AddValue("kv", 0f);
			}
			int i = 1;
			List<CastNode> list2 = new List<CastNode>(i);
			CollectionsMarshal.SetCount(list2, i);
			CollectionsMarshal.AsSpan(list2)[0] = castNode;
			CastWriter.Save(text6, new Cast.NET.Cast(list2));
			return text6;
		}
		MainWindowViewModel Vm(string label)
		{
			return new MainWindowViewModel(new AnimationExportEngine(), new WorkspaceProjectStore(), new ApplicationPreferencesStore(Path.Combine(directory, label + "-settings.json")), new SelfTestFilePicker());
		}
	}

}
