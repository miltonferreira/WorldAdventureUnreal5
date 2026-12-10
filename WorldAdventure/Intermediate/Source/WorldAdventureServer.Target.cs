using UnrealBuildTool;

public class WorldAdventureServerTarget : TargetRules
{
	public WorldAdventureServerTarget(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		Type = TargetType.Server;
		ExtraModuleNames.Add("WorldAdventure");
	}
}
