# Factory Digital Twin

A Unity 6 digital twin of a single-floor factory: four camera views, a roof that lifts on a Timeline, simulated plant telemetry, live weather and CCTV events that a web page can react to.

**Live demo:** https://anmolbajpai.com/DigitalTwin-Factory/ (desktop browser)

![Overview with the Factory Overview and Site Status panels](Docs/Screenshots/overview.png)

All plant numbers (production, machine status, headcount, indoor sensors) are simulated. The weather is real.

## What it does

**Overview.** The building from outside with the roof on. You can orbit and zoom. A tooltip above the roof shows alerts and the number of people on site; the left panel has production, efficiency, power, alerts, machine status and output per zone; the right panel has headcount, footfall, indoor sensors and the outdoor weather.

**Interior.** The roof lifts off on a Timeline and the interior lights fade on. Pins over each zone show headcount and status, CCTV icons sit at the camera mounts, and the right panel lists the four zones. Home closes the roof again, smoothly, even if it is still opening.

**Zone.** The camera frames one zone (Assembly, Packaging, Inspection or Storage) and opens ZoneUI. The Production tab has machine counts, production rate, temperature, vibration, power and an output trend. The People tab has an occupancy meter with capacity and alert threshold, peak hours and occupancy through the day.

**CCTV.** Six fixed camera mounts, four inside and two outside. Selecting one moves the view to that mount's pitch and yaw, shows a recording overlay, and sends `ON_CameraFeed_CLICK` to the web page, which opens a camera feed drawer.

**Weather.** Current temperature, humidity and condition from Open-Meteo, shown in the top bar and on the Site Status panel. On the web the page asks for your location; if you say no, it shows the weather at the factory in Bengaluru.

| Interior | Zone | CCTV with the web drawer |
|---|---|---|
| ![Interior view](Docs/Screenshots/interior.png) | ![Assembly zone](Docs/Screenshots/zone.png) | ![CAM-05 with the camera feed drawer](Docs/Screenshots/cctv.png) |

## Brief to implementation

The brief is `Docs/Reference/Digital twin Requirements.docx`. Paths are under `Assets/_Project/`.

| Requirement | Where it lives |
|---|---|
| **Overview (default):** building from outside, roof on; main tooltip, facility footfall, occupancy status, environmental sensors | `CameraDirector` + `OverviewOrbitInput` (overview camera), `MarkersView` (main tooltip), `SiteStatusView` + `UI/Uxml/SiteStatus.uxml` (footfall, occupancy status, sensors, weather), `FactoryOverviewView` |
| **Roof-lift:** Timeline lifts the roof, `lightSwitch` turns on interior lights, interior info panel | `Timeline/RoofOpen.playable`, `Timeline/RoofClose.playable`, `Timeline/Signals/lightSwitch_On.signal` and `lightSwitch_Off.signal`, `InteriorLighting.lightSwitch(bool)`, `RoofController`, `InteriorView` |
| **Home reverses smoothly** | `ViewStateMachine.GoHome()` from the Home button (`TopBarView`), the H key and the page; `RoofController` turns the roof around from its current frame |
| **Zone views:** camera centres on a zone; ZoneUI with occupancy sliders, peak hours, footfall/occupancy graphs | `ZoneRegistry` + `FacilityNaming` (zones from object names), `ZoneCameraAngle.Frame` + `CameraAngleRig`, `ZoneUI` + `UI/Uxml/ZoneUI.uxml`, controls `OccupancySlider`, `BarChart`, `AreaLineChart` |
| **CCTV:** camera moves to CCTV points by pitch/yaw (`ZoneCameraAngle`); clicking an icon sends `ON_CameraFeed_CLICK` to the web page | `CctvCameraPoint` (holds a `ZoneCameraAngle`), `CameraAngleRig`, CCTV icons in `MarkersView`, `AppRoot.RaiseCameraFeed`, `WebBridge`, `CameraFeedPayload`, `Plugins/WebGL/KloudspotBridge.jslib`, drawer in `Assets/WebGLTemplates/KloudspotShell/` |
| **Weather:** free API through `UnityWebRequest`; temperature, humidity, condition and icon on the overview UI next to the sensors | `OpenMeteoWeatherService`, `OpenMeteoParser`, `WmoWeatherCodes`, `WeatherIcons`, `LocationParser`, weather card in `SiteStatusView` |

