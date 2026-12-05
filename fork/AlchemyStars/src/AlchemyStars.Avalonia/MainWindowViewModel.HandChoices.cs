using Cast.NET;
using Cast.NET.Nodes;

namespace AlchemyStars.Avalonia;

public sealed partial class MainWindowViewModel
{
	private bool refreshingHandCandidates;

	private string handScanWarning = string.Empty;

	private readonly Dictionary<string, (long Modified, long Length, string[] Names)> handBoneCache = new Dictionary<string, (long, long, string[])>(StringComparer.OrdinalIgnoreCase);

	private bool applyingHandChoices;

	public IReadOnlyList<HandFileCandidate> LeftPoseCandidates { get; private set; } = Array.Empty<HandFileCandidate>();

	public IReadOnlyList<HandFileCandidate> RightPoseCandidates { get; private set; } = Array.Empty<HandFileCandidate>();

	public IReadOnlyList<string> LeftIkCandidates { get; private set; } = Array.Empty<string>();

	public IReadOnlyList<string> RightIkCandidates { get; private set; } = Array.Empty<string>();

	public string HandCandidatesLabel
	{
		get
		{
			if (!IsChinese)
			{
				return "Refresh candidates from files";
			}
			return "刷新已有文件候选列表";
		}
	}

	public string HandCandidatesHint
	{
		get
		{
			if (!IsChinese)
			{
				return "Candidates come from existing files. Your choices become project defaults for new tasks and fields without individual overrides, including IK switches.";
			}
			return "下拉列表由已有文件生成。选择后记为本工程默认，新增动画和未单独设置的条目自动沿用；IK 开关也会记住。";
		}
	}

	public string HandCandidatesStatus => (IsChinese ? $"姿势 左 {LeftPoseCandidates.Count} / 右 {RightPoseCandidates.Count}；IK 目标 左 {LeftIkCandidates.Count} / 右 {RightIkCandidates.Count}" : $"Poses L {LeftPoseCandidates.Count} / R {RightPoseCandidates.Count}; IK targets L {LeftIkCandidates.Count} / R {RightIkCandidates.Count}") + handScanWarning;

	public HandFileCandidate? SelectedLeftPoseCandidate
	{
		get
		{
			return LeftPoseCandidates.FirstOrDefault((HandFileCandidate c) => c.Path.Equals(SelectedAnimation?.LeftHandPoseFile, StringComparison.OrdinalIgnoreCase));
		}
		set
		{
			if (!refreshingHandCandidates && value != null)
			{
				WorkspaceAnimation? workspaceAnimation = SelectedAnimation;
				if (workspaceAnimation != null)
				{
					workspaceAnimation.LeftHandPoseFile = value.Path;
				}
			}
		}
	}

	public HandFileCandidate? SelectedRightPoseCandidate
	{
		get
		{
			return RightPoseCandidates.FirstOrDefault((HandFileCandidate c) => c.Path.Equals(SelectedAnimation?.RightHandPoseFile, StringComparison.OrdinalIgnoreCase));
		}
		set
		{
			if (!refreshingHandCandidates && value != null)
			{
				WorkspaceAnimation? workspaceAnimation = SelectedAnimation;
				if (workspaceAnimation != null)
				{
					workspaceAnimation.RightHandPoseFile = value.Path;
				}
			}
		}
	}

	public string? SelectedLeftIkCandidate
	{
		get
		{
			return LeftIkCandidates.FirstOrDefault((string c) => c == SelectedAnimation?.LeftIKTargetBoneName);
		}
		set
		{
			if (!refreshingHandCandidates && value != null)
			{
				WorkspaceAnimation? workspaceAnimation = SelectedAnimation;
				if (workspaceAnimation != null)
				{
					workspaceAnimation.LeftIKTargetBoneName = value;
				}
			}
		}
	}

	public string? SelectedRightIkCandidate
	{
		get
		{
			return RightIkCandidates.FirstOrDefault((string c) => c == SelectedAnimation?.RightIKTargetBoneName);
		}
		set
		{
			if (!refreshingHandCandidates && value != null)
			{
				WorkspaceAnimation? workspaceAnimation = SelectedAnimation;
				if (workspaceAnimation != null)
				{
					workspaceAnimation.RightIKTargetBoneName = value;
				}
			}
		}
	}

	private void RaiseHandSelections()
	{
		bool flag = refreshingHandCandidates;
		refreshingHandCandidates = true;
		try
		{
			OnPropertyChanged("SelectedLeftPoseCandidate");
			OnPropertyChanged("SelectedRightPoseCandidate");
			OnPropertyChanged("SelectedLeftIkCandidate");
			OnPropertyChanged("SelectedRightIkCandidate");
		}
		finally
		{
			refreshingHandCandidates = flag;
		}
	}

