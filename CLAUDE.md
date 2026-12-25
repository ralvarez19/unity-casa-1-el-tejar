# Casa 1 · Unity 6 URP (Claude Code)

Contexto local para trabajar dentro de `C:\AI\blender\blender-skills\unity-casa-1` (Unity `6000.3.31f1`, URP; repo `https://github.com/ralvarez19/unity-casa-1-el-tejar.git`, rama `main`). Los planos, referencias `casa 1/acabados/` y el script base de Blender (`Modelo_casa_1/`) están en la carpeta padre (`..`).

## Arquitectura

- **Escena principal:** `Assets/Scenes/Casa1Showcase.unity`.
- **Modelo y PBR:** `Assets/Models/Casa1.fbx`, 52 texturas en `Assets/Textures/` y materiales URP/Lit en `Assets/Materials/`.
- **Scripts runtime (`Assets/Scripts/`):** `Core/` (`Casa1Config.cs`, `Casa1AppController.cs`, `Casa1Palette.cs`), `Camera/Casa1CameraRig.cs`, `Lighting/Casa1SolarSystem.cs`, `Systems/` (`Casa1ModelController.cs`, `Casa1MepBuilder.cs`, `Casa1TourDirector.cs`), `UI/Casa1HudController.cs`.
- **HUD UI Toolkit:** `Assets/UI/Casa1HUD.uxml`, `Casa1HUD.uss`, `Casa1Theme.tss` (6 pestañas + cámaras `Patio / Picnic` y `Terraza`).
- **Calidad URP:** `Assets/Settings/PC_RPAsset.asset` + `PC_Renderer.asset` (Desktop), `Mobile_RPAsset.asset` + `Mobile_Renderer.asset` (WebGL/Mobile), `Casa1VolumeProfile.asset` y `Build Profiles/WebGL.asset`.
- **Scripts de setup y diagnóstico (fuera de `Assets/`):** `AgentScripts/Casa1AssetSetup.cs` (`Casa1AssetSetup.Run`), `AgentScripts/SetupScene.cs` (`SetupScene.BuildAll`), `AgentScripts/ScorecardProbe.cs`.

## Reglas obligatorias

1. **Nunca crees archivos `.md` ni notas dentro de `Assets/`** (Unity les generaría `.meta` y los importaría).
2. **Parches Blender → FBX:** `export_casa1_fbx.py` (en `C:\Users\Marcelo\.gemini\antigravity\brain\870fdb5d-b5b6-492c-9b8c-b5feac984b87\scratch\export_casa1_fbx.py`) debe aplicar todos los `src.replace(...)` sobre `casa1.py` **antes** de `exec(compile(src, ...))`. No edites `casa1.py` directamente salvo petición expresa.
3. **Arquitectura y datos:** Mantener jardinera frontal de terraza `≤ 0,20 m`, `ShowCommercialPrices = false` y `Telefono = ""` en `Casa1Config.cs`. Preservar acabados vigentes (porcelanato frontal, lateral derecho negro, pérgola de terraza, área picnic/BBQ y árboles traseros en `(9.6, 14.6)` / `(10.9, 17.2)`).
4. **Builds:** Compila `StandaloneWindows64` con el Editor abierto; **cierra el Editor (`unity close`) antes de compilar el perfil `Assets\Settings\Build Profiles\WebGL.asset`**.
5. **Git:** No hagas `git push` sin confirmación explícita ni agregues `Library/`, `Temp/`, `AgentScripts/`, `Assets/Captures/`, `Screenshots/` ni `Builds/`.
