using System.IO;

namespace AlchemyStars.Avalonia;

public sealed record HandFileCandidate(string Path)
{
	public string Label => System.IO.Path.GetFileNameWithoutExtension(Path);
}
