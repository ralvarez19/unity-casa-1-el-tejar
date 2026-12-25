# Casa 1 · Unity 6 URP (Google Antigravity)

Contexto local para trabajar dentro de `C:\AI\blender\blender-skills\unity-casa-1` (Unity `6000.3.31f1`, URP; repo `https://github.com/ralvarez19/unity-casa-1-el-tejar.git`, rama `main`). Los archivos fuente arquitectónicos (`casa 1/`) y de Blender (`Modelo_casa_1/`) viven en el directorio padre (`..`).

## Arquitectura clave

- **Escena:** `Assets/Scenes/Casa1Showcase.unity`.
- **Modelo y materiales:** `Assets/Models/Casa1.fbx` (UVs métricas en metros, `Casa1` en `(-4.5, 0, -4.5)` rotación `(-90, 180, 0)`), `Assets/Textures/` (52 PNG albedo/normal), `Assets/Materials/`, `Assets/Lighting/` (`Exterior_Probe.exr`, `Interior_Probe.exr`, `Picnic_Probe.exr`).
- **Código (`Assets/Scripts/`):** `Casa1Config.cs`, `Casa1AppController.cs`, `Casa1Palette.cs`, `Casa1CameraRig.cs`, `Casa1SolarSystem.cs`, `Casa1ModelController.cs`, `Casa1MepBuilder.cs`, `Casa1TourDirector.cs`, `Casa1HudController.cs`.
- **Automatización (`AgentScripts/`):** `Casa1AssetSetup.Run` (reimporta normal maps y actualiza materiales URP/Lit), `SetupScene.BuildAll` (arma escena, luces, volumen y hornea probes), `ScorecardProbe` (`CheckBaseline`, `CheckPlayState`, presets de captura).

## Flujo en Antigravity (`unity-cli` y `unity-pipeline`)

1. **Nunca crees `.md` ni archivos temporales dentro de `Assets/`**.
2. Tras cambiar geometría en `C:\Users\Marcelo\.gemini\antigravity\brain\870fdb5d-b5b6-492c-9b8c-b5feac984b87\scratch\export_casa1_fbx.py` (con todos los parches antes de `exec`), reexporta con Blender 5.2 y corre en el Editor `Casa1AssetSetup.Run` → `SetupScene.BuildAll`.
3. Mantén intactos: antepecho frontal `≤ 0,20 m`, `ShowCommercialPrices = false`, porcelanato frontal, lateral negro, pérgola de terraza, área picnic/BBQ trasera y árboles `A1/A2` en `(9.6, 14.6)` / `(10.9, 17.2)`.
4. **Regla PowerShell 5.1:** escapa comillas internas en JSON (`\"`) al llamar `unity command` o usa `--file` en `script eval`.
5. **Compilación y vista previa:** `StandaloneWindows64` (`Builds\Windows\Casa1Simulador.exe`) compila con Editor abierto; para `Builds\WebGL` (`Assets\Settings\Build Profiles\WebGL.asset`) **cierra primero el Editor** (`unity close C:\AI\blender\blender-skills\unity-casa-1`). Para probar WebGL en `http://localhost:8080/`, usa `unity build run` y verifica con el subagente `browser` (`Model: "flash"`).
