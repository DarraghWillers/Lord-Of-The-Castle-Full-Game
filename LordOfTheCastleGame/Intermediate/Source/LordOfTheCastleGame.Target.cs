using UnrealBuildTool;

public class LordOfTheCastleGameTarget : TargetRules
{
	public LordOfTheCastleGameTarget(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		Type = TargetType.Game;
		ExtraModuleNames.Add("LordOfTheCastleGame");
	}
}
