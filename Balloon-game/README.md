# Unity VR Balloon Game with ZIVRA Integration

A virtual reality balloon-popping game developed in Unity for the Meta Quest 3, serving as a reference XR application to demonstrate integration with the ZIVRA platform through a custom plugin (ZIVRA-plugin) that communicates with the back-end services.

## Key Components

1.  **GameManager.cs**
    This is the central script that manages the overall game state, player sessions, and score. It serves as the primary entry point for the game's logic.

2.  **BalloonSpawner.cs & BalloonBehaviour.cs**
    These scripts handle the core gameplay mechanic. `BalloonSpawner` is responsible for creating balloons at runtime, while `BalloonBehaviour` defines the properties and actions of each individual balloon, such as what happens when it's popped.

3.  **QSD-Client-plugin.dll**
    This is the pre-compiled plugin (.dll file) that handles all communication with the ZIVRA backend. The game scripts interact with this plugin to send and receive data, such as exercise information and results. If any changes are made to the plugin you will need to rebuild it and paste it in the game files directory.

## Requirements

Before you begin, ensure you have the following hardware and software installed:

- **Hardware:**
  - Meta Quest 3 headset
  - A VR-Ready PC with a dedicated graphics card (NVIDIA or AMD)

- **Software:**
  - [Meta Quest PC App](https://www.meta.com/quest/setup/)
  - [Unity Hub](https://unity.com/download)
  - Unity Editor **6000.0.46f1** (or a newer Unity 6 version) with **Android Build Support** module.
  - **Git** (required for fetching some of the packages)
  - A code editor like **Visual Studio** or **JetBrains Rider**

## Setup and Installation

1.  **Enable Developer Mode on Meta Quest**
    You must enable developer mode on your headset to run apps from Unity. If you don't see a "Developer" tab in your headset's settings, follow an official guide to enable it.

2.  **Clone the Repository**
    Clone this repository to your local machine using Git:

    ```sh
    git clone <your-repository-url>
    ```

3.  **Open the Unity Project**
    - Launch Unity Hub.
    - Click "Open" and select the cloned project folder.
    - Unity will begin importing the project and resolving the necessary packages listed in `Packages/manifest.json`. This may take some time.
    - **Note:** One of the dependencies, the Meta Movement SDK, is fetched directly from a GitHub repository, which is why **Git is required**.

4.  **Verify Meta XR SDKs**
    This project relies on several Meta XR packages.
    - Go to **Window > Package Manager**.
    - Ensure that **Meta XR SDK All-in-One** (`com.meta.xr.sdk.all`) and **Meta XR Movement SDK** (`com.meta.xr.sdk.movement`) are installed. If they are missing, Unity may have failed to resolve them.

5.  **Import Required Samples (Important)**
    Some features require sample assets to be imported into the project. While several packages offer samples, **it is especially important to install the samples for the Meta Movement SDK**, as they are often required for the core movement features to work correctly.
    - In the **Package Manager**, find the **Meta XR Movement SDK**.
    - Select it, go to the **Samples** tab in the right-hand pane, and click the **Import** button next to any available samples.

6.  **Open the Main Scene**
    - In the **Project** window, navigate to the `Assets/Scenes` folder.
    - Double-click the `SampleScene.unity` file to open it.

7.  **Run the Game (In-Editor)**
    - Connect your Meta Quest to your PC with a Link Cable.
    - Launch the Meta Quest PC app and enable Quest Link (or Air Link).
    - On your headset, open the Control Center (located in the bottom-left corner of the home bar) and tap **Link** to activate Meta Horizon Link.
    - Once in the Link environment, press the **Play** button in the Unity Editor.
    - The game should now start and be visible inside your headset.

## Local Configuration Files

**NOTE**: the local configuration file is currently **NOT** working. To change the ZIVRA user login information, navigate to `Assets/Zivra/Main.cs` and change the email and password variables used in the ZivraClient and rebuild and deploy the APK.

~~The game stores local configuration data on your PC (such as the ZIVRA user login information).~~ 

- ~~**Configfile Path on PC:** `C:\Users\<YourUsername>\AppData\LocalLow\DefaultCompany\Balloon game`~~
    - ~~Replace `<YourUsername>` with your actual Windows username.~~
- ~~**Configfile Path on Quest:** `Quest\Internal Shared Storage\Android\data\com.DefaultCompany.MixedRealityTemplate\files\user_config.json`~~
- ~~**Important:** The configuration file will only exist locally after you **launch the game at least once**. On the first run, the game will create the necessary directories and configuration files.
  For the Headset file you will need to copy it locally to modify it and then save it again on the headset to apply changes.~~

## Building a Standalone APK for Meta Quest

To run the game on your headset without being connected to the PC, you need to build and install an `.apk` file.

### 1. Prerequisites (One-Time Setup)

Ensure the **Android Build Support** module is installed for your Unity Editor version (you can add it via Unity Hub). You will also need the Android SDK, NDK, and OpenJDK, which can be configured in Unity's preferences.

### 2. Switch Platform to Android

- Go to **File > Build Profiles**.
- In the `Platform` list, select **Android**.
- Click **Switch Platform** and wait for the process to complete.

### 3. Configure Android Build Profiles

- Still in **Build Profiles**, make sure the following are set for the Android platform:
  - `Export Project`: **Unchecked**
  - `Build App Bundle (Google Play)`: **Unchecked**
  - `Compression Method`: **LZ4** (or Default)

### 4. Configure XR Plug-in Management for Quest

- Go to **Edit > Project Settings > XR Plug-in Management**.
- Select the **Android** tab.
- Check the box for **OpenXR**.

### 5. Configure OpenXR Features

- In the same window, under the `OpenXR` section, click on the `Features` list.
- Ensure at least the following are **enabled**:
  - `Meta Quest`
  - `Meta XR`

### 6. Configure Player Settings 

- Go to **Edit > Project Settings > Player**, and select the **Android** tab.
- Under **Other Settings**, configure the following:
  - **Identification**:
    - `Package Name`: `com.YourCompany.BalloonGame` (or another unique name)
  - **Rendering**:
    - `Graphics APIs`: Should have `Vulkan` and/or `OpenGLES3`. Vulkan is recommended.
    - `Color Space`: **Linear**
  - **Configuration**:
    - `Scripting Backend`: **IL2CPP**
    - `Target Architectures`: **ARM64** (only this one should be checked)
  - **API Levels**:
    - `Minimum API Level`: **Android 12L (API level 32)**
    - `Target API Level`: **Android 12L (API level 32)**.
  - **Optimization**:
    - `Managed Stripping Level`: **Minimal**.

### 7. Configure Publishing Settings

- In the same `Player` settings window, scroll down to **Publishing Settings**.
- Ensure the following is set:
  - `Custom Main Manifest`: **Checked**

### 8. Build the APK

- Return to **File > Build Profiles**.
- Click **Build**. This will create an `.apk` file.
- Alternatively, if your headset is connected via USB, you can use **Build And Run** to automatically build the APK, install it on the headset, and launch it.

## Troubleshooting

- **Missing Unity Modules:** If Unity prompts you about missing modules (e.g., Android Build Support), use Unity Hub to add them to your editor installation.
- **Build Errors:** For Android build errors, ensure all required tools (JDK, SDK, NDK) are correctly configured in Unity's settings via **Edit > Preferences > External Tools**.
  **Build Failure:** "Exception while marshalling C:\Program Files\Unity\Hub\Editor\6000.0.46f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\build-tools\34.0.0\package.xml. Probably the SDK is read-only."
  If you get this error here is how to fix it: - Go to “C:\Program Files\Unity\2022.3.4f1\Editor\Data\PlaybackEngines” in File Explorer. - Right click the folder “AndroidPlayer” and pick “Properties”. - Navigate to the “Security” tab and click “Edit”. - In the list of users on the OS, pick “Users (\Users)” ( will differ based on your PC’s name.) tick the box “Full Access” in permissions list below, then Apply.
- **Meta Quest Connection Issues:**
  - Ensure Quest Link is enabled in the headset's settings.
  - If the connection fails, try restarting both your PC and the headset.
  - Make sure the Meta Quest PC app is running and shows your headset as connected.
- **First session not saved:** after deploying the game to the headset for the first time, the first session does not get recroded properly. After recording the second session the session should be saved properly.