	public void RefreshHandCandidates()
	{
		if (refreshingHandCandidates)
		{
			return;
		}
		refreshingHandCandidates = true;
		try
		{
			List<HandFileCandidate> list = new List<HandFileCandidate>();
			List<HandFileCandidate> list2 = new List<HandFileCandidate>();
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			int num = 0;
			WorkspaceAnimation? workspaceAnimation = SelectedAnimation;
			if (workspaceAnimation != null)
			{
				string[] array = new string[1] { workspaceAnimation.Name }.Concat(workspaceAnimation.Layers.Select((WorkspaceLayer l) => l.Name)).Where(File.Exists).ToArray();
				HashSet<string> hashSet2 = (from f in array.Select(Family)
					where f.Length > 0
					select f).ToHashSet<string>(StringComparer.OrdinalIgnoreCase);
				IEnumerable<string> enumerable = (from d in array.Concat(new string[2] { workspaceAnimation.LeftHandPoseFile, workspaceAnimation.RightHandPoseFile }.Where(File.Exists)).Select(Path.GetDirectoryName)
					where !string.IsNullOrEmpty(d)
					select d).Distinct<string>(StringComparer.OrdinalIgnoreCase);
				HashSet<string> hashSet3 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				foreach (string item3 in enumerable)
				{
					try
					{
						foreach (string item4 in Directory.EnumerateFiles(item3, "*.cast", new EnumerationOptions
						{
							RecurseSubdirectories = true,
							IgnoreInaccessible = true,
							AttributesToSkip = FileAttributes.ReparsePoint
						}))
						{
							hashSet3.Add(Path.GetFullPath(item4));
						}
					}
					catch (IOException)
					{
						num++;
					}
					catch (UnauthorizedAccessException)
					{
						num++;
					}
				}
				foreach (string item5 in hashSet3.OrderBy<string, string>((string p) => p, StringComparer.OrdinalIgnoreCase))
				{
					string[] poseTokens = Tokens(item5);
					int poseIndex = Array.FindIndex(poseTokens, token => token is "pose" or "handpose");
					if (poseIndex < 0)
					{
						continue;
					}
					string family = Family(item5);
					if (hashSet2.Count <= 0 || family.Length <= 0 || hashSet2.Any((string f) => family.Equals(f, StringComparison.OrdinalIgnoreCase) || f.StartsWith(family + "_", StringComparison.OrdinalIgnoreCase) || family.StartsWith(f + "_", StringComparison.OrdinalIgnoreCase)))
					{
						var candidates = IsRightPose(poseTokens, poseIndex) ? list2 : list;
						candidates.Add(new HandFileCandidate(item5));
					}
				}
				HashSet<string> hashSet4 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				foreach (string item6 in enumerable)
				{
					string path = Path.Combine(Path.GetDirectoryName(item6) ?? item6, "models");
					if (!Directory.Exists(path) || hashSet2.Count == 0)
					{
						continue;
					}
					try
					{
						foreach (string item7 in Directory.EnumerateFiles(path, "*.cast", new EnumerationOptions
						{
							RecurseSubdirectories = true,
							IgnoreInaccessible = true,
							AttributesToSkip = FileAttributes.ReparsePoint
						}))
						{
							string stem = Path.GetFileNameWithoutExtension(item7);
							if (hashSet2.Any((string f) => stem.Contains(f, StringComparison.OrdinalIgnoreCase)) && (!stem.Contains("_LOD", StringComparison.OrdinalIgnoreCase) || stem.EndsWith("_LOD0", StringComparison.OrdinalIgnoreCase)))
							{
								hashSet4.Add(item7);
							}
						}
					}
					catch (IOException)
					{
						num++;
					}
					catch (UnauthorizedAccessException)
					{
						num++;
					}
				}
				foreach (string item8 in array.Concat(Parts.Select((WorkspacePart p) => p.FilePath)).Concat(hashSet4).Where(File.Exists)
					.Distinct<string>(StringComparer.OrdinalIgnoreCase))
				{
					try
					{
						string[] array3 = ReadHandBones(item8);
						foreach (string item2 in array3)
						{
							hashSet.Add(item2);
						}
					}
					catch (Exception ex5) when (!(ex5 is OutOfMemoryException))
					{
						num++;
					}
				}
			}
			LeftPoseCandidates = list;
			RightPoseCandidates = list2;
			LeftIkCandidates = hashSet.Where((string n) => HasSide(Tokens(n), left: true) || !HasSide(Tokens(n), left: false)).Order<string>(StringComparer.OrdinalIgnoreCase).ToArray();
			RightIkCandidates = hashSet.Where((string n) => HasSide(Tokens(n), left: false) || !HasSide(Tokens(n), left: true)).Order<string>(StringComparer.OrdinalIgnoreCase).ToArray();
			handScanWarning = ((num == 0) ? string.Empty : (IsChinese ? $"；{num} 个来源未能读取" : $"; {num} sources could not be read"));
			OnPropertyChanged("LeftPoseCandidates");
			OnPropertyChanged("RightPoseCandidates");
			OnPropertyChanged("LeftIkCandidates");
			OnPropertyChanged("RightIkCandidates");
			OnPropertyChanged("HandCandidatesStatus");
			RaiseHandSelections();
		}
		finally
		{
			refreshingHandCandidates = false;
		}
	}

