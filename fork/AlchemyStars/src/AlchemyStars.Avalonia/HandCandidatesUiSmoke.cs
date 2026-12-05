using Avalonia.Controls;
using Avalonia.VisualTree;

namespace AlchemyStars.Avalonia;

internal static class HandCandidatesUiSmoke
{
    internal static async Task RunAsync(MainWindow window, MainWindowViewModel vm, string directory)
    {
        directory = Path.GetFullPath(directory);
        SelfTest.RunAutomaticHandsTests(directory, null);
        vm.LoadProject(Path.Combine(directory, "hand-candidates.aprj"));
        Require(!vm.IsDialogOpen, "Fixture project failed to load.");
        await Task.Delay(150);
        foreach (var section in window.GetVisualDescendants().OfType<Expander>())
            section.IsExpanded = section.Classes.Contains("accessible-HandPoses") || section.Classes.Contains("accessible-IkControls");
        await Task.Delay(150);
        var controls = window.GetVisualDescendants().OfType<ComboBox>().ToArray();
        var left = controls.Single(c => ReferenceEquals(c.ItemsSource, vm.LeftPoseCandidates));
        var right = controls.Single(c => ReferenceEquals(c.ItemsSource, vm.RightPoseCandidates));
        var leftIk = controls.Single(c => ReferenceEquals(c.ItemsSource, vm.LeftIkCandidates));
        var rightIk = controls.Single(c => ReferenceEquals(c.ItemsSource, vm.RightIkCandidates));
        await Task.Delay(100);
        Require(left.SelectedItem is HandFileCandidate && right.SelectedItem is HandFileCandidate,
            "Restored pose choices were not shown in the UI.");
        var selected = vm.SelectedAnimation!;
        left.SelectedItem = vm.LeftPoseCandidates.Single(c => c.Label.EndsWith("pose_gripang"));
        right.SelectedItem = vm.RightPoseCandidates.Single(c => c.Label.EndsWith("pose_r"));
        leftIk.SelectedItem = vm.LeftIkCandidates.Single(c => c == "tag_ik_loc_le");
        rightIk.SelectedItem = vm.RightIkCandidates.Single(c => c == "tag_ik_loc_ri");
        await Task.Delay(100);
        Require(selected.LeftHandPoseFile == ((HandFileCandidate)left.SelectedItem!).Path
            && selected.RightHandPoseFile == ((HandFileCandidate)right.SelectedItem!).Path
            && selected.LeftIKTargetBoneName == "tag_ik_loc_le" && selected.RightIKTargetBoneName == "tag_ik_loc_ri",
            "Candidate controls failed to update the selected animation.");
        var chosenPose = selected.LeftHandPoseFile;
        selected.EnableLeftHandIK = true;
        vm.RefreshHandCandidates();
        await Task.Delay(100);
        Require(selected.LeftHandPoseFile == chosenPose && selected.EnableLeftHandIK
            && vm.SelectedLeftPoseCandidate?.Path == chosenPose, "Refreshing controls changed explicit choices.");
        var source = selected.Name;
        vm.AddAnimationPaths([source]);
        await Task.Delay(100);
        Require(vm.SelectedAnimation!.LeftHandPoseFile == chosenPose && vm.SelectedAnimation.EnableLeftHandIK,
            "UI selection did not become a default for the next animation.");
        Console.WriteLine("Hand candidate UI: four selectors, two-way binding, restored selections, refresh and new-task inheritance PASS");
    }

    private static void Require(bool condition, string message)
    { if (!condition) throw new InvalidOperationException(message); }
}
