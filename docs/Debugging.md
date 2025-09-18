# Debugging Your Game

**SimpleAttributes** comes packaged with an Editor Utility to allow you to view your game's attributes while running your game in PIE.

![Simple Attributes Editor UI](./Images/EditorUI.png)

Once attributes are registered via the `SimpleAttributesSubsystem`, all attributes defined in the Data Asset will be present within the Editor UI.

To open the editor, navigate to `Window -> Simple Attributes`.

## Editor Features

By default, the editor will display a Search Field, a Refresh Button, and a dropdown menu with a few options.

![Simple Attributes Editor Toolbar](./Images/EditorUIToolbar.png)

* **Search:** Search by attribute name ID, localized name, or localized description.
* **Refresh Button:** Attempts to find attributes and display them in the editor. Attributes are only available while your game is running in PIE. Otherwise the attribute list will be blank.
* **Automatic Refresh:** Enabling **Automatic Refresh** in the editor will set a 1 second timer that automatically calls Refresh. While this should present no performance issues, be sure to disable this when you are not running your game in PIE. You may enable this to check in real time if your game is working as expected.
* **Display Attribute Name:** When enabled, the localized name field will be displayed in the attributes list.
* **Display Attribute Description:** When enabled, the localized description field will be displayed in the attributes list.
* **Verbose Logging:** When enabled, the `SimpleAttributesEditorLog` will send logs to the Output Log. Use this to debug the editor if attributes are not displaying correctly.

## Debugging SimpleAttributes

### Logs

If **SimpleAttributes** is not tracking attributes or is not working properly, the first step is to enable the logs in your project. To do this, you will need to open your project's `DefaultEngine.ini` file. At the end of the file, add the following lines:

```ini
[Core.Log]
SimpleAttributesLog=Verbose
SimpleAttributesEditorLog=Verbose
```

Enabling these will display the internal logs for **SimpleAttributes**. These can be used to trace the execution path to see where the problem is occurring.

### Issues & Support

If you diagnose a problem with **SimpleAttributes**, are unable to get it working properly, or have a new feature request, please add an issue to the [Github Issue Tracker](https://github.com/Ericdowney/SimpleAttributesExample/issues).