	private static string[] Tokens(string path)
	{
		return Path.GetFileNameWithoutExtension(path).ToLowerInvariant().Split('_', StringSplitOptions.RemoveEmptyEntries);
	}

	private static bool IsRightPose(string[] tokens, int poseIndex)
	{
		int akimboIndex = Array.IndexOf(tokens, "akimbo");
		if (akimboIndex < 0)
		{
			return poseIndex == tokens.Length - 2 && tokens[poseIndex] == "pose" && tokens[^1] == "r";
		}

		int sideIndex = poseIndex + 1;
		if (sideIndex >= tokens.Length || !IsPoseSide(tokens[sideIndex]))
		{
			sideIndex = AkimboSideBeforeAction(tokens, poseIndex, akimboIndex);
		}
		return sideIndex >= 0 && tokens[sideIndex] is "r" or "ri" or "right";
	}

	private static bool IsPoseSide(string token) => token is "l" or "le" or "left" or "r" or "ri" or "right";

	private static int AkimboSideBeforeAction(string[] tokens, int actionIndex, int akimboIndex)
	{
		if (akimboIndex + 1 < actionIndex && IsPoseSide(tokens[akimboIndex + 1]))
		{
			return akimboIndex + 1;
		}
		if (actionIndex > 0 && IsPoseSide(tokens[actionIndex - 1]))
		{
			return actionIndex - 1;
		}
		return akimboIndex > 0 && akimboIndex < actionIndex && IsPoseSide(tokens[akimboIndex - 1])
			? akimboIndex - 1 : -1;
	}

	private static bool HasSide(string[] tokens, bool left)
	{
		return tokens.Any(delegate(string t)
		{
			bool result;
			if (left)
			{
				switch (t)
				{
				case "l":
				case "le":
				case "left":
					result = true;
					break;
				default:
					result = false;
					break;
				}
				return result;
			}
			switch (t)
			{
			case "r":
			case "ri":
			case "right":
				result = true;
				break;
			default:
				result = false;
				break;
			}
			return result;
		});
	}

	private static string Family(string path)
	{
		string[] array = Tokens(path);
		int num = Array.FindIndex(array, delegate(string t)
		{
			switch (t)
			{
			case "idle":
			case "walk":
			case "fire":
			case "pose":
			case "hand":
			case "ads":
			case "jog":
			case "reload":
			case "sprint":
			case "raise":
			case "super":
			case "lower":
			case "melee":
			case "inspect":
			case "handpose":
				return true;
			default:
				return false;
			}
		});
		if (num >= 0)
		{
			int akimboIndex = Array.IndexOf(array, "akimbo");
			if (akimboIndex < 0)
			{
				return string.Join('_', array[..num]);
			}

			int sideIndex = AkimboSideBeforeAction(array, num, akimboIndex);
			var familyTokens = array[..num].Where((_, index) => index != sideIndex);
			return string.Join('_', akimboIndex < num ? familyTokens : familyTokens.Append("akimbo"));
		}
		return string.Empty;
	}

	private static IEnumerable<CastNode> WalkHandNodes(CastNode node)
	{
		yield return node;
		foreach (CastNode child in node.Children)
		{
			foreach (CastNode item in WalkHandNodes(child))
			{
				yield return item;
			}
		}
	}

