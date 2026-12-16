# OIC_2DShooting_2026_1 Project Guidelines

## 1. Communication & Language
- **Assistant replies**: Always respond to the user in **Korean**, even if the user writes in Japanese.
- **Code comments & Unity attributes**: Write all code comments, XML doc comments, and `[Header(...)]` labels in **Japanese**.
- **File encoding**: Always save C# scripts as **UTF-8 (without BOM)** to prevent Shift-JIS mojibake.
- **Autonomy**: When the user asks for work inside this project folder, proceed directly with edits without asking for verbal permission at every step (only ask when a design decision has multiple options or before destructive actions).
- **Questions vs. edit instructions**: If the user asks a question without explicitly instructing you to modify or create something, answer the question first and do not change files. Make only the changes the user explicitly requested; do not treat a question, suggestion, or discussion as permission to edit.

## 2. Target Level & Coding Style (Important)
- This project is for **1st-year game programming students**. Keep all code simple, clear, and easy to understand.
- Follow the patterns taught in the course materials in `Documents/` (`2DShooting_01.pdf` ~ `2DShooting_15（ビルドの仕方）.pdf`, `三角関数・内積・外積について.pdf`).
- **Do NOT introduce advanced/complex C# abstractions** such as:
  - Generic base classes (`EnemyBase<TState>`), `where` constraints, or `EqualityComparer`
  - Overly fragmented components or heavy LINQ/reflection
- Use standard beginner-friendly Unity OOP:
  - `MonoBehaviour`, `abstract`, `virtual`, `override`, `protected`, `private`
  - Per-enemy `enum State` + `switch (state)` + simple movement methods (e.g., `AdvanceMove()`, `DriftAwayMove()`)
- Preserve existing code and member names as much as possible when making changes; do not add unrequested helper methods or placeholder states to base classes.

## 3. Project Structure & Conventions
- **Reference docs**: `Documents/` (outside `Assets/` so Unity does not import them). Check relevant PDFs in `Documents/` before implementing course features such as boss enemies, weapons, or item spawns.
- **Enemy scripts** (`Assets/01_Scripts/Enemy/`):
  - `EnemyBase.cs`: Shared `HP`, `startVelocity`, `OnDeath`, `rb`, `playerTransform`, `AreaCheck()`, `UpdateState()`, and `TakeDamage(int damage)`. Keep per-enemy `State` enums inside each concrete enemy class, not in `EnemyBase`.
  - Concrete enemies (`StraightEnemy`, `DiveDriftEnemy`, `SwitchbackEnemy`) inherit `EnemyBase`, and `SinCurve` adds sine-wave horizontal oscillation.
- **Enemy prefabs** (`Assets/02_Prefabs/`):
  - Named with order + behavior: `Enemy01_Straight`, `Enemy02_DiveDrift`, `Enemy03_Switchback`, `Enemy04_SinCurve`.
  - Keep enemy prefabs as a single flat `GameObject` (components on the root object, `Scale` `(0.5, 0.5, 0.5)`).
  - When renaming `.cs` or `.prefab` files, preserve `.meta` GUIDs so references in `01_GameScene.unity` and prefabs stay intact.
- **Stage layout** (`Assets/00_Scenes/01_GameScene.unity`):
  - `StageEnemies` starts at `y = 10` (`scrollSpeed = 1`), and `ActivationZone` is centered at `(0, 0)` with size `(8, 12)`.

## 4. Verification
- After C# edits, check compilation with `dotnet build Assembly-CSharp.csproj --no-restore -v minimal` when possible, and verify prefab/scene references remain intact.
