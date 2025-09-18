# Storage

**SimpleAttributes** provides a structure meant to be used in conjunction with Unreal's `USaveGame` class, as well as a simple API to save and load attribute data in the subsystem. This allows you to save attribute data however you like.

*All functionality is supported by both Blueprints and C++.*

## FSimpleAttributesSubsystemStorage

The `FSimpleAttributesSubsystemStorage` struct stores the list of registered attributes with their values.

To use this in your project, simply add this to your `USaveGame` subclass:

```c++
UPROPERTY(/* Property Config */)
FSimpleAttributesSubsystemStorage Attributes;
```

### Saving Subsystem Data

The `USimpleAttributesSubystem` provide two APIs for storage. The first is to retrieve the current state as storage:

**C++**

```c++
FSimpleAttributesSubsystemStorage GetStorage()
```

**Blueprints**

![SimpleAttributesSubsystem Get Storage Blueprint Function](./Images/Subsystem_GetStorageBlueprint.png)

This function collects all registered attributes, converts them to storage, and returns the result.

The second API is used to restore attribute data to the subsystem.

**C++**

```c++
void InflateFromStorage(FSimpleAttributesSubsystemStorage Storage)
```

**Blueprints**

![SimpleAttributes Inflate From Storage Blueprint Function](./Images/Subsystem_InflateFromStorageBlueprint.png)

You can pass the same data structure back to the `InflateFromStorage` function to restore all previously saved attributes.

### Saving Component Data

The `USimpleAttributeComponent` provides two APIs, similar to the subsystem, for storage. The first API retrives the current component state as storage:

**C++**

```c++
FSimpleAttributeStorage GetStorage()
```

**Blueprints**

![SimpleAttributeComponent Get Storage Blueprint Function](./Images/Component_GetStorageBlueprint.png)

Since the `USimpleAttributeComponent` is only responsible for a single attribute, the storage data is for a single attribute. Depending on your game's needs, you can create your own data structure to store these single attribute data structures.

The second API is to restore the attribute data to the component.

**C++**

```c++
void InflateFromStorage(FSimpleAttributeStorage Storage)
```

**Blueprints**

![SimpleAttributeComponent Inflate From Storage Blueprint Function](./Images/Component_InflateFromStorageBlueprint.png)

**Please note:**, the `InflateFromStorage` functions overwrite any existing data. If you already have attributes registered, they will be removed.