	private string[] ReadHandBones(string path)
	{
		FileInfo fileInfo = new FileInfo(path);
		if (handBoneCache.TryGetValue(path, out (long, long, string[]) value) && value.Item1 == fileInfo.LastWriteTimeUtc.Ticks && value.Item2 == fileInfo.Length)
		{
			return value.Item3;
		}
		string[] array = (from name in CastReader.Load(path).RootNodes.SelectMany(WalkHandNodes).Select(delegate(CastNode node)
			{
				if (node is BoneNode boneNode)
				{
					return boneNode.Name;
				}
				return (node is CurveNode curveNode) ? curveNode.NodeName : string.Empty;
			})
			where !string.IsNullOrWhiteSpace(name) && (name.Contains("ik", StringComparison.OrdinalIgnoreCase) || name.Contains("foregrip", StringComparison.OrdinalIgnoreCase))
			select name).Distinct<string>(StringComparer.OrdinalIgnoreCase).ToArray();
		handBoneCache[path] = (fileInfo.LastWriteTimeUtc.Ticks, fileInfo.Length, array);
		return array;
	}

	private static bool HasHandChoices(WorkspaceAnimation animation)
	{
		if (string.IsNullOrWhiteSpace(animation.LeftHandPoseFile) && string.IsNullOrWhiteSpace(animation.RightHandPoseFile) && string.IsNullOrWhiteSpace(animation.LeftIKTargetBoneName) && string.IsNullOrWhiteSpace(animation.RightIKTargetBoneName) && !animation.EnableLeftHandIK)
		{
			return animation.EnableRightHandIK;
		}
		return true;
	}

	private static void InitializeHandOverrides(WorkspaceAnimation animation)
	{
		if (!animation.HandChoiceOverrides.HasValue)
		{
			HandChoiceFields handChoiceFields = HandChoiceFields.None;
			if (!string.IsNullOrWhiteSpace(animation.LeftHandPoseFile))
			{
				handChoiceFields |= HandChoiceFields.LeftPose;
			}
			if (!string.IsNullOrWhiteSpace(animation.RightHandPoseFile))
			{
				handChoiceFields |= HandChoiceFields.RightPose;
			}
			if (!string.IsNullOrWhiteSpace(animation.LeftIKTargetBoneName))
			{
				handChoiceFields |= HandChoiceFields.LeftTarget;
			}
			if (!string.IsNullOrWhiteSpace(animation.RightIKTargetBoneName))
			{
				handChoiceFields |= HandChoiceFields.RightTarget;
			}
			if ((handChoiceFields & (HandChoiceFields.LeftPose | HandChoiceFields.LeftTarget)) != HandChoiceFields.None || animation.EnableLeftHandIK)
			{
				handChoiceFields |= HandChoiceFields.LeftEnabled;
			}
			if ((handChoiceFields & (HandChoiceFields.RightPose | HandChoiceFields.RightTarget)) != HandChoiceFields.None || animation.EnableRightHandIK)
			{
				handChoiceFields |= HandChoiceFields.RightEnabled;
			}
			animation.HandChoiceOverrides = handChoiceFields;
		}
	}

	private void SeedHandChoices(WorkspaceAnimation animation)
	{
		if (Workspace.HandChoices == null && HasHandChoices(animation))
		{
			Workspace.HandChoices = new WorkspaceHandChoices
			{
				LeftPose = (string.IsNullOrWhiteSpace(animation.LeftHandPoseFile) ? null : animation.LeftHandPoseFile),
				RightPose = (string.IsNullOrWhiteSpace(animation.RightHandPoseFile) ? null : animation.RightHandPoseFile),
				LeftTarget = (string.IsNullOrWhiteSpace(animation.LeftIKTargetBoneName) ? null : animation.LeftIKTargetBoneName),
				RightTarget = (string.IsNullOrWhiteSpace(animation.RightIKTargetBoneName) ? null : animation.RightIKTargetBoneName),
				LeftEnabled = animation.HandChoiceOverrides!.Value.HasFlag(HandChoiceFields.LeftEnabled) ? animation.EnableLeftHandIK : null,
				RightEnabled = animation.HandChoiceOverrides!.Value.HasFlag(HandChoiceFields.RightEnabled) ? animation.EnableRightHandIK : null
			};
		}
	}

	private void InitializeProjectHandChoices()
	{
		foreach (WorkspaceAnimation animation in Animations)
		{
			InitializeHandOverrides(animation);
		}
		if (Workspace.HandChoices == null)
		{
			WorkspaceAnimation? workspaceAnimation = Animations.FirstOrDefault(HasHandChoices);
			if (workspaceAnimation != null)
			{
				SeedHandChoices(workspaceAnimation);
			}
		}
		foreach (WorkspaceAnimation animation2 in Animations)
		{
			ApplyHandChoices(animation2);
		}
	}

