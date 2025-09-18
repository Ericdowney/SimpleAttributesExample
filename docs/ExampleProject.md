# Example Project

The provided example project is the Unreal Engine 5.6 Third Person template provided by Epic Games. I've added `SimpleAttributes` to the Combat template, without removing any existing functionality.

In the example project, I've registered three global attributes:

* `Player.Health`
* `Player.Agility`
* `Player.MeleeDamage`

In addition, I've added a Blueprint Compatible C++ Constants file. This avoids using "magic strings" throughout the project. Please create an equivalent in your project to avoid problems when renaming or removing attributes.

**Note:** The provided example project and below examples use C++. The plugin fully supports both Blueprints and C++. The example is implemented with a mix of both.

## UCombatAttributeConstants

```c++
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
```

## BP_CombatGameMode

On the `BeginPlay` event in `BP_CombatGameMode`, I register the attribute definitions asset with the `SimpleAttributesSubsystem`:

![Register Attributes Definition](./Images/RegisterAttributesDefinitionAsset.png)

## ACombatCharacter

I updated various points in the `ACombatCharacter` class to integrate with **SimpleAttributes**.

### `BeginPlay`

On `BeginPlay`, I add a delegate to receive events for every attribute change.

```c++
void ACombatCharacter::BeginPlay()
{
	Super::BeginPlay();

    // ...
    
    // Bind to Attribute Events
    auto AttributesSubsystem = GetGameInstance()->GetSubsystem<USimpleAttributesSubsystem>();
    if (IsValid(AttributesSubsystem)) {
        AttributesSubsystem->OnChangeEvent.AddDynamic(this, &ACombatCharacter::OnAttributeChanged);
    }
}
```

### `OnAttributeChanged`

The `OnAttributeChanged` function handles two scenarios, the player's health changing and the player's agility changing.

```c++
void ACombatCharacter::OnAttributeChanged(USimpleAttribute* Attribute, ESimpleAttributeChangeType ChangeType) {
    if (Attribute->AttributeName == UCombatAttributeConstants::GetAttributeName_PlayerHealth()) {
        // have we run out of HP?
        if (Attribute->GetFloatValue() <= 0.0f) {
            // die
            HandleDeath();
        }
        else {
            // update the life bar
            float HealthPercentage = Attribute->GetPercentage();
            LifeBarWidget->SetLifePercentage(HealthPercentage);

            if (ChangeType == ESimpleAttributeChangeType::Decrease) {
                // enable partial ragdoll physics, but keep the pelvis vertical
                GetMesh()->SetPhysicsBlendWeight(0.5f);
                GetMesh()->SetBodySimulatePhysics(PelvisBoneName, false);
            }
        }
    }
    else if (Attribute->AttributeName == UCombatAttributeConstants::GetAttributeName_PlayerAgility()) {
        GetCharacterMovement()->MaxWalkSpeed = 400.0f * Attribute->GetFloatValue();
    }
}
```

This function will "kill" the player if the health attribute has reached zero. Otherwise, it updates the `LifeBarWidget`, which is displayed at all times on the character while playing. If the player is hurt, `ESimpleAttributeChangeType::Decrease`, then the combat character will be set to ragdoll temporarily.

Second, when the player's agility changes, it updates the `CharacterMovementComponent`'s `MaxWalkSpeed`. `400.0f` is the base walk speed.

### ResetHP

The `ResetHP` function resets the player's health attribute to its configured MaxValue.

```c++
void ACombatCharacter::ResetHP()
{
	// reset the current HP total
    auto AttributesSubsystem = GetGameInstance()->GetSubsystem<USimpleAttributesSubsystem>();
    if (IsValid(AttributesSubsystem)) {
        AttributesSubsystem->SetToMax(UCombatAttributeConstants::GetAttributeName_PlayerHealth());
    }

	// update the life bar
	LifeBarWidget->SetLifePercentage(1.0f);
}
```

### `DoAttackTrace`

The `DoAttackTrace` function uses the `Player.MeleeDamage` attribute to apply damage to the targeted actor.

