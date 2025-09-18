// Fill out your copyright notice in the Description page of Project Settings.

#pragma once

#include "CoreMinimal.h"
#include "UObject/NoExportTypes.h"
#include "CombatAttributeConstants.generated.h"

UCLASS(BlueprintType)
class ATTRIBUTESEXAMPLE_API UCombatAttributeConstants : public UObject
{
	GENERATED_BODY()
	
public:
    UFUNCTION(BlueprintPure, Category="Combat Attribute Constants", meta=(ReturnDisplayName="Result"))
    static FName GetAttributeName_PlayerHealth() { return FName("Player.Health"); }
    
    UFUNCTION(BlueprintPure, Category="Combat Attribute Constants", meta=(ReturnDisplayName="Result"))
    static FName GetAttributeName_PlayerAgility() { return FName("Player.Agility"); }
    
    UFUNCTION(BlueprintPure, Category="Combat Attribute Constants", meta=(ReturnDisplayName="Result"))
    static FName GetAttributeName_PlayerMeleeDamage() { return FName("Player.MeleeDamage"); }
};
