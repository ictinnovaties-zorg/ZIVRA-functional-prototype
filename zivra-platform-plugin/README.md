# ZIVRA Plugin 

 A reusable Unity plugin that enables integration between XR applications and the ZIVRA back-end. It handles movement tracking and API communication, transmitting game and movement data to the platform.

## Explanation of Each Project

### 1. **ApiTestApplication**

This project simulates the **ZIVRA Server** through a mock API. It's designed to act as a test environment for the integration, mocking expected responses from the ZIVRA system. Developers use this project to simulate the behavior of the server, allowing them to test the client-side integration and verify that it works as expected without needing access to a live ZIVRA server.

### 2. **ConsoleTestApplication**

The **ConsoleTestApplication** is a utility for developers to manually test the integration logic. It's a console application that helps developers test the functionality of the ZIVRA client in a standalone environment. This project is useful for quick, isolated tests to ensure the core integration is functioning before incorporating it into the VR game or Unity project.

### 3. **QSD-Client-plugin**

The **QSD-Client-plugin** is the main plugin that integrates with the ZIVRA system. It contains the class library and logic needed for communication between the VR game and ZIVRA. After building this project, the resulting DLL is used to enable the ZIVRA integration within the game. It should be placed into the VR game's directory to enable full interaction with the ZIVRA platform.
If any changes are made to the plugin you will need to rebuild it and paste it in the game files directory.

### 4. **ZIVRA.TESTS**

**ZIVRA.TESTS** is a unit testing project where the various components of the ZIVRA integration are tested for correctness. This project includes automated tests designed to validate the functionality of different parts of the integration, ensuring the logic works as expected. Unit tests are crucial for catching bugs early and maintaining the overall quality of the integration.

---

## Pre-installation Steps for Unity Plugin (Prerequisites) Within VR Game

Before configuring the Unity plugin, the following steps must be completed:

### 1. **Install NuGet for Unity**

- Download the NuGet for Unity package from [here](https://github.com/GlitchEnzo/NuGetForUnity/releases/tag/v4.2.0).
- This tool enables Unity to manage NuGet packages, making it easier to integrate external libraries such as **WebSocketSharp**.

### 2. **Import NuGet Package into Unity**

- After downloading the NuGet package, import it into your Unity project. This will allow Unity to handle NuGet packages, providing access to the dependencies required for integration.

### 3. **Install WebSocketSharp Package**

- Once NuGet is installed in Unity, go to the Unity menu and click **NuGet** > **Manage NuGet Packages**.
- Search for and install the **WebSocketSharp-netstandard** package. This dependency is required to establish WebSocket communication between Unity and ZIVRA.

---

## Integration Process

Once you've completed the prerequisite steps for Unity, follow these steps to integrate the plugin:

### 1. **Configure `LaunchSettings.json`**

- Use the provided example configuration file to configure `LaunchSettings.json`. This is necessary for establishing a connection to the ZIVRA system.
- This file is found in the QSD-client-plugin project under the `Properties` folder.

### LaunchSettings Configuration

| Name                          | Description                                                                                                 |
| ----------------------------- | ----------------------------------------------------------------------------------------------------------- |
| `ZIVRA_BACKEND_URL`           | The REST API URL used to establish the connection with the ZIVRA client.                                    |
| `ZIVRA_BACKEND_WEBSOCKET_URL` | The WebSocket URL used to establish the connection with the ZIVRA client, enabling real-time communication. |

### 2. **Build the `QSD-Client-plugin` Project**

- After configuring the `LaunchSettings.json`, build the **QSD-Client-plugin** project to generate the DLL file that contains the integration logic.

### Runtime configuration (new: `user_config.json`)

Starting with the recent plugin changes, the backend endpoints and user credentials can be provided at runtime via a separate JSON file named `user_config.json`. The Unity/headset client will read this file at startup so endpoints and login can be changed on the device without rebuilding the game.

- Exact path on Quest devices (where the Unity build stores persistent files):

  Quest\Internal Shared Storage\Android\data\com.DefaultCompany.MixedRealityTemplate\files\user_config.json

- Expected JSON fields:

```json
{
  "backendApiUrl": "https://api.example.com",
  "backendWebSocketUrl": "wss://ws.example.com",
  "email": "user@example.com",
  "password": "secret"
}
```

- Local configuration file path (PC):
  - **Path:** `C:\Users\<YourUsername>\AppData\LocalLow\DefaultCompany\Balloon game`
  - Replace `<YourUsername>` with your actual Windows username.
  - **Important:** The configuration file will only exist locally after you **launch the game at least once**. On the first run, the game will create the necessary directories and configuration files.

- Important notes:
  - The keys `backendApiUrl` and `backendWebSocketUrl` are required when `ZivraClient` is initialized. The constructor validates their presence and will throw an exception if they are missing.
  - This file allows modifying the backend URLs and credentials directly on the headset (for example via USB file editing) without rebuilding the plugin.
  - `EnvironmentalVariablesUtils` remains available to read embedded defaults (launch settings) but is not the primary runtime configuration source.

See implementation details in the sources: [QSD-Client-plugin/Services/ZivraClient.cs](QSD-Client-plugin/Services/ZivraClient.cs#L1-L120) and [QSD-Client-plugin/Utils/EnvironmentalVariablesUtils.cs](QSD-Client-plugin/Utils/EnvironmentalVariablesUtils.cs#L1-L120).

For additional context, refer to the technical design: [technical_design_plugin_v2.txt](technical_design_plugin_v2.txt#L100-L140).

- Now you have got to build the project. This can be done in multiple ways:
    1. To build the project, right-click on the project in your IDE of choice and select **Build**.
    2. This can also be done using the command line or terminal using the command `dotnet build QSD-Client-Plugin/QSD-Client-Plugin.csproj. (This only works if you are in the root folder of the project)`

### 3. **Copy the DLL to Your VR Game**

- Navigate to the folder `{projectroot}\QSD-Client-plugin\bin\Debug\{current .NET version}}` where the DLL is located, currently we are using netstandard2.0.
- Copy this DLL into your VR game project, replacing any older versions of the DLL that might exist.
- If any issues arise, delete all old DLL and paste the new one into the VR game's directory.


