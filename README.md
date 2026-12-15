# ConsoleTrek
A Re-Discovered Country: Console Trek, 2026.

Just in time for some "happy holiday hacking" for that [VB.Net Community](https://rumble.com/c/c-7970576)!

# Galactic Star Trek Simulator

A modern recreation of the classic 1971 mainframe text tactical game, written in **Visual Basic .NET** targeting **.NET 10.0**. Manage your ship's energy, navigate a 64-quadrant galaxy map, and locate Starbases to rearm as you hunt down Klingon battlecruisers.

---

## 🚀 Setup & Execution Guide

Follow these steps to download, extract, and build the project directly inside your local environment.

### 1. Download and Extract
1. Download the unified development container file: `StarTrekGameProject.zip`.
2. Extract the archive contents into your target directory. For example:
   ```cmd
   C:\d_drive\USR\code\2020_00_00_DotNetMajor\2026_VB\ConsoleTrek\
   ```
3. Verify that your directory structure contains the following clean, unfragmented files:
   * 📁 `ConsoleTrek/`
     * 📄 `StarTrekGame.vbproj` (SDK project project build definition)
     * 📄 `Program.vb` (Core tactical layout simulation logic)
     * 📄 `README.md` (This file)

### 2. Compile the Project
Open your terminal application, navigate to your workspace path, and trigger the compiler:

```cmd
cd C:\d_drive\USR\code\2020_00_00_DotNetMajor\2026_VB\ConsoleTrek
dotnet build StarTrekGame.vbproj
```

### 3. Launch the Simulator
Once the build concludes with zero compilation errors, execute the binary image using the active runtime engine toolkit:

```cmd
dotnet run
```

---

## 🎮 Tactical Gameplay Mechanics

### Objective
Locate and eliminate all active **Klingon Battlecruisers (`K`)** scattered across the **8x8 Galactic Grid** before your starship exhausts its core energy reserve.

### Action Control Matrix
When prompted by the bridge desk interface, submit numeric commands (`1`-`4`) to interface with structural flight and weapon systems:

*   **`[1] Warp (Cross-Quadrant)`**: Navigates between global quadrant maps (`0,0` to `7,7`). Costs a flat rate of **200 GJ** per sector transition jump.
*   **`[2] Thrusters (Local)`**: Adjusts your sector tactical coordinate position relative to the local map grid. Costs a small operating overhead of **40 GJ**.
*   **`[3] Phasers`**: Discharges an energy burst into all local enemy systems in the active coordinate view. Damage scales down based on your distance from targets.
*   **`[4] Torpedo`**: Targets a single grid cell with high-yield ordnance. Costs negligible weapon frame activation overhead, but maintains a **30% risk of completely missing** targets due to stellar interference.

### Navigation Scanners
The interface renders two parallel views on every operational turn tick:
1.  **Short Range Scan (Left)**: Your localized tactical layout grid showing objects in the active sector (the *Enterprise* `E`, Klingons `K`, Starbases `B`, and Stars `*`).
2.  **Long Range Matrix (Right)**: An information overview displaying adjacent quadrants as 3-digit identifiers formatted as `[K][B][S]`:
    *   **First Digit (`K`)**: Total Klingons in that quadrant.
    *   **Second Digit (`B`)**: Total Starbases in that quadrant.
    *   **Third Digit (`S`)**: Total Stars in that quadrant.
    *   *Example*: `104` denotes 1 Klingon threat, 0 Starbases, and 4 Stars. `///` indicates a quadrant outside sensor array range.

---

## 🛠️ Infrastructure Docking Protocol

When your energy reserve depletes or your torpedo bays are empty, locate a **Starfleet Starbase (`B`)** on your long-range sensor board. 

To dock, use **Sublight Thrusters (Command `2`)** to steer the *Enterprise* directly into the cell containing the Starbase sign identifier. Docking instantly charges the ship's internal power core back to **3,000 GJ** and restocks your supply to **10 photon torpedoes**.


