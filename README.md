# BanhBall

A simple 2D shooting game made in Unity. Drag back, release, and shoot the ball into the hole. Finish each hole in as few shots as you can.

Visual sample (playable in the browser): https://claude.ai/artifact/QCu9ogES53ZBpVofwQ7C7R

## How to play

1. Press anywhere on the table and drag **back**, away from where you want the ball to go.
2. Release. The ball shoots the opposite way of the drag. A longer drag gives more power.
3. The ball rolls, bounces off walls and slows down.
4. Roll the ball into the hole to win. If the ball is too fast, it skips over the hole.
5. Your shots are compared to **par** (the target number of shots): Hole in one, Eagle, Birdie, Par, Bogey...

The course has 3 holes:

| Hole | Layout | Par |
|---|---|---|
| 1 | Straight shot | 2 |
| 2 | One wall between ball and hole | 3 |
| 3 | Gap in a wall, then one more wall | 3 |

## Tech

- Unity **6000.3.8f1** (Unity 6.3 LTS), 2D, Universal Render Pipeline (URP)
- Input System package (`com.unity.inputsystem`) for mouse and touch
- 2D Physics: `Rigidbody2D`, `CircleCollider2D`, `PhysicsMaterial2D`

## Plan

Each step is a GitHub issue. Work on them roughly in this order.