## Setup

1. Unity 6.7 LTS (6000.7.0f1), URP 17.7. Add Web Build Support in Unity Hub if you want to build for the browser.
2. Open the project folder in Unity Hub.
3. Open `Assets/_Project/Scenes/DigitalTwin.unity` and press Play. The Game view works best at 16:9.

The active platform is **Web**. To work on Windows, open File > Build Profiles, choose Windows and click Switch Platform. Both platforms use the PC quality level.

EditMode tests (93) are in `Assets/_Project/Scripts/Tests/EditMode`; run them from Window > General > Test Runner.

`com.unity.pipeline` in `Packages/manifest.json` is command-line tooling I used while building the project. The app doesn't use it.

## Building

**Windows:** File > Build Profiles > Windows > Switch Platform > Build.

**Web:** File > Build Profiles > Web > Build. The page around the canvas is the custom template `Assets/WebGLTemplates/KloudspotShell/` (plain HTML, CSS and JavaScript, no external scripts or fonts). Player settings for Web:
- **Compression: Disabled.** GitHub Pages can't send the `Content-Encoding` header that Brotli or gzip builds need, so compressed files would either fail or need Unity's slower JavaScript decompression fallback. The build is about 56 MB uncompressed.
- Graphics API: WebGL2 only.
- Splash screen: off.

**Deploying to GitHub Pages.** The site lives on an orphan `gh-pages` branch, checked out as a worktree next to the project, so build files never enter the code history.

One-time setup, from the project folder:

```sh
git worktree add --orphan -b gh-pages ../gh-pages
```

Then for each deploy, after building into `../WebBuild`:

```sh
cd ../gh-pages
git rm -rq --ignore-unmatch . && git clean -fdq
cp -r ../WebBuild/. . && touch .nojekyll
git add -A && git commit -m "Deploy web build" && git push -u origin gh-pages
```

In the repository settings, Pages is set to deploy from the `gh-pages` branch, root folder. `.nojekyll` stops Pages from running Jekyll over the build.

## Project structure

My code and assets are under `Assets/_Project`, and the web page template is in `Assets/WebGLTemplates`. There are three assembly definitions, and the code uses the namespaces `Kloudspot.DigitalTwin.Core`, `.Camera`, `.Facility`, `.Telemetry`, `.Weather`, `.UI` and `.Web`.

```
Assets/
  _Project/
    Art/                   Factory model (factory_.fbx) and its materials, as provided
    Plugins/WebGL/         KloudspotBridge.jslib: sends events to the page, asks the browser for location
    Scenes/                DigitalTwin.unity (the only scene) and its volume profile
    Scripts/
      Runtime/             Kloudspot.DigitalTwin.Runtime.asmdef
        Camera/            Cinemachine views, camera angles, CCTV mounts, orbit input
        Core/              AppRoot, ViewStateMachine, keyboard shortcuts
        Facility/          Zones from object names, roof controller, interior lights, machine lamps
        Telemetry/         ITelemetrySource, the simulated source, FacilityModel, occupancy rules
        UI/                Dashboard controller, one view class per panel, marker layer
          Controls/        Custom UI Toolkit controls: charts, KPI tile, panel header, tab bar
        Weather/           Open-Meteo service, response parser, WMO codes, location parsing
        Web/               WebBridge, camera payload, inbound web commands
      Editor/              Kloudspot.DigitalTwin.Editor.asmdef: scene validator menu item
      Tests/EditMode/      Kloudspot.DigitalTwin.Tests.EditMode.asmdef: 93 EditMode tests
    Timeline/              RoofOpen and RoofClose timelines, lightSwitch signals
    UI/
      Uxml/                AppShell and one UXML per panel; Dev/ControlsGallery for UI Builder
      Uss/                 Theme.uss: colour, spacing and radius variables, all styles
      Theme/               Runtime theme (.tss)
      Icons/, Fonts/       Lucide icons and Inter, with their licences
  WebGLTemplates/
    KloudspotShell/        The web page around the canvas: header, camera feed drawer, event log
Docs/
  Reference/               The brief and the UI mockup
  Screenshots/             Screenshots used in this README
```

