# Midle

## Project Overview
Unity 6 project (6000.2.12f1) - StandaloneWindows64

## Coding standards
- Don't create namespaces
- Don't use var
- Use ImportantTypes.cs file for small classes, structs and enums shared
- Don't omit brackets for statements that use 1 line only. Except for getters and setters.
- Keep small classes used by another class inside the bigger class
- Start private field name with underscore
- Start public field name with bigger case
- Variable names that are named after their type should contain the whole type, not just a part

## Game Design Document
See [.claude/GDD.md](.claude/GDD.md) for the full game design document.

## Key Files
- `Assets/Scenes/SampleScene.unity` - Main scene

## Folder Structure
- `.claude/` - Project documentation and GDD
- `Assets/_Midle` - Everything made by us stays here.
- `Assets/_Midle/Code` - classes
- `Assets/_Midle/Data` - Static data eg. scriptable objects
- `Assets/_Midle/Materials`
- `Assets/_Midle/Prefabs` - Gameplay Prefabs
- `Assets/_Midle/UI` - UI prefabs and UI textures, each folder by ui context eg. inventory, refinement

