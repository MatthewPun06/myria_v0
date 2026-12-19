// Copyright Epic Games, Inc. All Rights Reserved.
// Use of this file is governed by the Unreal Engine End User License Agreement in LICENSE.txt (https://www.unrealengine.com/eula), unless a custom license from Epic governs your use.

using UnrealBuildTool;

public class myria_v0 : ModuleRules
{
	public myria_v0(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"myria_v0",
			"myria_v0/Variant_Platforming",
			"myria_v0/Variant_Platforming/Animation",
			"myria_v0/Variant_Combat",
			"myria_v0/Variant_Combat/AI",
			"myria_v0/Variant_Combat/Animation",
			"myria_v0/Variant_Combat/Gameplay",
			"myria_v0/Variant_Combat/Interfaces",
			"myria_v0/Variant_Combat/UI",
			"myria_v0/Variant_SideScrolling",
			"myria_v0/Variant_SideScrolling/AI",
			"myria_v0/Variant_SideScrolling/Gameplay",
			"myria_v0/Variant_SideScrolling/Interfaces",
			"myria_v0/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
