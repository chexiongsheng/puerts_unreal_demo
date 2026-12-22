// Fill out your copyright notice in the Description page of Project Settings.


#include "TsGameInstance.h"
#if PLATFORM_WASM
#include "PapiBackendWasm.h"
#else
#include "PapiBackendV8.h"
#endif

void UTsGameInstance::Init()
{
    Super::Init();
}

void UTsGameInstance::OnStart()
{
    Super::OnStart();
    //GameScript = MakeShared<puerts::FJsEnv>();
    GameScript = MakeShared<puerts::FScriptEnv>(
#if PLATFORM_WASM
        &puerts::FPapiBackendWasm::Create,
#else
        &puerts::FPapiBackendV8::Create,
#endif
        std::make_shared<puerts::FDefaultScriptFileLoader>(TEXT("JavaScript")), std::make_shared<puerts::FDefaultLogger>(), 8080);
    //GameScript->WaitDebugger();
    TArray<TPair<FString, UObject*>> Arguments;
    Arguments.Add(TPair<FString, UObject*>(TEXT("GameInstance"), this));
    GameScript->Start("QuickStart", Arguments);
}

void UTsGameInstance::Shutdown()
{
    Super::Shutdown();
    GameScript.Reset();
}