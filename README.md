
# File Monitoring Service

## Overview
The **Windows File Monitoring Service** is a custom-built Windows Service designed to automate file handling within a designated directory. It continuously watches a specified source folder and, upon detecting a new file, renames it using a unique GUID, then moves it to a predefined destination folder. Additionally, all actions and events are recorded in a configurable log file to ensure transparency and traceability.

## Key Features
- **Automatic Folder Monitoring**: Watches a specific folder for any newly added files.
- **Unique File Renaming**: Assigns a globally unique identifier (GUID) as the new file name to ensure uniqueness.
- **File Relocation**: Moves processed files to a destination folder for storage or further handling.
- **Event Logging**: Captures detailed logs of each operation including detections, renaming, movements, and errors.
- **Flexible Configuration**: All paths and file names are customizable via the `App.config` file.

## Configuration

Settings are defined in the `App.config` file using the `<appSettings>` section. If not customized, the service uses default values:

```xml
<appSettings>
  <add key="SourceFolder" value="C:\FileMonitoring\Source" />
  <add key="DestinationFolder" value="C:\FileMonitoring\Destination" />
  <add key="LogFolder" value="C:\FileMonitoring\Logs" />
  <add key="LogFileName" value="Logs.txt" />
</appSettings>
```

- `SourceFolder`: The folder to be monitored for new files.
- `DestinationFolder`: The folder where renamed files are moved.
- `LogFolder`: The folder where the log file is stored.
- `LogFileName`: The name of the text file used to store logs.

## Installation Instructions

1. **Build the project** in Visual Studio using either Debug or Release configuration.
2. **Deploy the output** (`.exe` and any dependencies) to a target directory (e.g., `C:\Services\FileMonitoringService`).
3. **Install the service** using the .NET utility `InstallUtil.exe`:

   ```cmd
   InstallUtil.exe FileMonitoringService.exe
   ```

4. **Start the service** using the Services console or via command line:

   ```cmd
   sc start FileMonitoringService
   ```

## Example Log Entry

```
[06/08/2025 08:43:32 م] Service Started.
[06/08/2025 08:43:32 م] File monitoring started on folder: C:\FileMonitoring\Source
[06/08/2025 08:44:01 م] File detected: C:\FileMonitoring\Source\Test.txt
[06/08/2025 08:44:01 م] File moved: C:\FileMonitoring\Source\Test.txt -> C:\FileMonitoring\Destination\d8672f25-84f6-4977-a521-c46d159f1dce.txt
```

## Notes

- The service automatically creates the required folders if they do not exist and if proper permissions are granted.
- In case of any exceptions during file handling, detailed error messages are logged to assist in troubleshooting.
- The log file is created in the specified log folder with the name defined in the configuration.


---

This solution is ideal for automated environments that require traceable and secure file intake processing with minimal human intervention.
