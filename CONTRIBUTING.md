# Contributing to BanhBall

How the team works: the plan, who owns what, the git workflow, and which files to commit so we avoid merge conflicts.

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
| **P1** | Lead / Levels | #1, #6, #9, reviews and merges PRs | `Scenes/Hole1-3.unity`, `Wall` prefab, `HoleData`, `Physics/Bouncy`, `ProjectSettings/`, `Packages/` |
| **P2** | Ball & Input | #2, #3 | `Ball` prefab, `BallController.cs`, `ShotInput.cs`, `InputSystem_Actions.inputactions` |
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

### Project layout

```
Assets/
├── Data/        # HoleData assets: display name, scene name, par
├── Physics/     # PhysicsMaterial2D (Bouncy)
├── Prefabs/     # Ball, Hole, Wall, UI
├── Scenes/      # Hole1, Hole2, Hole3
│   └── Dev/     # personal test scenes (P2.unity, P3.unity, P4.unity)
├── Scripts/     # HoleData, BallController, ShotInput, AimLine, Hole, GameManager
└── Sprites/     # Square, Circle placeholders, final art
```

## Open the project

1. Install **Unity 6000.3.8f1** with Unity Hub.
2. Clone the repo (see below).
3. In Unity Hub, click **Add → Add project from disk** and select the `BanhBall` folder.
4. Open the project. The first import takes a few minutes, because `Library/` is not in git and Unity rebuilds it.
5. Open `Assets/Scenes/Hole1` and press Play.
6. In the Game view, set the aspect to **16:10** and Scale to **1x**.

## What to commit

Unity creates many files. Only some belong in git. Committing the wrong ones is the main cause of conflicts.

### Commit these

| Path | What it is | Note |
|---|---|---|
| `Assets/**` | Scenes, prefabs, scripts, sprites, data | Always with its `.meta` file |
| `Assets/**/*.meta` | Asset IDs (GUIDs) | Never delete or skip. A missing `.meta` breaks every reference to that asset |
| `Packages/manifest.json` | Package list | P1 only. Ask before adding a package |
| `Packages/packages-lock.json` | Exact package versions | Commit together with `manifest.json` |
| `ProjectSettings/**` | Tags, layers, physics, build scene list, input | P1 only |

### Never commit these

They are already in `.gitignore`. If one shows up in `git status`, do not add it.

| Path | Why |
|---|---|
| `Library/`, `Temp/`, `Logs/`, `obj/` | Unity rebuilds them on each computer |
| `UserSettings/` | Your own editor layout and Game view settings |
| `Build/`, `Builds/` | Build output, too big for git |
| `*.csproj`, `*.sln`, `*.slnx` | Generated by Unity for your code editor |
| `.DS_Store` | macOS folder data |

### Files that cause conflicts

| File | Risk | Rule |
|---|---|---|
| `*.unity` (scenes) | Two people's changes cannot be merged by hand | Only P1 edits `Hole1-3`. Others use `Scenes/Dev/` |
| `*.prefab` | Same as scenes | Only the owner edits a prefab |
| `ProjectSettings/*.asset` | Unity rewrites these when anyone opens a setting | Only P1 commits them. Others discard their changes (see below) |
| `Packages/*.json` | Package changes affect everyone | Only P1 commits them |
| `InputSystem_Actions.inputactions` | Shared input map | Only P2 edits it |

### Check before every commit

Add only the files you meant to change. Do not use `git add -A` or `git add .`.

```bash
git status                                # see every changed file
git diff --stat                           # see how much each file changed
git add Assets/Prefabs/Ball.prefab Assets/Prefabs/Ball.prefab.meta \
        Assets/Scripts/BallController.cs Assets/Scripts/BallController.cs.meta
```

Unity sometimes changes files you did not touch (often in `ProjectSettings/` or `Packages/packages-lock.json`). If the file is not yours, throw the change away:

```bash
git restore ProjectSettings/ProjectSettings.asset     # discard one file
git restore --staged <file>                           # unstage a file you added by mistake
```

## Git workflow

`main` always holds a version that opens and plays. Nobody pushes straight to `main`. Every change goes through a branch and a pull request (PR).

### 1. Clone (first time only)

```bash
git clone https://github.com/Reedsaltty/BanhBall.git
cd BanhBall
```

### 2. Start from an up-to-date main

Save in Unity before you switch branches.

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

Save the scene and the project in Unity first (**File → Save** and **File → Save Project**), so `.unity` and `.meta` files are written. Then follow [Check before every commit](#check-before-every-commit).

```bash
git status
git add <your files and their .meta files>
git commit -m "Add drag-to-shoot input (#3)"
```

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

### Keep your branch close to main

Pull `main` into your branch at least twice a day. Small, frequent merges have small conflicts.

```bash
git fetch origin
git merge origin/main
```

## If you get a conflict

For scripts (`.cs`) and text files, open the file, keep the right lines, remove the `<<<<<<<`, `=======`, `>>>>>>>` markers, then:

```bash
git add <file>
git commit
```

For scenes, prefabs and `.asset` files, do not edit the conflict by hand. Keep one whole version, then redo the other change in Unity:

```bash
git checkout --theirs Assets/Scenes/Hole1.unity    # keep the version from main
# or
git checkout --ours Assets/Scenes/Hole1.unity      # keep your version
git add Assets/Scenes/Hole1.unity
git commit
```

If you are stuck, stop and ask P1 before pushing.
