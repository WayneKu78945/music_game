[Uploading music_game_README.md…]()
# Music Game | Unity 2D Rhythm Game

A work-in-progress 2D rhythm game built with **Unity** and **C#**. The project combines four-direction zone selection, keyboard-based note hitting, configurable beat charts, and audio-synchronized note movement.

Its main technical focus is precise rhythm timing using Unity's **DSP audio clock**, rather than relying on frame-by-frame accumulation for song synchronization.

## Features

- Four directional hit zones: Up, Down, Left, and Right.
- Three hit keys per zone: A, S, and D.
- Directional zone selection using the arrow keys.
- Per-note hit times and independently configurable movement speeds.
- DSP-synchronized audio playback and note positioning.
- Automatic note spawning based on travel distance and speed.
- Perfect, Good, and Bad timing judgments, with automatic missed-note removal.
- Inspector-based beat chart authoring using serializable note data.
- Reusable note prefabs and modular C# gameplay components.

## Controls

| Input | Action |
| --- | --- |
| Up arrow | Select the upper zone |
| Down arrow | Select the lower zone |
| Left arrow | Select the left zone |
| Right arrow | Select the right zone |
| A / S / D | Hit the corresponding lane in the currently selected zone |

Select a direction with an arrow key, then press the matching hit key as a note reaches its hit zone.

## Timing System

### 1. Audio Synchronization

`MusicManager` schedules music playback with `AudioSource.PlayScheduled()` and uses `AudioSettings.dspTime` as the authoritative clock.

```text
SongTime = CurrentDSPTime - ScheduledStartTime
```

This keeps the song timeline independent of accumulated rendering-frame time.

### 2. Note Spawning

Each note has its own target hit time and movement speed. The spawner calculates when the note must appear:

```text
SpawnTime = HitTime - DistanceToHitZone / NoteSpeed
```

Notes are sorted by their calculated spawn times, allowing notes with different speeds to spawn in the correct order and reach their targets at their scheduled hit times.

### 3. Note Positioning

The position of each note is calculated directly from the current song time:

```text
Position = TargetPosition + Direction × Speed × (SongTime - HitTime)
```

This approach avoids gradual position drift caused by accumulating frame-to-frame movement.

### 4. Hit Judgment

The timing error is the absolute difference between the current song time and the note's target hit time.

| Judgment | Timing condition |
| --- | --- |
| Perfect | Absolute timing error < 60 ms |
| Good | Absolute timing error ≥ 60 ms and < 180 ms |
| Bad | A hit attempt outside the Good window |
| Miss | Note is at least 200 ms late without a successful hit attempt |

Each hit zone maintains a list of notes sorted by hit time and judges the earliest pending note. Input is accepted only in the currently selected directional zone. Judgment results are currently printed to the Unity Console.

## Gameplay Architecture

| Script | Responsibility |
| --- | --- |
| `MusicManager.cs` | Schedules audio playback and exposes DSP-based SongTime. |
| `NoteData.cs` | Serializable chart entry containing hit time and speed. |
| `NoteSpawner.cs` | Calculates spawn times, instantiates note prefabs, and registers notes with hit zones. |
| `Note.cs` | Calculates synchronized note positions and supports four movement directions. |
| `HitZone.cs` | Handles keyboard input, hit timing, note ordering, and judgment. |
| `ZoneSelectorController.cs` | Defines the ZoneSelector component for switching between directional zones. |

## Beat Chart Design

Each spawner exposes a `NoteData[] chart` array in the Unity Inspector, enabling independent chart configuration for each lane.

Every chart entry contains:

- `hitTime`: target note-hit time in seconds relative to the song start.
- `speed`: note movement speed in Unity world units per second.

The spawner derives the required travel time automatically. This allows charts to contain notes with varying speeds without hard-coding individual spawn delays.

The current chart editor is based on editable Inspector arrays rather than a standalone graphical timeline editor.

## Getting Started

### Requirements

- Unity Hub.
- Unity Editor **6000.7.1f1**, as specified in `ProjectSettings/ProjectVersion.txt`.
- Unity Input System package (included in the project configuration).

### Open the project

```bash
git clone https://github.com/WayneKu78945/music_game.git
```

1. Open Unity Hub and add the cloned `music_game` project directory.
2. Use the Unity Editor version recorded in the project settings.
3. Allow Unity to import the project assets and restore its packages.
4. Open `Assets/Scenes/SampleScene.unity`.
5. Enter Play Mode to test the rhythm gameplay.

For your own charts, assign an authorized audio clip to the MusicManager's AudioSource, then configure the note spawners and hit zones in the scene.

## Project Structure

```text
music_game/
├── Assets/
│   ├── Scenes/
│   │   └── SampleScene.unity
│   ├── Prefabs/
│   │   └── Note.prefab
│   ├── MusicManager.cs
│   ├── NoteData.cs
│   ├── NoteSpawner.cs
│   ├── Note.cs
│   ├── HitZone.cs
│   └── ZoneSelectorController.cs
├── Packages/
└── ProjectSettings/
```

## Technology Stack

- Unity 6 / Universal Render Pipeline (2D)
- C#
- Unity Input System
- Rigidbody2D and reusable prefabs
- Unity DSP audio scheduling
- Data-driven chart authoring
- Timing-based gameplay logic

## Current Status

The project is an early rhythm-game prototype focused on gameplay mechanics and song synchronization. Judgment is currently reported through Console messages; a complete score/combo UI and a standalone timeline-based chart editor are not implemented.

The current spawner waits until the song starts before creating notes, so charts should account for travel time when scheduling very early notes. Also verify the ZoneSelector component binding in Unity: the file is named `ZoneSelectorController.cs` while its class is named `ZoneSelector`, which may require matching the file and component names and reconnecting scene references.
