VECTOR RANGE - v1
Original first-person target practice sandbox; Windows 11 friendly.
No installation, GPU model, network connection, or administrator rights.

1. Double-click VectorRange.exe to start the range in your default browser.
   Desktop Chrome/Edge is recommended for mouse capture.
2. The EXE includes the arena; you can copy it by itself to another folder.
   START-WINDOWS.bat also starts the EXE, or index.html if it is missing.
3. Choose Smooth automatic tracking or Instant target lock.
4. Choose hold right mouse button or always active, and click Enter range.
5. Move your physical mouse to look, WASD to move, RMB to activate aiming,
   LMB to fire manually, F2 to toggle assistance, and Esc to release your mouse.

The pointer-lock API captures actual mouse deltas inside this game. Aim logic
updates only the in-game camera using the original sandbox's target positions.
It does not move the Windows desktop cursor, use image recognition, inject input
into other applications, or connect to an existing game. Shots remain manual.

For integration into a different personal game, its engine/source is needed.
The embedded AimCore functions implement angular target selection, shortest-path
smooth/snap tracking, and sphere hit testing; connect those to your own camera
and target data. This is an offline prototype, not a universal external tool.

EXE details:
The launcher uses Windows .NET Framework and opens your default browser.
It saves the embedded page under %LOCALAPPDATA%\VectorRange\<content hash>.
It does not install a service or start automatically when Windows starts.
After editing index.html, rebuild the EXE from PowerShell:
  powershell -NoProfile -ExecutionPolicy Bypass -File .\BUILD-WINDOWS.ps1
Launcher.cs and BUILD-WINDOWS.ps1 are included as the launcher source/build files.
