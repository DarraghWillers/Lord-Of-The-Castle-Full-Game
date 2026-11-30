using UnrealBuildTool;

public class LordOfTheCastleGameServerTarget : TargetRules
{
	public LordOfTheCastleGameServerTarget(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		Type = TargetType.Server;
		ExtraModuleNames.Add("LordOfTheCastleGame");
	}
}