## Controls

**Mouse**
- Left-drag to orbit, scroll to zoom (Overview and Interior). Drags and scrolls that start on a panel are ignored.
- Click the tooltip above the roof to open the interior, a zone pin to open that zone, or a camera icon to open that camera.
- Click a zone row in the Interior panel to open that zone.

**Keyboard**

| Key | Action |
|---|---|
| H | Home (Overview, roof closes) |
| R | Open or close the roof |
| 1 to 4 | Assembly, Packaging, Inspection, Storage |
| C | Next CCTV camera |
| Esc | Back one level |

**Top bar:** Home, breadcrumb, roof toggle, zone buttons 1 to 4, a camera list, weather and clock. The buttons call the same methods as the keys.

**Web page buttons:** Home, Roof, Assembly, Packaging, Inspection and Storage call into Unity with `unityInstance.SendMessage("WebBridge", ...)`. The page can also call `OpenCamera("CAM-05")`.

## How it works

**Data flow.** Telemetry comes from an `ITelemetrySource`. `FacilityModel` holds the latest snapshot and raises `Changed`; each view subscribes and updates its own elements. Views never read scene objects or the source directly.

```
SimulatedTelemetrySource (ITelemetrySource)
        > FacilityModel.Changed
        > FactoryOverviewView, SiteStatusView, InteriorView, ZoneUI, MarkersView, MachineStatusPresenter (CNC lamps)
```

`AppRoot` is the one place that wires systems together. It also builds a plain list of cameras (`CameraInfo`) so the UI knows about CCTV mounts without touching their GameObjects.

**ViewStateMachine.** A plain C# class (no MonoBehaviour) owns the four states: Overview, Interior, Zone and CCTV. Buttons, keys, markers and web commands all call it, and it raises one `Changed` event. `AppRoot` reacts by opening or closing the roof, moving the cameras and sending the CCTV event; `DashboardController` shows and hides panels. Because it has no Unity dependencies, every transition rule is covered by EditMode tests.

**Roof Timeline.** The FBX has one baked take, `Roof_Control|Roof_Open_Close` at 24 fps. The importer splits it into `Roof_Open` (frames 0 to 123) and `Roof_Close` (frames 145 to 239), and two Timelines play them on the `factory_` object. Each Timeline has a signal track: `lightSwitch_On` fires at 0.8 s into the open, `lightSwitch_Off` near the end of the close, and a `SignalReceiver` calls `InteriorLighting.lightSwitch`, which fades the lights. If Home is pressed while the roof is still moving, `RoofController` keeps the current Timeline and steps the director's time backwards each frame, so the roof reverses from wherever it is instead of jumping. Signals don't fire while the time is set by hand, so the controller calls `lightSwitch` itself at the turn.

**Cameras.** Cinemachine 3. The overview camera uses `CinemachineOrbitalFollow` and `CinemachineRotationComposer`; zone and CCTV views each use one camera moved by `CameraAngleRig` to a `ZoneCameraAngle` (pivot, pitch, yaw, distance, field of view). `CameraDirector` changes views by setting `Priority`, and the `CinemachineBrain` blends between them.

