using Cast.NET;
using Cast.NET.Nodes;

namespace AlchemyStars.Engine;

/// <summary>Separate a previously assembled hands + weapon CAST in memory, retaining its original bind space.</summary>
internal static class MountedWeaponSplitter
{
    internal static (byte[] Hands, byte[] Weapon) Split(string path, string mountName)
    {
        var bytes = File.ReadAllBytes(path);
        byte[] Partition(bool weapon)
        {
            using var input = new MemoryStream(bytes, false);
            var cast = CastReader.Load(input);
            var models = cast.RootNodes.SelectMany(CombinedWeaponSplitter.Walk).OfType<ModelNode>().ToArray();
            if (models.Length != 1 || models[0].Skeleton is not { } skeleton)
                throw new InvalidDataException("单文件双持需要已装配的手臂和武器骨架 / Expected one assembled rig.");
            var model = models[0];
            var bones = skeleton.Bones;
            var mount = Array.FindIndex(bones, b => b.Name.Equals(mountName, StringComparison.OrdinalIgnoreCase));
            var roots = Enumerable.Range(0, bones.Length).Where(i => bones[i].ParentIndex == mount).ToArray();
            if (mount < 0 || roots.Length != 1)
                throw new InvalidDataException($"单文件模型需在 {mountName} 下有一个武器根骨 / Expected a single weapon branch under {mountName}.");
            if (skeleton.Children.Any(c => c is not BoneNode) || model.Children.Any(c => c.Identifier == CastNodeIdentifier.BlendShape))
                throw new InvalidDataException("带约束或形态键的合体模型请使用独立手臂和武器输入 / Use separate parts for a rig with constraints or blend shapes.");
            bool IsWeapon(int bone)
            {
                for (var depth = 0; bone >= 0; depth++)
                {
                    if (bone >= bones.Length || depth >= bones.Length) throw new InvalidDataException("Invalid CAST bone hierarchy.");
                    if (bone == roots[0]) return true;
                    bone = bones[bone].ParentIndex;
                }
                return false;
            }
            var next = 0;
            var map = Enumerable.Range(0, bones.Length).Select(i => IsWeapon(i) == weapon ? next++ : -1).ToArray();
            foreach (var mesh in model.Meshes.ToArray())
            {
                var indices = CombinedWeaponSplitter.Integers(mesh.VertexWeightBoneBuffer);
                var weights = mesh.VertexWeightValueBuffer?.Values;
                if (weights == null || weights.Count != indices.Length || weights.Any(v => !float.IsFinite(v) || v < 0))
                    throw new InvalidDataException("Invalid CAST mesh weights.");
                bool kept = false, removed = false;
                for (var i = 0; i < indices.Length; i++)
                {
                    if (weights[i] == 0) { indices[i] = 0; continue; }
                    if ((uint)indices[i] >= map.Length) throw new InvalidDataException("Invalid CAST mesh bone index.");
                    indices[i] = map[indices[i]];
                    if (indices[i] >= 0) kept = true; else removed = true;
                }
                if (kept && removed) throw new InvalidDataException("手臂和武器共用同一蒙皮网格，请先拆分网格 / Separate meshes weighted to both branches.");
                if (!kept) { mesh.Parent = null; continue; }
                mesh.Properties["wb"] = new CastArrayProperty<uint>(indices.Select(i => (uint)i));
            }
            if (weapon && !model.Meshes.Any()) throw new InvalidDataException("武器分支没有蒙皮网格 / Weapon branch has no meshes.");
            for (var i = 0; i < bones.Length; i++)
            {
                if (map[i] < 0) { bones[i].Parent = null; continue; }
                int parent = bones[i].ParentIndex;
                bones[i].AddValue("p", parent < 0 || map[parent] < 0 ? uint.MaxValue : (uint)map[parent]);
            }
            using var output = new MemoryStream();
            CastWriter.Save(output, cast);
            return output.ToArray();
        }
        return (Partition(false), Partition(true));
    }
}
