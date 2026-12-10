using UnrealBuildTool;

public class WorldAdventureEditorTarget : TargetRules
{
	public WorldAdventureEditorTarget(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		Type = TargetType.Editor;
		ExtraModuleNames.Add("WorldAdventure");
	}
}
