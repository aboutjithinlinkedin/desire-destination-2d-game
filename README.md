# DESIRE DESTINATION

A 2D Unity game project by [Jithin S](https://www.linkedin.com/in/jithin-s-294b08401/). This repository shares the gameplay and supporting C# scripts from the project.

## Systems represented

- Player movement, jumping and combat
- Enemy behavior, boss encounters and health UI
- Portals, scene transitions and checkpoints
- Menu, story and audio controls
- Prototype local SQLite save and account functionality

## Project layout

- `Assets/Scripts/` contains the source scripts.
- `Packages/manifest.json` records the original Unity package dependencies.
- `ProjectSettings/ProjectVersion.txt` records the Unity editor version (6000.0.47f1).

## Using the source

Open a Unity 6 project and add the scripts and required packages. The original scenes, prefabs, art, audio and other assets are not included. Some scripts require scene references and components to be configured in the Unity Inspector. This source snapshot is not a complete, runnable game project.

The original project uses Unity UI, TextMesh Pro, Cinemachine and Mono.Data.Sqlite. SQLite availability depends on the target platform. The scripts use legacy Input APIs as well as packages listed in the manifest. Configure the Unity input backend accordingly.

## Security note

The prototype account system stores passwords as plain text in a local SQLite database. Do not use it for real accounts without replacing it with a secure authentication design.

## Assets and licensing

The original project contains third-party art, audio, fonts and other assets. These are excluded from this repository. Obtain any required assets from their original publishers under the applicable licenses. Unity Asset Store assets generally cannot be redistributed as standalone source files.

The MIT license applies to the original scripts shared here. Third-party packages and assets retain their respective licenses.

## Contributions

Issues and pull requests concerning the shared scripts are welcome.

