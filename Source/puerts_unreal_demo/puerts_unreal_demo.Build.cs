// Copyright 1998-2019 Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class puerts_unreal_demo : ModuleRules
{
	public puerts_unreal_demo(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] { "Core", "CoreUObject", "Engine", "InputCore", "ScriptEnv" , "UMG" });

		PrivateDependencyModuleNames.AddRange(new string[] {  });

        bool bIsWasm = Target.Platform.ToString() == "Wasm";
        if (bIsWasm)
        {
            PublicDependencyModuleNames.Add("PapiWasm");
        }
        else
        {
            PublicDependencyModuleNames.Add("PapiV8");
        }

        // Uncomment if you are using Slate UI
        // PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

        // Uncomment if you are using online features
        // PrivateDependencyModuleNames.Add("OnlineSubsystem");

        // To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
    }
}
