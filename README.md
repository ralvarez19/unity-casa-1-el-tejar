# Simulador 3D Casa 1 · Unity 6 URP

Proyecto **Unity `6000.3.31f1` (URP)** para la visualización interactiva fotorrealista de **Casa 1 (El Tejar, Ibarra, Ecuador)** en Windows 64-bit y WebGL.

- **Repositorio GitHub:** `https://github.com/ralvarez19/unity-casa-1-el-tejar.git` (`main`)

## Escena y estructura principal

- **Escena:** `Assets/Scenes/Casa1Showcase.unity`
- **Modelo Blender FBX:** `Assets/Models/Casa1.fbx` (generado desde `..\Modelo_casa_1\revision_20261222\video\casa1.py` mediante `C:\Users\Marcelo\.gemini\antigravity\brain\870fdb5d-b5b6-492c-9b8c-b5feac984b87\scratch\export_casa1_fbx.py`)
- **Texturas y materiales PBR:** `Assets/Textures/` (52 texturas) y `Assets/Materials/` (porcelanato gris frontal, fachada lateral negra, aluminio negro, cuarzo, microcemento, porcelanato, nogal, grava, césped, vidrio, cielo)
- **Scripts runtime (`Assets/Scripts/`):**
  - `Core/Casa1Config.cs`, `Core/Casa1AppController.cs`, `Core/Casa1Palette.cs`
  - `Camera/Casa1CameraRig.cs`
  - `Lighting/Casa1SolarSystem.cs`
  - `Systems/Casa1ModelController.cs`, `Systems/Casa1MepBuilder.cs`, `Systems/Casa1TourDirector.cs`
  - `UI/Casa1HudController.cs` + `Assets/UI/Casa1HUD.uxml` / `Casa1HUD.uss` / `Casa1Theme.tss`
- **Render URP y volumen:** `Assets/Settings/PC_RPAsset.asset`, `PC_Renderer.asset`, `Mobile_RPAsset.asset`, `Mobile_Renderer.asset`, `Casa1VolumeProfile.asset`, `Build Profiles/WebGL.asset`
- **Automatización Editor:** `AgentScripts/Casa1AssetSetup.cs` (`Casa1AssetSetup.Run`), `AgentScripts/SetupScene.cs` (`SetupScene.BuildAll`), `AgentScripts/ScorecardProbe.cs`
- **Compilados:** `Builds/Windows/Casa1Simulador.exe` (`StandaloneWindows64`) y `Builds/WebGL/` (`WebGL`)

## Reconstrucción y compilación por CLI

```powershell
$unity = 'C:\Users\Marcelo\AppData\Local\Unity\bin\unity.exe'
$proj  = 'C:\AI\blender\blender-skills\unity-casa-1'

# 1. Reexportar FBX desde Blender (si cambió geometría)
& 'C:\Program Files\Blender Foundation\Blender 5.2\blender.exe' -b --factory-startup -P 'C:\Users\Marcelo\.gemini\antigravity\brain\870fdb5d-b5b6-492c-9b8c-b5feac984b87\scratch\export_casa1_fbx.py'

# 2. En Editor: ejecutar Casa1AssetSetup.Run y SetupScene.BuildAll
# 3. Compilar Windows (con Editor abierto)
& $unity build $proj --target StandaloneWindows64 --output 'Builds\Windows\Casa1Simulador.exe'

# 4. Compilar WebGL (cerrar Editor primero)
& $unity close $proj
& $unity build $proj --profile 'Assets\Settings\Build Profiles\WebGL.asset' --output 'Builds\WebGL'
```
