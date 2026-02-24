External Resources
Terrain Textures Pack (Required After Cloning)

Unity Asset Store:
https://assetstore.unity.com/packages/2d/textures-materials/floors/terrain-textures-pack-free-139542 

This package must be downloaded and imported after cloning the repository for terrain textures to display properly.

Mesh Assets:

Some 3D meshes were generated using Meshy AI and imported into Unity.
as well as one particle prefab that was used just for more cool looking particle systems but 2 other separate particle systems were made. 
Particle Systems

1. Constant Environmental Particle System

This particle system remains active throughout the scene and provides environmental atmosphere. these are some "fireflies" 

It was created manually using Unity’s Particle System component and configured with emission, shape, and lifetime modules.

2. Interactive Fire Particle System

This fire particle system activates when the player enters a trigger zone.
How It Works
A Collider (set as Is Trigger) is attached to the fire object. A custom script (FireProximityTrigger.cs) controls the interaction. 

when the player enters the trigger:
The fire particle system plays.
An ignition sound plays.
A looping fire sound begins.

When the player exits the trigger:
The particle system stops.
The looping sound stops.

This behavior is implemented using:
OnTriggerEnter(Collider other)
OnTriggerExit(Collider other)
Tag comparison (CompareTag("Player"))

The fire is only activated if the object entering the trigger is tagged as Player.