```c++
void ACombatCharacter::DoAttackTrace(FName DamageSourceBone)
{
	// ....

	if (GetWorld()->SweepMultiByObjectType(OutHits, TraceStart, TraceEnd, FQuat::Identity, ObjectParams, CollisionShape, QueryParams))
	{
        auto AttributesSubsystem = GetGameInstance()->GetSubsystem<USimpleAttributesSubsystem>();
        if (!IsValid(AttributesSubsystem)) return;
        
		// iterate over each object hit
		for (const FHitResult& CurrentHit : OutHits)
		{
			// check if we've hit a damageable actor
			ICombatDamageable* Damageable = Cast<ICombatDamageable>(CurrentHit.GetActor());

			if (Damageable)
			{
				// knock upwards and away from the impact normal
				const FVector Impulse = (CurrentHit.ImpactNormal * -MeleeKnockbackImpulse) + (FVector::UpVector * MeleeLaunchImpulse);
                const auto MeleeDamage = AttributesSubsystem->GetFloatValue(UCombatAttributeConstants::GetAttributeName_PlayerMeleeDamage());
                
				// pass the damage event to the actor
				Damageable->ApplyDamage(MeleeDamage, this, CurrentHit.ImpactPoint, Impulse);

				// call the BP handler to play effects, etc.
				DealtDamage(MeleeDamage, CurrentHit.ImpactPoint);
			}
		}
	}
}
```

### `TakeDamage`

The `TakeDamage` function decreases the health attribute. The check for whether the player is dead and updating the `LifeBarWidget` was originally declared here. However, using the `OnChangeEvent` provided by the `SimpleAttributesSubsystem` allows this to be more centralized while remaining event driven.

```c++
float ACombatCharacter::TakeDamage(float Damage, struct FDamageEvent const& DamageEvent, AController* EventInstigator, AActor* DamageCauser)
{
	// only process damage if the character is still alive
    auto AttributesSubsystem = GetGameInstance()->GetSubsystem<USimpleAttributesSubsystem>();
    if (!IsValid(AttributesSubsystem)) return 0.0f;
    
    const auto HealthAttribute = AttributesSubsystem->GetAttribute(UCombatAttributeConstants::GetAttributeName_PlayerHealth());
    
	if (HealthAttribute->GetFloatValue() <= 0.0f)
	{
		return 0.0f;
	}
    
	// reduce the current HP
    HealthAttribute->DecreaseValue(Damage);

	// return the received damage amount
	return Damage;
}
```

### `Landed`

As seen in the `OnAttributeChanged` function, the player is set to ragdoll when damaged. The `Landed` function is setup to stop the ragdoll effect when the player touches the ground, if the player is still alive.

```c++
void ACombatCharacter::Landed(const FHitResult& Hit)
{
	Super::Landed(Hit);
    
    auto AttributesSubsystem = GetGameInstance()->GetSubsystem<USimpleAttributesSubsystem>();
    if (!IsValid(AttributesSubsystem)) return;

	// is the character still alive?
	if (AttributesSubsystem->GetFloatValue(UCombatAttributeConstants::GetAttributeName_PlayerHealth()) >= 0.0f)
	{
		// disable ragdoll physics
		GetMesh()->SetPhysicsBlendWeight(0.0f);
	}
}
```

## ACombatEnemy

The setup for the `ACombatEnemy` is mostly identical to the player, however the attributes are tracked using multiple `SimpleAttributeComponent`s. This component allows for the decentralized management of a single attribute while still providing the same API as the Subsystem. This is useful for dynamic attributes like when dealing with enemies. 

First, in the header, the two `SimpleAttributeComponent`s are declared.

### Header

```c++
/** Health Attribute Component  */
UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Components", meta = (AllowPrivateAccess = "true"))
USimpleAttributeComponent* Health;

/** MeleeDamage Attribute Component  */
UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category="Components", meta = (AllowPrivateAccess = "true"))
USimpleAttributeComponent* MeleeDamageAttr;
```

These will be visible in the Blueprint, just like a `CharacterMovementComponent`.

### Implementation

#### Constructor

In the class' constructor, I create the two `SimpleAttributeComponent`s.

```c++
ACombatEnemy::ACombatEnemy()
{
	// ...

    Health = CreateDefaultSubobject<USimpleAttributeComponent>(TEXT("Health"));
    MeleeDamageAttr = CreateDefaultSubobject<USimpleAttributeComponent>(TEXT("MeleeDamage"));
}
```

#### `BeginPlay`

The `BeginPlay` function binds to the `Health` component's `OnChangeEvent`.