**CCTV event contract.** When the twin enters a CCTV view (icon, camera list, C key or the page's `OpenCamera`), `WebBridge` calls a `.jslib` function that dispatches a `CustomEvent` on `window`:

```js
window.addEventListener("ON_CameraFeed_CLICK", (event) => console.log(event.detail));
```

```json
{
  "cameraId": "CAM-05",
  "zoneId": "entrance",
  "label": "Entrance Gate",
  "streamUrl": "https://example.com/streams/cctv-entrance",
  "pitch": 35.3,
  "yaw": 135.0,
  "timestamp": "2026-12-13T21:11:52Z"
}
```

`streamUrl` is a placeholder. In the Editor the same JSON is written to the Console. In the other direction the page calls `unityInstance.SendMessage("WebBridge", method, arg)` with `GoHome`, `ToggleRoof`, `FocusZone("assembly")` or `OpenCamera("CAM-05")`; these go through the same `ViewStateMachine` calls as the buttons.

**Marker layer.** Tooltips, zone pins and camera icons are UI Toolkit elements pinned to world points with `RuntimePanelUtils.CameraTransformWorldToPanel` and `style.translate`. They are created once and only moved each frame, with no per-frame allocations. Markers behind the camera are hidden, overlapping markers are lifted above each other, and markers that would sit on a panel are hidden. The layer runs after the Cinemachine brain so markers don't lag a frame behind the camera.

## Decisions

- **UI Toolkit with Painter2D charts.** Panels are UXML and USS, with colours and spacing in `Theme.uss` variables taken from the mockup. The donut, bar, line and meter controls are small `[UxmlElement]` classes that draw with Painter2D, so there is no chart package and the same code runs on the web. Their maths is plain C# with tests.
- **Cinemachine 3 views by priority.** Each view is a camera; switching sets one camera's priority above the others and the brain blends. That keeps the camera moves out of my code.
- **Open-Meteo instead of OpenWeatherMap.** Open-Meteo needs no API key, so there is no key to leak from a public web build, and it allows cross-origin requests, so the browser can call it directly with no proxy.
- **Viewer location with a factory fallback.** On the web the page asks the browser for the viewer's location and names the place with BigDataCloud's free client-side reverse geocoding. If the viewer says no, or in the Editor and on Windows, it uses the factory location (Bengaluru). The last good reading is cached and marked "cached" when a refresh fails.
- **PC quality level (Forward+) on the web.** The Web platform used to fall back to the Mobile quality level, whose plain Forward renderer allows 4 extra lights per object. The floor is a single mesh, so most of the 11 interior lights never reached it. The PC renderer is Forward+, which URP 17.7 also runs on WebGL2 (it uses constant buffers instead of structured buffers there) and has no per-object light limit, so Web now uses the PC level.
- **Git LFS removed.** The assets are small (the FBX is about 0.5 MB). With LFS, GitHub's "Download ZIP" and GitHub Pages can hand out pointer files instead of the real files, which would break a reviewer's download and the deployed site.

## Why footfall in a factory

The brief uses station words: footfall, occupancy, peak hours, platform, waiting area. In a factory I read them as worker headcount per zone, counted from the CCTV cameras. So "occupancy" is how many people are in a zone now against its capacity, "footfall" is how many entered today, and "peak hours" are the busiest hours of the shift.

## Simulated data and a real feed

`SimulatedTelemetrySource` starts at the mockup's values (12,450 pcs, 92%, 320 kW, 2 alerts) and drifts them inside a small range every 2 seconds. Machine counts come from the model itself, so Assembly has 12 machines, not the mockup's 16. Headcount, footfall, indoor temperature, humidity and CO2 are simulated per zone, and the site totals are the sum of the zones. The hours of output history before the last hour are generated.

A real feed needs one new class that implements `ITelemetrySource`: it exposes the latest `TelemetrySnapshot` and raises `Updated` when new data arrives, for example from a REST poll or a WebSocket. `AppRoot` creates it instead of the simulated source. Machines are matched by their names in the model (`CNC_01`, `Forklift_02`), so a real source has to use the same ids. Nothing in the views changes.

## Known limitations

- All plant data and the camera video are simulated. The feed drawer draws noise, not a stream.
- Markers have no occlusion test, so a zone pin or camera icon can show through a wall.
- Desktop only. There is no touch input for orbit and zoom, and the page shows a "best on desktop" note on small screens.
- This submission is tested as a Web build and in the Editor. The Windows build uses the same scene and settings.
- The panels follow the mockup's layout and colours but are flatter: no bevelled border, gradient or drop shadow, and the icons are outline icons rather than the mockup's solid ones.
- The first web load downloads about 56 MB, because the build is uncompressed for GitHub Pages.

## Credits

- Weather data by [Open-Meteo.com](https://open-meteo.com/), licensed under [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/).
- Place names by [BigDataCloud](https://www.bigdatacloud.com/) (free client-side reverse geocoding).
- Icons from [Lucide](https://lucide.dev/), ISC License (`Assets/_Project/UI/Icons/LUCIDE_LICENSE.txt`).
- Font: [Inter](https://rsms.me/inter/), SIL Open Font License 1.1 (`Assets/_Project/UI/Fonts/INTER_OFL_LICENSE.txt`).
- The factory model and UI mockup were provided with the brief.
