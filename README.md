# DESIRE DESTINATION

A 2D game developed in Unity by [Jithin S](https://www.linkedin.com/in/jithin-s-294b08401/).

## Project contents

- `Assets/` contains the Unity scenes, scripts, prefabs, art, audio, UI and their original metadata.
- `Packages/` contains the Unity package manifest and lock file.
- `ProjectSettings/` contains the editor and project configuration.

The main scenes are in `Assets/Scenes/`. Open the project with Unity 6000.0.47f1 using Unity Hub, allow package import to finish, then open `Assets/Scenes/MAIN MENU.unity`. The enabled build scenes are listed in `ProjectSettings/EditorBuildSettings.asset`.

## Gameplay systems

The C# scripts cover player movement and combat, enemies and bosses, health and shields, portals, scene transitions, story and menu controls, and local SQLite saves.

## Licensing and credits

The MIT license in `LICENSE` applies to the original game scripts. Third-party art, audio, fonts, plugins and other packages retain their respective licenses and credits. Review the notices and readme files included with each asset pack before reusing or redistributing those files. See `THIRD_PARTY_NOTICES.md`.

## Security

Local accounts use salted PBKDF2-SHA256 password hashes. Existing plaintext accounts are upgraded after a successful login. Old database backups may still contain plaintext passwords. This local prototype has not been audited for production authentication. Unity cloud project identifiers have been cleared from the shared project settings.

## Local files

Unity recreates `Library/`, `Temp/`, logs and generated IDE files. These machine-specific files and old project backups are excluded. No standalone build is included.

Some assets were sourced from the Unity Asset Store as free assets. Their publishers retain their rights, and the applicable Unity Asset Store terms and individual licenses apply.
