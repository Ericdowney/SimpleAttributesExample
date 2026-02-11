# API Reference

This document provides a reference for all public classes, structs, properties, functions, and events exposed by the **SimpleAttributes** plugin.

## **Modules**

- **SimpleAttributes**: Runtime module containing core attribute logic.
- **SimpleAttributesEditor**: Editor module providing UI for debugging attributes.
- **SimpleAttributesTests**: Editor test module with automated unit tests.

## **Classes**

### **USimpleAttribute**

Represents an individual attribute.

#### Events

* `FOnAttributeChangeDelegate OnChangeEvent` – Broadcast when the attribute changes.

#### Properties

* `FName AttributeName`: Unique name identifying the attribute.
* `FText LocalizedAttributeName`: Localized attribute name
* `FText LocalizedAttributeDescription`: Localized attribute description
* `ESimpleAttributeType AttributeType`: The enum type for the attributes's value.
* `USimpleAttributeValueContainer* ValueContainer`: The object holding the attributes's value and depending on its type, the min & max values.

#### Public Functions

* `FSimpleAttributeStorage GetStorage()`
* `float GetFloatValue() const`
* `int32 GetIntValue() const`
* `bool GetBoolValue() const`
* `FString GetStringValue() const`
* `float GetPercentage() const`
* `float GetMaxValue() const`
* `void IncreaseValue(float Amount, bool bBroadcastEvent = true)`
* `void DecreaseValue(float Amount, bool bBroadcastEvent = true)`
* `void SetFloatValue(float NewValue, bool bBroadcastEvent = true)`
* `void SetIntValue(int32 NewValue, bool bBroadcastEvent = true)`
* `void SetBoolValue(bool NewValue, bool bBroadcastEvent = true)`
* `void SetStringValue(const FString NewValue, const bool bBroadcastEvent = true)`
* `void ToggleValue(bool bBroadcastEvent = true)`
* `void SetMinValue(float NewMinValue, bool bResetValue, bool bBroadcastEvent = true)`
* `void SetMaxValue(float NewMaxValue, bool bResetValue = true, bool bBroadcastEvent = true)`
* `void ResetToMin(bool bBroadcastEvent = true)`
* `void ResetToMax(bool bBroadcastEvent = true)`
* `void InflateFromStorage(FSimpleAttributeStorage Storage)`
* `void InflateFromDefinition(FSimpleAttributeDefinition Definition)`
* `bool IsLocked()`
* `void Lock(bool bBroadcastEvent = true)`
* `void Unlock(bool bBroadcastEvent = true)`

### **USimpleAttributeComponent**

An `ActorComponent` wrapper for managing a single attribute.

#### Events

* `FOnAttributeChangeDelegate OnChangeEvent`

#### Properties

* `FSimpleAttributeDefinition AttributeDefinition`

#### Public Functions

* `FSimpleAttributeStorage GetStorage()`
* `float GetFloatValue() const`
* `int32 GetIntValue() const`
* `bool GetBoolValue() const`
* `float GetPercentage() const`
* `void IncreaseValue(float Amount, bool bBroadcastEvent = true)`
* `void DecreaseValue(float Amount, bool bBroadcastEvent = true)`
* `void SetFloatValue(float NewValue, bool bBroadcastEvent = true)`
* `void SetIntValue(int32 NewValue, bool bBroadcastEvent = true)`
* `void SetBoolValue(bool NewValue, bool bBroadcastEvent = true)`
* `void ToggleValue(bool bBroadcastEvent = true)`
* `void SetMinValue(float NewMinValue, bool bResetValue = true, bool bBroadcastEvent = true)`
* `void SetMaxValue(float NewMaxValue, bool bResetValue = true, bool bBroadcastEvent = true)`
* `void ResetToMin(bool bBroadcastEvent = true)`
* `void ResetToMax(bool bBroadcastEvent = true)`
* `void InflateFromStorage(FSimpleAttributeStorage Storage)`
* `bool IsLocked()`
* `void Lock(bool bBroadcastEvent = true)`
* `void Unlock(bool bBroadcastEvent = true)`

### **USimpleAttributesSubsystem**

Global subsystem for managing multiple attributes.

#### Events

* `FOnAttributeChangeDelegate OnChangeEvent`

#### Properties

* `TMap<FName, USimpleAttribute*> Attributes`

#### Public Functions

* `FSimpleAttributesSubsystemStorage GetStorage()`
* `TArray<USimpleAttribute*> GetAllAttributes() const`
* `USimpleAttribute* GetAttribute(FName AttributeName) const`
* `float GetFloatValue(FName AttributeName) const`
* `int32 GetIntValue(FName AttributeName) const`
* `bool GetBoolValue(FName AttributeName) const`
* `float GetPercentage(FName AttributeName) const`
* `void RegisterAttributes(USimpleAttributesDefinition* Definitions)`
* `bool RemoveAttribute(FName AttributeName, bool bBroadcastEvent = true)`
* `void IncreaseValue(FName AttributeName, float Amount, bool bBroadcastEvent = true)`
* `void DecreaseValue(FName AttributeName, float Amount, bool bBroadcastEvent = true)`
* `void SetFloatValue(FName AttributeName, float NewValue, bool bBroadcastEvent = true)`
* `void SetIntValue(FName AttributeName, int32 NewValue, bool bBroadcastEvent = true)`
* `void SetBoolValue(FName AttributeName, bool NewValue, bool bBroadcastEvent = true)`
* `void ToggleValue(FName AttributeName, bool bBroadcastEvent = true)`
* `void SetToMax(FName AttributeName, bool bBroadcastEvent = true)`
* `void SetToMin(FName AttributeName, bool bBroadcastEvent = true)`
* `void SetAllToMax(bool bBroadcastEvent = true)`
* `void SetAllToMin(bool bBroadcastEvent = true)`
* `void InflateFromStorage(FSimpleAttributesSubsystemStorage Storage)`
* `bool IsLocked(FName AttributeName)`
* `void Lock(FName AttributeName, bool bBroadcastEvent = true)`
* `void Unlock(FName AttributeName, bool bBroadcastEvent = true)`

## **Enums**

### `ESimpleAttributeType`

Defines the type of attribute.

* `Float`
* `Int`
* `Bool`

### `ESimpleAttributeChangeType`

Defines the type of change event fired when an attribute changes.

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

## **Structs**

### `FSimpleAttributeStorage`

Represents a snapshot of a single attribute's state.

* `FName AttributeName`
* `FText LocalizedAttributeName`
* `FText LocalizedAttributeDescription`
* `ESimpleAttributeType AttributeType`
* `FSimpleAttributeValueContainerStorage ValueContainerStorage`
* `bool bIsLocked`

### `FSimpleAttributeValueContainerStorage`

Holds raw value data for attributes of any type.

* **Float Storage:** `FloatValue`, `FloatMinValue`, `FloatMaxValue`
* **Int Storage:** `IntValue`, `IntMinValue`, `IntMaxValue`
* **Bool Storage:** `BoolValue`
* **String Storage:** `StringValue`

### `FSimpleAttributeDefinition`

Used to define a single attribute in a data asset.

* `FName AttributeName`
* `FText LocalizedAttributeName`
* `FText LocalizedAttributeDescription`
* `USimpleAttributeValueContainerDefinition* ValueContainer`

### `FSimpleAttributesSubsystemStorage`

Represents the entire attribute system's state for persistence.

* `TArray<FSimpleAttributeStorage> Attributes`

## **Data Assets**

### **USimpleAttributesDefinition**

Defines a collection of attributes to be registered in the subsystem.

#### Properties

* `TArray<FSimpleAttributeDefinition> Values`
