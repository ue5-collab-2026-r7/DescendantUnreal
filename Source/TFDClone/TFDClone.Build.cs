// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class TFDClone : ModuleRules
{
	public TFDClone(ReadOnlyTargetRules Target) : base(Target)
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
			"Slate",
			// GAS
			"GameplayAbilities",
			"GameplayTags",
			"GameplayTasks"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"TFDClone",
			"TFDClone/Variant_Platforming",
			"TFDClone/Variant_Platforming/Animation",
			"TFDClone/Variant_Combat",
			"TFDClone/Variant_Combat/AI",
			"TFDClone/Variant_Combat/Animation",
			"TFDClone/Variant_Combat/Gameplay",
			"TFDClone/Variant_Combat/Interfaces",
			"TFDClone/Variant_Combat/UI",
			"TFDClone/Variant_SideScrolling",
			"TFDClone/Variant_SideScrolling/AI",
			"TFDClone/Variant_SideScrolling/Gameplay",
			"TFDClone/Variant_SideScrolling/Interfaces",
			"TFDClone/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
