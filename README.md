# Undergod

**A solo-developed 2D action roguelike made with Unity.** Fight through large enemy hordes, level up, build combinations from upgrade cards, and face powerful bosses.

[Steam page, trailer, and screenshots](https://store.steampowered.com/app/2682600/)

## Portfolio overview

Undergod is a released game developed primarily by one person. Its combat is designed around dense encounters, with around 5,000 enemies on screen in typical high-intensity gameplay. The enemy simulation is configured with capacity for up to 10,000 enemies.

The project includes 418 C# scripts under `Assets/Scripts` (about 26,600 physical lines). Its content includes 159 serialized assets in the cards directory and 25 skill-related prefab files. These are raw file counts; the prefab total includes effects, summons, and variants.

## Technical highlights

- **Enemy simulation:** Unity Jobs and `NativeArray` data for parallel movement, separation, hit processing, and transform updates.
- **Burst:** Burst-compiled jobs for selected simulation stages.
- **Spatial partitioning:** a spatial grid used by the enemy simulation.
- **Object pooling:** reusable pools for enemies, projectiles, audio, damage popups, and combat effects.
- **Data-driven upgrades:** cards are authored as `ScriptableObject` assets with activation, prerequisites, rarity, and upgrade data.
- **2D gameplay:** combat and interactions use Unity's 2D physics, with bosses, player skills, and upgrade choices.

The simulation uses a data-oriented approach inspired by ECS patterns; it does not use Unity Entities/DOTS ECS.

## Built with

- Unity **2021.3.21f1**
- C#
- Unity Jobs, Burst, Collections, and Mathematics
- Universal Render Pipeline (URP)
- Steamworks.NET

## Open the project

1. Clone the repository, including its Git LFS files: `git clone https://github.com/<your-account>/undergod-unity.git`
2. Open the project folder in Unity Hub using Unity **2021.3.21f1**.
3. Let Unity resolve packages from `Packages/manifest.json` and import the assets.

Git LFS is required for two source files larger than GitHub's regular 100 MB file limit. Install Git LFS before cloning so those assets are downloaded correctly.

## Credits and authorship

- Game design, programming, integration, and project direction: solo-developed.
- The developer reports that roughly 5% of the code was written with AI assistance.
- Visual assets were created by an artist and edited/integrated by the developer.
- Audio was sourced externally and edited by the developer; it was not originally composed or recorded by the developer.

See the [Steam page](https://store.steampowered.com/app/2682600/) for the playable release, trailer, and screenshots.
