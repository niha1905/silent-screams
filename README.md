
# 👻 Silent Screams  
### *A First-Person Psychological Horror Exploration Game*

<p align="center">
  <img src="docs/banner.png" alt="Silent Screams Banner" width="800"/>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Engine-Unity-000000?style=for-the-badge&logo=unity"/>
  <img src="https://img.shields.io/badge/Language-C%23-239120?style=for-the-badge&logo=c-sharp"/>
  <img src="https://img.shields.io/badge/Genre-Psychological%20Horror-red?style=for-the-badge"/>
  <img src="https://img.shields.io/badge/Platform-PC-blue?style=for-the-badge"/>
</p>

---

## 📖 Overview

**Silent Screams** is a narrative-driven first-person psychological horror game developed using **Unity**.

Set in the ruins of **St. Mercy Hospital**, the game explores themes of **guilt, loss, and redemption** through environmental storytelling and interactive exploration.

Players uncover the tragic past of a firefighter named **Mark** by collecting symbolic artifacts and unlocking journal entries that reveal his psychological descent.

---

## 🎮 Key Features

- 🧭 **Immersive First-Person Exploration**  
  Explore a dark, abandoned hospital environment filled with hidden secrets.

- 📜 **Narrative-Driven Gameplay**  
  Piece together the story through journal entries and environmental cues.

- 🧩 **Artifact Collection System**  
  Collect 8 unique items, each revealing a fragment of the story.

- 🧠 **Sanity Meter Mechanic**  
  Darkness and fear affect perception through visual and audio distortions.

- 🎥 **Cinematic Ending**  
  A powerful final sequence reveals the truth behind the fire.

---

## 🧠 Storyline

You enter **St. Mercy Hospital**, a place destroyed by a mysterious fire.

As you explore, you uncover the story of **Mark**, a firefighter struggling with:

- Personal loss  
- Substance abuse  
- Emotional isolation  

Each collectible artifact represents a piece of his fractured mind, leading to the final revelation:

> **“ST. MERCY FIRE CASE CLOSED – HERO’S TRUTH REVEALED”**

---

## 🧩 Artifacts & Symbolism

| Artifact      | Location          | Meaning               |
|--------------|------------------|-----------------------|
| Pill Bottle  | Hospital Room     | Addiction & Neglect   |
| Cross        | Chapel            | Lost Faith & Guilt    |
| Toy Airplane | Child’s Ward      | Innocence Lost        |
| Ring         | Locker Room       | Love & Regret         |
| Syringe      | Lab               | Downfall              |
| VHS Tape     | Security Office   | Hidden Truth          |
| Mirror       | Patient Room      | Self Reflection       |
| Journal      | Fireman’s Locker  | Final Confession      |

---

## 🏗️ Architecture

The project follows a **modular, event-driven architecture**:

```

Player Input → Player Controller → Interaction System
→ Collectible System → Journal System → Narrative Progression
→ Scene Manager → Ending System
→ Audio/Visual System

```

### Core Modules

- **Player System** – Movement, camera, flashlight  
- **Environment System** – Lighting, fog, ambience  
- **Collectible System** – Artifact detection & pickup  
- **Journal System** – Narrative progression & UI  
- **Audio-Visual System** – Cinematics & effects  
- **Data System** – Save/load & configuration  

---

## ⚙️ Tech Stack

| Category   | Technology              |
|------------|------------------------|
| Engine     | Unity 2021+ (URP)      |
| Language   | C#                     |
| UI         | TextMeshPro, Canvas    |
| Assets     | Haunted Nightmare Pack |
| Lighting   | Baked + Real-Time      |
| Cinematics | Timeline, VideoPlayer  |

---

## 📂 Project Structure

```

Silent-Screams/
│
├── Assets/
│   ├── Scripts/
│   │   ├── JournalController.cs
│   │   ├── PickupUI.cs
│   │   └── EndingSceneController.cs
│   │
│   ├── Scenes/
│   ├── Prefabs/
│   ├── Materials/
│   └── UI/
│
├── ProjectSettings/
├── Packages/
└── README.md

````

---

## 🚀 Getting Started

### Prerequisites

- Unity Hub  
- Unity Editor **2021 or later**

### Installation

```bash
git clone https://github.com/your-username/silent-screams.git
````

### Run the Project

1. Open **Unity Hub**
2. Click **Open Project**
3. Select the cloned folder
4. Load the main scene:

```
Assets/Scenes/MainScene.unity
```

5. Click ▶ **Play**

---

## 🎮 Controls

| Input         | Action      |
| ------------- | ----------- |
| W / A / S / D | Move        |
| Mouse         | Look Around |
| E             | Interact    |
| F             | Flashlight  |

---

## 🎨 Visual Design

* Hybrid lighting (**Baked + Real-Time GI**)
* Post-processing (**Bloom, Vignette, Color Grading**)
* Dynamic flickering lights for tension
* Fog-based atmospheric depth

---

## 🔊 Audio Design

* 3D spatial audio system
* Ambient horror soundscapes
* Sanity-triggered effects (heartbeat, distortion)
* Cinematic audio synchronization

---

## 📈 Results

* Strong integration of **storytelling and gameplay mechanics**
* Smooth performance via optimized lighting and colliders
* High player immersion through psychological elements

---

## 🔮 Future Improvements

* 🤖 AI-driven narrative events
* 🎙️ Voice-based journal narration
* 🥽 VR support
* 📱 Mobile compatibility

---

## 🙏 Acknowledgment

We thank the **Department of Computer Science and Engineering, SRM Institute of Science and Technology** for their support and guidance throughout this project.

---

## 📜 License

This project is developed for **academic and educational purposes**.

---

## ⭐ Support

If you like this project:

* ⭐ Star the repository
* 🍴 Fork and contribute
* 🧠 Share feedback

tell me 👍
```
