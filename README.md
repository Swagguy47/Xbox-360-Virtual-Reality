# Xbox 360 Virtual Reality Demo
An experimental Xbox 360 game featuring stereoscopic rendering & handling of real time tracking data & inputs from a connected PC, resulting in full 6-degrees-of-freedom Virtual Realty playable on console.

# Architecture:
The project works in three parts which all come together to make the demo a reality.
- A homemade VR headset with a display panel which accepts HDMI from the console, carrying a Vive Tracker (or any alternative) for tracking data + any standard VR controllers.
- The TrackingBridge application receives hardware tracking & input data from SteamVR running on a host PC, then sends it to the console via UDP over direct ethernet connection.
- X360VR is sideloaded onto a devkit or modded console and receives the tracking & input data from the bridge, then implements it in a full 6DoF + motion controller demo game which is rendered as a split stereoscopic picture onto the connected headset display.

# Planned Milestones:
- [x] - Tools and pipeline are set up & a playable console build has been tested.
- [x] - Build is stable and a placeholder foundation for testing is implemented.
- [x] - Split stereoscopic rendering & lens correction run well on console & complex scenes.
- [x] - TrackingBridge can send and receive packets from the console.
- [ ] - Controller & headset tracking positions & orientations respond to mock data.
- [ ] - Lens correction, view offset, fov & ipd can be calibrated and saved to the pc.
- [ ] - TrackingBridge can read and send SteamVR tracking data.
- [ ] - TrackingBridge can read and send SteamVR inputs.
- [ ] - VR Controller inputs are handled and respond to received data.
- [ ] - Console demo content is created, bugfixing, QOL features added.

*This timeline of planned features is how I will track versions & progress on this project.*

# Tools Utilized:
Unity 5.4.1f1 (X360VR)

Visual Studio 2010 Ultimate (X360VR)

Xbox 360 SDK 21256.8 (X360VR)

Visual Studio 2022 (TrackingBridge)

OpenVR SDK (TrackingBridge)

Bambu Slicer (Headset Files)

# Setup:
1. Assemble your own basic HDMI panel VR headset. Details listed in `HeadsetFiles` folder.
1. Download the files in releases (or compile them yourself).
2. Unzip `X360VR.zip` and sideload the game folder onto a devkit or modded Xbox 360 console.
3. Connect your Xbox 360 to a PC via Ethernet & to your headset via HDMI.
4. Launch SteamVR and ensure your controllers & headset-mounted tracker are all turned on & detected.
5. Unzip & run `TrackingBridge` while SteamVR is running.
6. Configure the Xbox 360's IP settings to the values printed in TrackingBridge.
6. Launch the demo (`X360VR.xex`) on your console and put on the headset.

# 🚫 No AI 🚫
This project was planned and developed by a human. I do not permit AI usage on this project for any future commits or training. Any submitted code will be scanned before approval.
