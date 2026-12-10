using UnrealBuildTool;

public class WorldAdventureTarget : TargetRules
{
	public WorldAdventureTarget(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		Type = TargetType.Game;
		ExtraModuleNames.Add("WorldAdventure");
	}
}
