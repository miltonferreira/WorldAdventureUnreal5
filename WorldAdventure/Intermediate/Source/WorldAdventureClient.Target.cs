using UnrealBuildTool;

public class WorldAdventureClientTarget : TargetRules
{
	public WorldAdventureClientTarget(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		Type = TargetType.Client;
		ExtraModuleNames.Add("WorldAdventure");
	}
}