	private void PrepareAnimationHandChoices(WorkspaceAnimation? animation)
	{
		if (animation != null)
		{
			InitializeHandOverrides(animation);
			SeedHandChoices(animation);
			ApplyHandChoices(animation);
		}
	}

	private void ApplyHandChoices(WorkspaceAnimation animation)
	{
		InitializeHandOverrides(animation);
		WorkspaceHandChoices? handChoices = Workspace.HandChoices;
		if (handChoices == null)
		{
			return;
		}
		HandChoiceFields value = animation.HandChoiceOverrides!.Value;
		bool flag = applyingHandChoices;
		applyingHandChoices = true;
		try
		{
			if (!value.HasFlag(HandChoiceFields.LeftPose))
			{
				string? leftPose = handChoices.LeftPose;
				if (leftPose != null)
				{
					animation.LeftHandPoseFile = leftPose;
				}
			}
			if (!value.HasFlag(HandChoiceFields.RightPose))
			{
				string? rightPose = handChoices.RightPose;
				if (rightPose != null)
				{
					animation.RightHandPoseFile = rightPose;
				}
			}
			if (!value.HasFlag(HandChoiceFields.LeftTarget))
			{
				string? leftTarget = handChoices.LeftTarget;
				if (leftTarget != null)
				{
					animation.LeftIKTargetBoneName = leftTarget;
				}
			}
			if (!value.HasFlag(HandChoiceFields.RightTarget))
			{
				string? rightTarget = handChoices.RightTarget;
				if (rightTarget != null)
				{
					animation.RightIKTargetBoneName = rightTarget;
				}
			}
			if (!value.HasFlag(HandChoiceFields.LeftEnabled))
			{
				bool? leftEnabled = handChoices.LeftEnabled;
				if (leftEnabled.HasValue)
				{
					bool valueOrDefault = leftEnabled == true;
					animation.EnableLeftHandIK = valueOrDefault;
				}
			}
			if (!value.HasFlag(HandChoiceFields.RightEnabled))
			{
				bool? leftEnabled = handChoices.RightEnabled;
				if (leftEnabled.HasValue)
				{
					bool valueOrDefault2 = leftEnabled == true;
					animation.EnableRightHandIK = valueOrDefault2;
				}
			}
		}
		finally
		{
			applyingHandChoices = flag;
		}
	}

	private void RememberHandChoice(WorkspaceAnimation animation, string? property)
	{
		if (applyingHandChoices || !Animations.Contains(animation))
		{
			return;
		}
		HandChoiceFields handChoiceFields = property switch
		{
			"LeftHandPoseFile" => HandChoiceFields.LeftPose,
			"RightHandPoseFile" => HandChoiceFields.RightPose,
			"LeftIKTargetBoneName" => HandChoiceFields.LeftTarget,
			"RightIKTargetBoneName" => HandChoiceFields.RightTarget,
			"EnableLeftHandIK" => HandChoiceFields.LeftEnabled,
			"EnableRightHandIK" => HandChoiceFields.RightEnabled,
			_ => HandChoiceFields.None,
		};
		if (handChoiceFields == HandChoiceFields.None)
		{
			return;
		}
		InitializeHandOverrides(animation);
		animation.HandChoiceOverrides |= handChoiceFields;
		WorkspaceDocument workspaceDocument = Workspace;
		WorkspaceHandChoices workspaceHandChoices = workspaceDocument.HandChoices ?? (workspaceDocument.HandChoices = new WorkspaceHandChoices());
		switch (handChoiceFields)
		{
		case HandChoiceFields.LeftPose:
			workspaceHandChoices.LeftPose = animation.LeftHandPoseFile;
			break;
		case HandChoiceFields.RightPose:
			workspaceHandChoices.RightPose = animation.RightHandPoseFile;
			break;
		case HandChoiceFields.LeftTarget:
			workspaceHandChoices.LeftTarget = animation.LeftIKTargetBoneName;
			break;
		case HandChoiceFields.RightTarget:
			workspaceHandChoices.RightTarget = animation.RightIKTargetBoneName;
			break;
		case HandChoiceFields.LeftEnabled:
			workspaceHandChoices.LeftEnabled = animation.EnableLeftHandIK;
			break;
		case HandChoiceFields.RightEnabled:
			workspaceHandChoices.RightEnabled = animation.EnableRightHandIK;
			break;
		}
		foreach (WorkspaceAnimation animation2 in Animations)
		{
			ApplyHandChoices(animation2);
		}
	}

}