```c++
void ACombatEnemy::BeginPlay()
{
	Super::BeginPlay();
    
    // ...
    
    if (Health->OnChangeEvent.IsAlreadyBound(this, &ACombatEnemy::OnHealthChanged)) {
        Health->OnChangeEvent.RemoveDynamic(this, &ACombatEnemy::OnHealthChanged);
    }
    Health->OnChangeEvent.AddDynamic(this, &ACombatEnemy::OnHealthChanged);
    Health->ResetToMax();
}
```

#### `EndPlay`

The `EndPlay` function removes the `Health` component's binding.

```c++
void ACombatEnemy::EndPlay(EEndPlayReason::Type EndPlayReason)
{
	Super::EndPlay(EndPlayReason);
    
    Health->OnChangeEvent.RemoveDynamic(this, &ACombatEnemy::OnHealthChanged);

	// ...
}
```

#### `OnHealthChanged`

`OnHealthChanged` is only invoked when the `Health` component is changed and is not tied to the melee damaage attribute. Just like with the player character, this will "kill" the enemy when the health reaches zero and sets the temporary ragdoll physics.

```c++
void ACombatEnemy::OnHealthChanged(USimpleAttribute* Attribute, ESimpleAttributeChangeType ChangeType) {
    if (Health->GetFloatValue() <= 0.0f) {
        HandleDeath();
    }
    else {
        LifeBarWidget->SetLifePercentage(Health->GetPercentage());
        
        if (ChangeType == ESimpleAttributeChangeType::Decrease) {
            // enable partial ragdoll physics, but keep the pelvis vertical
            GetMesh()->SetPhysicsBlendWeight(0.5f);
            GetMesh()->SetBodySimulatePhysics(PelvisBoneName, false);
        }
    }
}
```

#### `TakeDamage`

Decreases the `Health` attribute when damage is received.

```c++
float ACombatEnemy::TakeDamage(float Damage, struct FDamageEvent const& DamageEvent, AController* EventInstigator, AActor* DamageCauser)
{
	// only process damage if the character is still alive
	if (Health->GetFloatValue() <= 0.0f) {
		return 0.0f;
	}

	// reduce the current HP
    Health->DecreaseValue(Damage);

	// return the received damage amount
	return Damage;
}
```

#### `Landed`

Resets the ragdoll physics if the enemy charater is still alive.

```c++
void ACombatEnemy::Landed(const FHitResult& Hit)
{
	Super::Landed(Hit);

	// is the character still alive?
	if (Health->GetFloatValue() >= 0.0f)
	{
		// disable ragdoll physics
		GetMesh()->SetPhysicsBlendWeight(0.0f);
	}

	// call the landed Delegate for StateTree
	OnEnemyLanded.ExecuteIfBound();
}
```

#### `DoAttackTrace`

Uses the `MeleeDamageAttr` to apply damage to the specified actor.

```c++
void ACombatEnemy::DoAttackTrace(FName DamageSourceBone)
{
	// ...

	if (GetWorld()->SweepMultiByObjectType(OutHits, TraceStart, TraceEnd, FQuat::Identity, ObjectParams, CollisionShape, QueryParams))
	{
		// iterate over each object hit
		for (const FHitResult& CurrentHit : OutHits)
		{
			/** does the actor have the player tag? */
			if (CurrentHit.GetActor()->ActorHasTag(FName("Player")))
			{
				// check if the actor is damageable
				ICombatDamageable* Damageable = Cast<ICombatDamageable>(CurrentHit.GetActor());

				if (Damageable)
				{
					// knock upwards and away from the impact normal
					const FVector Impulse = (CurrentHit.ImpactNormal * -MeleeKnockbackImpulse) + (FVector::UpVector * MeleeLaunchImpulse);

					// pass the damage event to the actor
					Damageable->ApplyDamage(MeleeDamageAttr->GetFloatValue(), this, CurrentHit.ImpactPoint, Impulse);
				}
			}
		}
	}
}
```

## Boosters

I created three booster actors for this project to demonstrate examples of how **SimpleAttributes** can be used to make common scenarios easy to build.

* Agility Booster - Upgrades the player's agility attribute.
* Damage Booster - Upgrades the player's damage attribute.
* Invincibility Booster - Locks the player's health attribute, making them invincible.