using UnrealBuildTool;

public class LordOfTheCastleGameClientTarget : TargetRules
{
	public LordOfTheCastleGameClientTarget(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		Type = TargetType.Client;
		ExtraModuleNames.Add("LordOfTheCastleGame");
	}
}