| # | Issue | Area |
|---|---|---|
| [#1](https://github.com/Reedsaltty/BanhBall/issues/1) | Project setup: scene, folders, camera | Setup |
| [#2](https://github.com/Reedsaltty/BanhBall/issues/2) | Ball physics: Rigidbody2D, damping, bounce | Gameplay |
| [#3](https://github.com/Reedsaltty/BanhBall/issues/3) | Drag-to-shoot input | Gameplay |
| [#4](https://github.com/Reedsaltty/BanhBall/issues/4) | Aim line and power meter | Gameplay / UI |
| [#5](https://github.com/Reedsaltty/BanhBall/issues/5) | Hole / goal: sink the ball and win | Gameplay |
| [#6](https://github.com/Reedsaltty/BanhBall/issues/6) | Table walls and 3 hole layouts | Levels |
| [#7](https://github.com/Reedsaltty/BanhBall/issues/7) | Game manager and HUD: shots, par, score, next hole | UI |
| [#8](https://github.com/Reedsaltty/BanhBall/issues/8) | Art, sound and polish | Art |
| [#9](https://github.com/Reedsaltty/BanhBall/issues/9) | Build and release | Release |

## Team split (4 people, 2 days)

Work is split by system, not by issue order. Each person owns their own prefabs and scripts. Only P1 edits the real game scenes, so nobody fights over a scene file.

| Person | Role | Issues | Owns (only they edit these) |
|---|---|---|---|
| **P1** | Lead / Levels | #1, #6, #9, reviews and merges PRs | `Scenes/Hole1-3.unity`, `Wall` prefab, `HoleData`, `Physics/Bouncy` |
| **P2** | Ball & Input | #2, #3 | `Ball` prefab, `BallController.cs`, `ShotInput.cs` |
| **P3** | Hole & Aim | #5, #4 | `Hole` prefab, `Hole.cs`, `AimLine.cs`, power meter |
| **P4** | UI & Art | #7, #8 | `GameManager.cs`, HUD / Win panel prefabs, `Sprites/`, `Audio/` |

### Schedule

| When | P1 | P2 | P3 | P4 |
|---|---|---|---|---|
| Day 1, first hour | #1 setup, merge to `main` | Wait, then pull `main` | Wait, then pull `main` | Wait, then pull `main` |
| Day 1, rest | Bouncy material, walls, Hole 1 layout | #2 ball physics, then #3 input | #5 hole sink | #7 HUD + GameManager |
| Day 2, morning | Hole 2 and 3 layouts, place all prefabs in scenes | Fix bugs, tune power and damping | #4 aim line + power meter | Win panel, score names, next / restart |
| Day 2, afternoon | #9 build, final test | Help test | Help test | #8 sprites + sounds |

### Shared names (agree on day 1, before coding)

P3 and P4 depend on P2's scripts. Fix these names first, so everyone can work in parallel with stubs:

```csharp
// BallController (P2)
public Rigidbody2D Body { get; }
public bool IsStopped { get; }
public void ResetTo(Vector2 pos);

// ShotInput (P2)
public event Action<Vector2, float> OnAim;   // direction, power 0..1 (P3 aim line uses it)
public event Action OnAimEnd;
public event Action OnShot;                   // P4 counts shots

// Hole (P3)
public event Action OnHoleComplete;           // P4 shows the win panel
```

### Team rules

- Everyone tests in their own scene: `Assets/Scenes/Dev/P2.unity`, and so on. Only P1 edits `Hole1-3.unity`.
- One branch per issue. Small PRs, merged often.
- P1 merges PRs. Everyone pulls `main` at least twice a day.
- If two people need the same file, agree in the issue comments who edits it first.

Planned project layout:

```
Assets/
├── Data/        # HoleData ScriptableObjects (ball start, hole position, par)
├── Physics/     # PhysicsMaterial2D (Bouncy)
├── Prefabs/     # Ball, Hole, Wall
├── Scenes/      # Hole1, Hole2, Hole3 (or one scene + HoleData)
├── Scripts/     # BallController, ShotInput, AimLine, Hole, GameManager
└── Sprites/
```

## Open the project

1. Install **Unity 6000.3.8f1** with Unity Hub.
2. Clone the repo (see below).
3. In Unity Hub, click **Add → Add project from disk** and select the `BanhBall` folder.
4. Open the project. The first import takes a few minutes, because `Library/` is not in git and Unity rebuilds it.
5. Open `Assets/Scenes/` and press Play.

## Git workflow

`main` always holds a version that opens and plays. Nobody pushes straight to `main`. Every change goes through a branch and a pull request (PR).

### 1. Clone (first time only)

```bash
git clone https://github.com/Reedsaltty/BanhBall.git
cd BanhBall
```

### 2. Start from an up-to-date main

```bash
git checkout main
git pull origin main
```

### 3. Create a branch for one issue

Name it `<type>/<issue-number>-<short-name>`. Types: `feature`, `fix`, `docs`, `art`.

```bash
git checkout -b feature/3-drag-to-shoot
```

### 4. Work, then commit

Save the scene and the project in Unity first (**File → Save** and **File → Save Project**), so `.unity` and `.meta` files are written.

```bash
git status                 # check what changed
git add Assets ProjectSettings Packages
git commit -m "Add drag-to-shoot input (#3)"
```

Always commit the `.meta` file together with its asset. A missing `.meta` file breaks references for everyone else.

### 5. Push the branch

```bash
git push -u origin feature/3-drag-to-shoot
```

After the first push, `git push` is enough.

### 6. Open a pull request

On GitHub: open the repo, click **Compare & pull request** on the yellow banner, then:

- Base: `main`, compare: your branch
- Title: what the PR does, for example `Drag-to-shoot input`
- Description: what changed, how to test it, and `Closes #3` (this closes the issue when the PR merges)

Or from the terminal with the GitHub CLI:

```bash
gh pr create --base main --title "Drag-to-shoot input" --body "Closes #3"
```

### 7. Review and merge

- A teammate pulls the branch, opens it in Unity, and tests it:
  ```bash
  git fetch origin
  git checkout feature/3-drag-to-shoot
  ```
- If it works, approve and click **Squash and merge** on GitHub.
- Delete the branch after merging.

### 8. Update your local main

```bash
git checkout main
git pull origin main
git branch -d feature/3-drag-to-shoot
```

### Unity tips for teams

- Two people should not edit the same scene at the same time. Scene merges are painful. Say in the issue which scene you are working on.
- Build new things as **prefabs**. Two people can change different prefabs without conflicts.
- `Library/`, `Temp/`, `Logs/`, `UserSettings/` are ignored by `.gitignore`. Never commit them.
- Pull `main` into your branch often to keep it close to `main`:
  ```bash
  git fetch origin
  git merge origin/main
  ```
