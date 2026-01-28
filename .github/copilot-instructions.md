# Copilot Instructions for Merge Fusion

## Project Overview

**Merge Fusion** is a casual puzzle game (Suika Game clone) built in **Unity 2022.3.62f3**. Players drop emojis into a container; identical emojis merge into the next level in an evolution chain. The game features physics-based interactions, AdMob monetization, and UI Toolkit for modern UI.

## Technology Stack

- **Engine**: Unity 2022.3.62f3 with Universal Render Pipeline (URP)
- **UI System**: UI Toolkit (UXML/USS) - modern, responsive UI framework
- **Animation**: LeanTween library for UI transitions and visual effects
- **Ads**: Google Mobile Ads SDK (AdMob) - banner, interstitial, and rewarded ads
- **Physics**: Built-in 2D physics with circular colliders
- **Input**: Cross-platform (mouse/touch)
- **Optional**: Visual Scripting package included but code-first approach preferred

## Architecture & Key Systems

### Game Flow
1. **Main Menu** → Score display, Play, Settings
2. **Game Loop** → Drop emojis, physics simulation, merge detection, score updates
3. **Game Over** → Triggered when emoji stays above "deadline" line for >3 seconds
4. **Monetization Points** → Banner (always visible), Interstitial (game over), Rewarded (earn Hammers)

### Core Mechanics to Implement

**Emoji Evolution Chain** (15 levels):
Grinning → Smile → Slightly Smiling Face → Sweat Smile → Yum → Heart Eyes → Innocent → Joy → Sleeping → Cold Face → Exploding Head → Rage → Alien → Clown Face → Skull

**Key Features**:
- Spawner: Drops emojis at top, shows next emoji preview
- Physics: Gravity, bounciness, circular colliders for all emojis
- Merge Detection: Continuous collision checking for identical adjacent emojis
- Hammer Power-up: Destroys single emoji (stack limit via ads; requires visual feedback)
- Scoring: Points awarded on merges (usually 2^level or similar progression)

## Project Structure

```
Assets/
├── Scripts/          # C# code (organize by feature: Managers, Physics, UI, etc.)
├── Scenes/           # Game, MainMenu, GameOver scenes
├── UI/               # UXML/USS files for UI Toolkit
├── Resources/        # Emoji prefabs, audio, sprites
├── Prefabs/          # Reusable emoji GameObject prefabs
└── Settings/         # Project config, audio volumes, etc.
```

**Establish folder structure** before creating scripts. Use namespaces matching folder names (e.g., `MergeFusion.Physics`, `MergeFusion.UI`).

## Code Patterns & Conventions

### Naming & Structure
- **Classes**: PascalCase, suffix with responsibility (e.g., `GameManager`, `PhysicsHandler`, `UIController`)
- **MonoBehaviours**: One per file, in `Scripts/` folder hierarchy
- **SerializeField**: Use `[SerializeField]` for inspector-configurable values (physics params, animation durations)
- **Events**: Use C# events or UnityEvents for game state changes (merge, score update, game over)

### Physics & Merge System
- **Emoji Prefab**: Each level has identical prefab with adjustable scale/size (physics auto-scales)
- **Merge Detection**: Track collisions via `OnCollisionEnter2D` or spatial hashing; merge only same-type pairs
- **Spawn Point**: Fixed spawner position at top center; prevent emoji rotation (set `angularDrag` high or use `fixedAngle`)

### UI Toolkit Workflow
- **UXML**: Define layout (document root, main panels for game/menu/gameover)
- **USS**: Style sheets for responsive sizing, colors, animations
- **Code**: Bind logic via `UQuery` selectors (e.g., `root.Q<Button>("play-btn")`) or direct C# references
- **Transitions**: Use LeanTween for screen fades/slides; not UI Toolkit animations

### Ad Integration
- **AdMob SDK**: Initialize in startup scene before game scenes load
- **Banner Ads**: Persistent at screen bottom (bottom-safe area on mobile)
- **Interstitial**: Show on game over with callback to display results
- **Rewarded**: Watch to earn Hammer; store count in `PlayerPrefs` or persistent data manager
- **Test IDs**: Use test ad unit IDs during development; switch to real IDs pre-launch

### Audio Setup
- **BGM**: Loop on main game scene via `AudioSource` component; fade in/out with LeanTween
- **SFX**: Short clips (merge, drop, gameover) via `PlayOneShot()` for non-blocking playback
- **Volume Control**: Expose settings in Settings scene; persist via `PlayerPrefs`

## Game Optimization

### Physics Performance
- **Collision Detection**: O(n²) complexity; keep active emoji count under 100
- **Object Pooling**: Pre-allocate emoji GameObjects; reuse on spawn/merge rather than Instantiate/Destroy
- **Rigidbody2D Sleep**: Enable auto-sleep on idle emojis to reduce physics calculations
- **Fixed Timestep**: Set `Time.fixedDeltaTime` to 0.02s (50 Hz) for deterministic physics
- **Layer Masks**: Use collision layers (Emoji, Container, Deadline) to skip unnecessary checks

### Memory & Asset Management
- **Emoji Prefabs**: Use single prefab per level with scale/size variation (5-15 variants max)
- **Texture Atlasing**: Batch emoji sprites into single atlas to reduce draw calls
- **Audio Pooling**: Reuse AudioSource components for SFX (merge, drop, gameover)
- **UI Caching**: Cache UI element references in `Start()`, avoid repeated `Q<>()` queries
- **GC Pressure**: Minimize heap allocations in `Update()`; pre-allocate collections in `Awake()`

