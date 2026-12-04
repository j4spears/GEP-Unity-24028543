# Stylized Medieval Sword - Free

Otherworld Forge Studio | Version 1.0.0

## Use
Import the package into Unity 6000.4.10f1 with the Built-in Render Pipeline. Open Scenes/Showcase.unity, or drag Prefabs/MedievalSword.prefab into a scene. Parent the prefab to a hand attachment and adjust the attachment transform for your character. The grip pivot is at the prefab origin. The blade points along +Y, its broad face toward +Z, and its width follows X. One Unity unit represents one meter; the sword is approximately 1.34 meters long.

## Contents
- One sword with three LOD meshes: High 3,962 triangles; Medium 2,574; Low 1,584.
- One material with a 2048 x 2048 BaseColor texture, mipmaps enabled.
- LODGroup configured at screen-relative heights 0.60, 0.25 and 0.06.
- A simplified bounding-box collider. Adjust or replace it for precise combat hit detection.
- A demonstration scene, with camera and light.

The package does not include animation, a character rig, combat scripts, or Normal/Metallic/AO maps. URP and HDRP are not supported. The material uses the Built-in Standard shader.

## Creation and changes
The original model and color texture were generated using Tripo AI. The guard geometry was retained. The blade was rebuilt from cross-sections of the original silhouette, and damaged grip/pommel topology was rebuilt in Blender. Existing colors were transferred to a new UV atlas. Small blade notches, grip relief and some shading differ from the original generated model. LOD meshes were regenerated from the repaired geometry.

## Support and license
Use the support contact on the Otherworld Forge Studio publisher profile. Include your Unity version, render pipeline and reproduction steps when reporting an issue. For copies obtained from the Unity Asset Store, the applicable Asset Store EULA governs use. This README imposes no additional usage restriction.
