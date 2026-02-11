# Setup

Once the plugin is installed and enabled in Unreal Engine, if you want to use the plugin with C++, you will need to add `SimpleAttributes` to your project file, `<YourGame>.uproject`, under `Modules -> AdditionalDepenedencies` and the `Plugins` array. Here's the example's project file for reference:

```
{
    "FileVersion": 3,
    "EngineAssociation": "5.6",
    "Category": "",
    "Description": "",
    "Modules": [
        {
            "Name": "AttributesPluginExample",
            "Type": "Runtime",
            "LoadingPhase": "Default",
            "AdditionalDependencies": [
                "Engine",
                "AIModule",
                "UMG",
                "CoreUObject",
                "SimpleAttributes"
            ]
        }
    ],
    "Plugins": [
        {
            "Name": "ModelingToolsEditorMode",
            "Enabled": true,
            "TargetAllowList": [
                "Editor"
            ]
        },
        {
            "Name": "StateTree",
            "Enabled": true
        },
        {
            "Name": "GameplayStateTree",
            "Enabled": true
        },
		{
			"Name": "SimpleAttributes",
			"Enabled": true
		}
    ]
}
```

## Create Data Asset

The plugin provides a `USimpleAttributesDefinition` class to create all of your attributes. In Unreal Engine, right click in the Content Browser and navigate to `Miscellaneous -> Data Asset`. Select `"Simple Attributes Definition"` in the dialog.

![Create Simple Attributes Definition Data Asset](./Images/AttributesDefinitionDataAssetDialog.png)

With the Data Asset created, open it, and define your game's global attributes. The following is an example of the `Player.Health` attribute used in the example project.

![Example of Attributes Definitions](./Images/AttributesDefinitionDataAsset.png)

In the above example, every attribute takes a few different data points. First is the unique `Attribute Name`. This field is required and must be unique. It is used to interact with attributes in the API.

The `Localized Attribute Name` and `Localized Attribute Description` are `FText` properties and can be used with Unreal's String Tables for localization. These properties are optional.

The `Value Container` property holds the configuration for the attribute data. There are three options, `Float`, `Int`, and `Bool`.

### Float Value Container

Uses the `float` primitive type internally.

* `Value` - Float value.
* `MinValue` - The minimum float value for the attribute.
* `MaxValue` - The maximum float value for the attribute.

### Int Value Container

Uses the `int32` primitive type internally.

* `Value` - Integer value.
* `MinValue` - The minimum integer value for the attribute.
* `MaxValue` - The maximum integer value for the attribute.

### Bool Value Container

Uses the `bool` primitive type internally.

* `Value` - Boolean value.

### String Value Container

Uses the `string` primitive type internally.

* `Value` - String value.

## Register Attribute Definitions

To register the Simple Attributes Definition asset, the `SimpleAttributesSubsystem` has the `RegisterAttributes(USimpleAttributesDefinition* Definitions)` function. You may use this in either C++ or Blueprints to register the data asset. Once registered, the corresponding attributes will be created & tracked within the subsystem.

**C++**

```c++
USimpleAttributesDefinition* Definitions = LoadObject<USimpleAttributesDefinition>(this, TEXT("/path/to/asset"));
USimpleAttributesSubsystem* AttributesSubsystem = GetGameInstance()->GetSubsystem<USimpleAttributesSubsystem>();
if (IsValid(AttributesSubsystem)) {
    AttributesSubsystem->RegisterAttributes(Definitions);
}
```

**Blueprint**

![Blueprint On Begin Play, Registers Attributes Definitions](./Images/RegisterAttributesDefinitionAsset.png)

Please note that all attributes are identified by name. Names must be unique. In the event you attempt to register an attribute with an existing name, the subsystem will ignore the new attribute.

In addition, you may register as many attribute definition assets as you like provided the `Attribute Name` properties are unique across all assets.

## Bind Events

There is a single event that is published by the `SimpleAttributesSubsystem`.

* `OnChangeEvent`

**Blueprint**

![Blueprint showing events published by SimpleAttributesSubsystem](./Images/BindSubsystemEvents.png)

**C++**

```c++
AttributesSubsystem->OnChangeEvent.AddDynamic(this, &ACombatGameMode::HandleAttributesChange);
```

The event, `OnChangeEvent`, is published when any registered attribute is modified. This can be used to update UI elements tied to attributes or inform different systems of the update.

### Attribute Change Type

An enum, `ESimpleAttributeChangeType`, is passed back on the `OnChangeEvent`. This value represents the type of change that occurred. Here is a list of all possible change types:

* `Added` - Broadcast when the attribute is registered with the subsystem.
* `Removed` - Broadcast when the attribute is removed from the subsystem.
* `Update` - Broadcast when the value changes.
* `Increase` - Broadcast when the value has been increased using the `IncreaseAttributeValue` function.
* `Decrease` - Broadcast when the value has been decreased using the `DecreaseAttributeValue` function.
* `ResetToMin` - Broadcast when the value has been set to the configured minimum value.
* `ResetToMax` - Broadcast when the value has been set to the configured maximum value.
* `NewMinValue` - Broadcast when the minimum value is modified.
* `NewMaxValue` - Broadcast when the maximum value is modified.
* `Locked` - Broadcast when the attribute has been locked and the value can no longer change.
* `Unlocked` - Broadcast when the attribute has been unlocked and the value can be modified.
