# EconSim Implementation Guide

## Project Rules

- Keep EconSim code and assets isolated under `Assets/EconSim`.
- Do not modify marketplace template scenes without a separate explicit task.
- Keep simulation rules in plain C# domain and systems code.
- Keep Unity MonoBehaviours focused on bootstrap, presentation, authoring, and scene references.

## Opening The Project

Open `/Users/nik/Documents/projects/unity/agentSandbox` with Unity `6000.5.1f1`.

If Unity batchmode reports that another Unity instance is using the project, close the open Editor instance before running tests.

## Running The Scene

The target scene for EconSim `0.1` is:

```text
Assets/EconSim/Scenes/EconSim_0_1.unity
```

After the scene is created, open it in Unity and enter Play Mode. The scene should bootstrap one settlement, simulate the configured agents, show representative agents, and display the market table UI.

## Running EditMode Tests

Run EditMode tests from the repository root with Unity batchmode outside the sandbox:

```bash
/Applications/Unity/Hub/Editor/6000.5.1f1/Unity.app/Contents/MacOS/Unity -batchmode -projectPath /Users/nik/Documents/projects/unity/agentSandbox -runTests -testPlatform EditMode -testResults /Users/nik/Documents/projects/unity/agentSandbox/TestResults_EditMode.xml -logFile /Users/nik/Documents/projects/unity/agentSandbox/Logs/EditModeTestRun.log
```

Do not add `-quit` to this command. In this project, `-runTests` exits on its own after the test run; adding `-quit` can make Unity exit before `TestResults_EditMode.xml` is written.

Expected result:

- `TestResults_EditMode.xml` exists;
- the root `<test-run>` has `result="Passed"`;
- `failed="0"`.

## Reading Test Output

Check the XML summary first:

```bash
sed -n '1,80p' TestResults_EditMode.xml
```

If the XML is missing or unclear, inspect the Unity log:

```bash
rg -n "Test run completed|Failed|Passed|TestRunner" Logs/EditModeTestRun.log
```
