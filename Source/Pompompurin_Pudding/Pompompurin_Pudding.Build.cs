// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class Pompompurin_Pudding : ModuleRules
{
	public Pompompurin_Pudding(ReadOnlyTargetRules Target) : base(Target)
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
			"Pompompurin_Pudding",
			"Pompompurin_Pudding/Variant_Horror",
			"Pompompurin_Pudding/Variant_Horror/UI",
			"Pompompurin_Pudding/Variant_Shooter",
			"Pompompurin_Pudding/Variant_Shooter/AI",
			"Pompompurin_Pudding/Variant_Shooter/UI",
			"Pompompurin_Pudding/Variant_Shooter/Weapons"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
