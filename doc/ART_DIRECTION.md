# Endura — First character pair

> **Purpose** — Guide model selection and camera tests against the approved Endura character direction.

## Established direction

Stage B begins with [Il-Mec](CHAMPIONS.md) and a [Drowned Legionary](ENEMIES.md) (#178). They once served Endura. The Crown Lords use royal heraldry, steel, blue and gold. The Drowned Legion wears the corroded remains of imperial equipment. The combat camera stays behind the player's team (#101). Use original designs, consistent materials and a shared Humanoid animation workflow. See [Game Concept §6](GAME_CONCEPT_DOCUMENT.md).

## Approved visual direction · first character sheet (#179)

Local concept image at `References/Art/Endura/Il-Mec-and-Drowned-Legionary-v01.png`. Excluded from Git (#103). This is a visual reference. It contains no mesh, skeleton or usable texture maps.

| Design cue | Il-Mec | Drowned Legionary |
|---|---|---|
| At battle distance | Broad shoulders, upright stance, tall shield, crowned helmet | Narrow shoulders, stooped stance, low infantry helmet, empty off-hand |
| Shared history | Clear three-point gold crown high on the blue mantle and shield | Same emblem, split and faded across the chest |
| Material response | Worn steel edges, brushed gold, matte wool, crimson waist cord | Pitted iron, damp fabric, salt lines and a few barnacles |
| Motion | Plants his feet, steps into a strike and recovers behind the shield | Hesitates, lunges suddenly and drags himself upright |
| Light | Warm highlights on metal, no constant glow | Restrained sea-green light in the eye sockets |

Use the front view to check equipment placement. Keep Il-Mec's shield on the left arm during the rear-view test even though the illustrated rear pose omits it. Check the sword hand and grip from both angles.

## [PROPOSAL] First model check

1. Start with one realistically proportioned armored knight. Look for an FBX or Unity prefab, a humanoid skeleton with the mesh bound to it, and textures. Prefer a removable helmet, independent sword and shield, and separate materials for cloth and metal. Record the creator, source, license and version before import.
2. Inspect the rear view before buying. The mantle must leave the shield and sword arm readable. A short weighted mantle avoids a cloth simulation dependency.
3. Use a separate test scene, with no edits to SampleScene. Import a copy into Unity. Select the model FBX, open Rig, choose Humanoid, then Apply. Open Configure to inspect bone mapping if needed. Confirm the Avatar is valid.
4. Inspect the prefab under neutral lighting. Check the base color, normal map and metallic/smoothness response with URP. Verify the armor bends at elbows and knees without visible gaps.
5. Test idle and one strike from the combat camera. Check foot contact, equipment grip, clipping, silhouette and return to the starting position. Inspect the frame at which the hit should land.
6. Only then choose a compatible infantry model or variant. Frame both characters together. At small size, the viewer should identify the commander and soldier by outline alone, then recognize the shared emblem.

## Model selection

Anton Puzanov’s free knight is the first prototype candidate (#181). Import and compatibility checks are pending. Blender is optional for the first import.

### Source comparison (#180, 2026-12-13)

Public listing review only. Neither package has been tested in Unity 6000.7.0f1. Both advertise Humanoid rigs and URP support. Both need separate animation clips.

| Candidate | What it offers | What to verify |
|---|---|---|
| [Anton Puzanov’s free knight](https://assetstore.unity.com/packages/3d/characters/humanoids/fantasy/modular-fantasy-knight-character-276754) | Modular equipment, 2K and 4K textures, shield and mace. Published for Unity 2021.3. | Test rig, shield grip and URP materials. Check how to add a sword, crowned helm, gold crest and mantle. |
| [Danylo Fursov’s modular knight](https://assetstore.unity.com/packages/3d/characters/humanoids/fantasy/modular-fantasy-character-01-knight-326834) | Listed at US$59.99 before tax. Three color regions per outfit part, patterns and dirt controls. Published for Unity 2022.3. | Check the armor silhouette and required accessories before purchase. The most detailed male variant has 107,468 triangles and no automatic lower-detail variants are supplied. |
| [Meshy image-to-3D](https://docs.meshy.ai/en/webapp/image-to-3d) | A way to explore the distinctive helmet and armor shape from an original design. | Prepare one unobstructed A-pose with empty hands and separate accessories. Inspect shoulders, elbows and hands after [rigging](https://docs.meshy.ai/en/webapp/guides/3d-model/rigging). [Free downloads](https://help.meshy.ai/en/articles/15696428-what-is-included-on-the-free-plan) are limited to untextured Meshy 6 Lite models. Check privacy and export terms before uploading. |

**First test (#181).** Start with the free knight. Use a separate scene for evaluation. Evaluate the rear silhouette, foot contact, shoulder deformation and shield clearance in idle and attack. Compare it with the approved sheet before deciding whether to invest in another model. No files have been uploaded to an external generator.