### Rendering Optimization
- **Canvas Batching**: Use single Canvas for UI Toolkit; batch static elements
- **Quad Count**: Keep scene geometry simple (container + emojis = ~200 quads max)
- **Overdraw**: Avoid semi-transparent overlays; use opaque shaders where possible
- **Target Frame Rate**: Cap to 60 FPS on mobile (set in `Application.targetFrameRate = 60`)

## Build Settings

### Android Build Configuration
- **Target API Level**: 31+ (Android 12+)
- **Minimum API Level**: 24 (Android 7.0)
- **Architecture**: ARM64 (arm64-v8a); optionally include ARMv7 for legacy support
- **Scripting Backend**: IL2CPP (better performance than Mono)
- **Build System**: Gradle (latest)

### iOS Build Configuration
- **Target iOS Version**: 13.0+
- **Architecture**: ARM64 only
- **Scripting Backend**: IL2CPP
- **Bitcode**: Disable (deprecated by Apple)

### AdMob Integration
- **Test Ad Unit IDs**: Use during development to avoid policy violations
  - Banner: `ca-app-pub-xxxxxxxxxxxxxxxx/yyyyyyyyyy`
  - Interstitial: `ca-app-pub-xxxxxxxxxxxxxxxx/yyyyyyyyyy`
  - Rewarded: `ca-app-pub-xxxxxxxxxxxxxxxx/yyyyyyyyyy`
- **Production IDs**: Switch before App Store/Play Store submission
- **Initialization**: Call `MobileAds.Initialize()` in startup scene before loading game scenes
- **App ID**: Set in `ProjectSettings` or code (e.g., `AppState.LoadAd("ca-app-pub-...")`)

### Code Stripping & Size Optimization
- **Strip Engine Code**: Enable in Build Settings → Player → Other Settings
- **Managed Stripping Level**: Use "High" to remove unused code (verify no runtime errors)
- **Unity Linker Config**: Add `.link.xml` in Assets root if custom types need preservation
- **APK Size**: Target <50 MB; prioritize asset compression (PNG → WebP for sprites)

### Profiling & Performance Testing
- **Unity Profiler**: Window → Analysis → Profiler
  - Monitor CPU (Physics2D, GC Alloc), Memory, GPU usage
  - Target: <80% CPU, <50 MB memory on mid-range devices (e.g., Snapdragon 680)
- **Frame Debugger**: Window → Analysis → Frame Debugger
  - Verify batch count (target <20 batches for game scene)
  - Check for overdraw/fill rate issues
- **Device Testing**: Always test on actual hardware (Android emulator can mask issues)
  - Low-end device: Moto G7 Power or equivalent (2GB RAM)
  - Mid-range: Pixel 4a or equivalent
  - High-end: Flagship for baseline

### Build Versioning & Release
- **Version**: Set in ProjectSettings → Player → Version (e.g., 1.0.0)
- **Bundle Version Code** (Android): Increment by 1 per release (play.google.com requirement)
- **Build Number** (iOS): Match or increment separately
- **ProGuard/R8**: Enable for Android to obfuscate code (default with Gradle build system)
- **App Signing**: Configure in Build Settings → Player → Publishing Settings

### Common Build Issues
- **Missing AdMob IDs**: Results in blank ads or exceptions; always initialize before showing
- **Physics Lag on Low-End**: Reduce `fixedDeltaStep` or emoji count threshold
- **UI Flickering on Mobile**: Set Canvas → Render Mode to "Screen Space - Overlay" for UI Toolkit
- **Slow App Load**: Profile startup; defer heavy initialization to post-splash screen

## Common Development Tasks

### Debugging Physics
- Check collider size matches emoji visual size
- Use `Rigidbody2D.Constraints` to lock unwanted rotations
- Visualize colliders in Scene view (toggle Gizmos)
- Profile frame rate; emoji count scales O(n²) for collision checks

### Testing Merges
- Create test scenes with pre-placed emojis of same type nearby
- Verify merge animation and score increment
- Test edge cases: merge at container top, rapid successive merges

### Building for Mobile
- Set Build Settings target to **Android** or **iOS** (separate builds)
- Configure app signing and version numbers in ProjectSettings
- Test with AdMob test ads; enable production ads only after testing

## Project State & Known Limitations

- **No custom scripts yet**: This is a greenfield project; all systems must be implemented
- **UI Toolkit learning curve**: Requires `UXML`/`USS` knowledge; refer to [UI Toolkit docs](https://docs.unity3d.com/Manual/UIElements.html)
- **Mobile-specific bugs**: Physics and ads behave differently on actual devices; always test on hardware or emulator
- **Performance**: Limit emoji count (likely <100 active); use object pooling for spawn/merge events

## References

- **Game Design**: See `GDD.md` for full design specification
- **LeanTween**: [GitHub](https://github.com/leantween/leantween) - documentation and examples
- **Google Mobile Ads**: [Unity integration guide](https://developers.google.com/admob/unity/start)
- **UI Toolkit**: [Official Unity docs](https://docs.unity3d.com/Manual/UIElements.html)
- **2D Physics**: [Unity 2D Rigidbody reference](https://docs.unity3d.com/Manual/RB2D-Body.html)
