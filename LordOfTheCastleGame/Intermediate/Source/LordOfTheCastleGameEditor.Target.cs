using UnrealBuildTool;

public class LordOfTheCastleGameEditorTarget : TargetRules
{
	public LordOfTheCastleGameEditorTarget(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		Type = TargetType.Editor;
		ExtraModuleNames.Add("LordOfTheCastleGame");
	}
}
