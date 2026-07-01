# AGENTS.md

## Rules For Implementers

- Put all game code for EconSim only under `Assets/EconSim`.
- Do not touch marketplace template scenes, assets, or controllers without a separate explicit task.
- Before changing files, list the files you plan to edit.
- After changes, run the relevant tests and report the result.
- Keep visualization code free of economic logic.
- For Unity EditMode tests in this project, run Unity batchmode outside the sandbox and omit `-quit`; with `-quit`, Unity may exit before writing the test XML.

## Scope

- Do not do unrelated refactoring.
- Use Unity MonoBehaviour code only as a runtime/presentation wrapper around plain C# simulation models.
- Keep simulation data and visual presentation separated.

## EconSim Boundaries

- Domain and systems code own agent data, resources, buildings, markets, prices, production, consumption, and day-cycle rules.
- Presentation code may read simulation state and render it, but must not calculate market prices, production, consumption, or agent inventory changes.
- Authoring assets may configure scenarios and definitions, but runtime rules should remain testable without opening Unity scenes.

## Test Command

Use this command for EditMode tests:

```bash
/Applications/Unity/Hub/Editor/6000.5.1f1/Unity.app/Contents/MacOS/Unity -batchmode -projectPath /Users/nik/Documents/projects/unity/agentSandbox -runTests -testPlatform EditMode -testResults /Users/nik/Documents/projects/unity/agentSandbox/TestResults_EditMode.xml -logFile /Users/nik/Documents/projects/unity/agentSandbox/Logs/EditModeTestRun.log
```
