# Unity preview assets

> Purpose — Explain which parts of the three previews Git saves and how to restore a working local project.

## What travels with Git

- `Assets/Scenes/characterPreview.unity` shows Il-Mec independently.
- `Assets/LegionaryLocal/DrownedLegionary.unity` isolates the enemy.
- `Assets/LegionaryLocal/BattlePreview.unity` joins both actors to the combat simulation.
- `Assets/_Game` holds the combat code, Il-Mec clips and controllers, materials and original arena pieces.
- `Assets/LegionaryLocal` also contains the tracked preview scripts, editor builders, Legionary controller, shared VFX shader and material settings. The scene builders depend on these paths.

A scene records the object hierarchy, placements and component settings. It references separate models, clips and textures by the IDs in their Unity metadata. A Git checkout alone cannot display the full preview.

## Restoring a workstation

1. Close Unity. Use a private backup of the authorized local dependencies below. Keep their exact paths under `Game/Assets` and their original `.meta` files, including folder metadata for excluded directories.
2. Restore only the excluded files. Keep tracked scenes, scripts and settings from Git.
3. Open `Game` with the editor version in `ProjectSettings/ProjectVersion.txt`. Check the Console and each preview for missing meshes, materials and animation references. Test BattlePreview in Play mode.
4. If a reference is missing, compare the restored metadata GUID with the scene or controller reference. Reimporting a pack on its own may assign different IDs.

| Local dependency under Assets | Used for |
|---|---|
| `Fantasy knight/`, `_Game/Animations/IlMec/IlMecRig.fbx` | Knight package and rig |
| `_Game/Materials/IlMec/Endura/{ArmorEndura,ShieldEndura}.png` | Maps derived from knight textures |
| `skeleton/`, `LegionaryLocal/Characters/DrownedLegionary/Rig.prefab` | Enemy mesh, textures and rig |
| `LegionaryLocal/Characters/DrownedLegionary/Textures/` | Local maps generated from the enemy textures |
| `LegionaryLocal/Shared/Animations/WeaponShieldRig/` | Imported enemy animation clips |
| `LegionaryLocal/Shared/VFX/Textures/` | Effect masks and trail textures |

## Hydra environment

Open `Assets/_Game/Scenes/HydraBattlePreview.unity` for the environment alone. Restore the local `Assets/External/Hydra/` tree with its original metadata from the supplied Hydra collection's `Unity/Assets/` folder. Omit `Hidden_*.shader` placeholders and their sidecars. Keep the shader reference binaries and project settings outside Unity. No external files belong in Git.

The original URP shaders and material bindings are under `Assets/_Game/Environments/Hydra/`. The saved preview references external meshes and textures by GUID. The editor menu **Oath → Environment → Create Hydra layout** is only for rebuilding an absent scene from the local source. It refuses to overwrite the saved preview.

## Adding assets

Keep new third-party imports in `Assets/External/` when compatible with the package. Keep original reusable work in `Assets/_Game/`. Review `git status --short --untracked-files=all` before staging. Always pair authored assets with their metadata. The inspection folder stays outside Unity and Git.
