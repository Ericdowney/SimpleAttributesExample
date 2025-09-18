// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class AttributesExample : ModuleRules
{
	public AttributesExample(ReadOnlyTargetRules Target) : base(Target)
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
			"AttributesExample",
			"AttributesExample/Variant_Platforming",
			"AttributesExample/Variant_Platforming/Animation",
			"AttributesExample/Variant_Combat",
			"AttributesExample/Variant_Combat/AI",
			"AttributesExample/Variant_Combat/Animation",
			"AttributesExample/Variant_Combat/Gameplay",
			"AttributesExample/Variant_Combat/Interfaces",
			"AttributesExample/Variant_Combat/UI",
			"AttributesExample/Variant_SideScrolling",
			"AttributesExample/Variant_SideScrolling/AI",
			"AttributesExample/Variant_SideScrolling/Gameplay",
			"AttributesExample/Variant_SideScrolling/Interfaces",
			"AttributesExample/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
