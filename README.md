# BanhBall

A simple 2D shooting game made in Unity. Drag back, release, and shoot the ball into the hole. Finish each hole in as few shots as you can.

## How to play

1. Press anywhere on the table and drag **back**, away from where you want the ball to go.
2. Release. The ball shoots the opposite way of the drag. A longer drag gives more power.
3. The ball rolls, bounces off walls and slows down.
4. Roll the ball into the hole to win. If the ball is too fast, it skips over the hole.
5. Your shots are compared to **par** (the target number of shots): Hole in one, Eagle, Birdie, Par, Bogey...

## Course

| Hole | Layout | Par |
|---|---|---|
| 1 | Straight shot | 2 |
| 2 | One wall between ball and hole | 3 |
| 3 | Gap in a wall, then one more wall | 3 |

## Tech

- Unity **6000.3.8f1** (Unity 6.3 LTS), 2D, Universal Render Pipeline (URP)
- Input System package (`com.unity.inputsystem`) for mouse and touch
- 2D Physics: `Rigidbody2D`, `CircleCollider2D`, `PhysicsMaterial2D`

## Working on the project

Plan, team split, git workflow and what to commit: see [CONTRIBUTING.md](CONTRIBUTING.md).
