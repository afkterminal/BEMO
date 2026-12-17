VECTOR RANGE - standalone Windows mouse assist

Double-click VectorRange.exe. It now opens a native desktop application;
no browser, Python, installation, network connection, or administrator needed.

1. Launch Aim Lab or your own trainer in borderless/windowed mode.
2. In Vector Range, refresh the window list and select that trainer window.
3. Set Target color to the trainer's solid target color. Cyan is the default;
   it is not an automatically detected Aim Lab profile. Avoid scenery colors.
4. Focus the selected trainer. Press T to enable mouse assistance.
5. Press Y to disable. Repeated T keeps it on; repeated Y keeps it off.
   Changing focus or settings turns assistance off. Press T to resume.
6. Close Vector Range to quit and release its global T/Y hotkeys.

HOW IT WORKS
The app captures a square at the selected window's client-area center and finds
connected regions matching the configured RGB color. Every other pixel is
sampled; minimum matching samples filters small regions. The nearest qualifying
region inside the circular search radius supplies the target centroid.
Relative Windows SendInput mouse corrections blend with your physical mouse.
It does not alter mouse firmware or drivers. Shots remain manual.

Search radius is in screen pixels. Strength scales pixel error into relative
mouse counts, capped at 12 counts per axis per update, with a 2-pixel dead zone.
Start low and tune for your trainer sensitivity. Color tolerance allows each
RGB channel to differ from the chosen color by that amount. Too much tolerance
can match scenery. Settings are session-only. Target windows are selected by
handle, so refresh/reselect after restarting a trainer.

COMPATIBILITY
This is a color-based prototype, not a verified Aim Lab plugin. Live Aim Lab and
personal-trainer compatibility has not been tested. Trainers must accept normal
Windows synthetic relative mouse input. Some raw-input configurations may ignore
it. Exclusive fullscreen capture, obscured windows, arbitrary target artwork,
and backgrounds sharing the target color are not supported reliably. Keep the
trainer unobscured. All detections come from visible screen pixels.
T/Y are reserved globally while this app runs; it will stay off if either
hotkey cannot be registered. It disarms on focus loss, missing windows, capture
errors, or rejected input. Do not run the trainer elevated above this app.

The original browser sandbox remains available by opening index.html directly.
Its local controls also use T for ON and Y for OFF. Close the desktop helper
before using those browser keybinds. START-WINDOWS.bat launches the desktop EXE.

BUILD AND TEST
Windows .NET Framework compiler is used; no third-party packages.
  powershell -NoProfile -ExecutionPolicy Bypass -File .\BUILD-WINDOWS.ps1
  powershell -NoProfile -ExecutionPolicy Bypass -File .\TEST-WINDOWS.ps1
Tests cover synthetic target regions, correction limits, INPUT layout, desktop
form initialization, and browser arena behavior. They do not send mouse input
or prove live trainer compatibility.
