using System;

namespace AlchemyStars.Engine;

[Flags]
public enum HandChoiceFields
{
	None = 0,
	LeftPose = 1,
	RightPose = 2,
	LeftTarget = 4,
	RightTarget = 8,
	LeftEnabled = 0x10,
	RightEnabled = 0x20,
	All = 0x3F
}
