# Mobile Device Simulator Profiles

Add this Git URL in Unity Package Manager to install all 12 profiles.

`https://github.com/Anywhere-Music-Player/com.unity.device-simulator-newer-devices.git#1.0.0`

These editor-only profiles target fullscreen games. iPhone profiles report iOS 18.5. The iPad Pro profile reports iPadOS 26 with the status bar hidden and the home indicator inset preserved. Android cutouts are estimates. Check final layouts on hardware.

The iPhone 16 Pro Max and iPad Pro 13-inch M5 profiles also cover the panel resolutions of iPhone 17 Pro Max and iPad Pro 13-inch M4. Apple frames approximate the panel corners, camera openings and bezels. The two generic Android profiles use edge-to-edge screens with no camera inset. Hardware fields are placeholders for layout previews.

The Unity 6 Simulator toolbar lists named models in iPhone, iPad and Android groups. Generic templates and the install prompt are omitted. The original picker remains available if the editor internals change or the package profiles cannot be found.

## Included devices

- Android Phone
- Android Tablet
- iPad Pro 13″ M5
- iPhone 13 mini
- iPhone 13 Pro
- iPhone 15 Pro
- iPhone 15 Pro Max
- iPhone 16 Pro Max
- iPhone SE 3
- Pixel 8
- Galaxy A56
- Galaxy S25 Ultra

The iPhone 13 Pro profile is adapted from Unity Device Simulator Devices 1.0.1 under the Unity Companion License.

Based on [Newer Devices](https://github.com/desdinovait/com.unity.device-simulator-newer-devices) by desdinovait.

- **Overlay images**: Apple frames are original geometric drawings. Android frames come from the upstream collection.
- **Device definitions**: the JSON structure and the `systemInfo` / `graphicsDependentData` fields are derived from Unity's `com.unity.device-simulator.devices` package, licensed under the [Unity Companion License](https://unity3d.com/legal/licenses/unity_companion_license). Use them in Unity-based projects according to that license.
- **Specifications**: resolutions and pixel densities come from the manufacturers' published specifications.

*Apple, iPhone and iPad are trademarks of Apple Inc. Samsung and Galaxy are trademarks of Samsung Electronics Co., Ltd. Xiaomi and Redmi are trademarks of Xiaomi Inc. Google and Pixel are trademarks of Google LLC. This project is not affiliated with or endorsed by Unity Technologies or any device manufacturer.*
