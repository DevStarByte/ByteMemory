# ByteMemory

A logic-circuit puzzle game about memory: start with a single NAND gate, wire two gates into a loop that remembers a bit, and build your way up through flip-flops, registers and RAM to stacks, queues and a cache.

Built with C#, .NET 11 and [Avalonia](https://avaloniaui.net).

ByteMemory is one of three sister games, with [ByteGPU](https://github.com/DevStarByte/ByteGPU) and [ByteCPU](https://github.com/DevStarByte/ByteCPU). They share the simulator, the chip format and the save format.

## The game

- **Basics.** Eleven lessons take you from a lone NAND gate to inverters, every two-input gate, adders, a selector and a comparator. Every chip you build is added to your parts, and an on-board coach walks you through the first steps.
- **Latches.** Wires may loop now. Two NOR gates in a loop make an SR latch, a little logic in front makes a D latch, and two D latches on the clock make the flip-flop that becomes the REG part.
- **Memory.** Toggles, load-or-keep registers and counters, built from REG. Clocked tests are shown as a timing diagram, tick by tick.
- **Registers.** Numbers travel on 4-bit buses. Build REG4 and MUX4 (the same parts as in ByteCPU) and a register file of two registers behind one set of pins.
- **Addresses.** An address decoder, a memory cell, and your own RAM of four words, which unlocks RAM16x4: 16 words you can read by address right away and write on a tick.
- **Structures.** A ROM you program by typing its contents, a stack, a queue with read and write pointers, and a cache that knows whether it already holds an address.
- **RAM and ROM on the board.** RAM16x4 and ROM16x4 show their 16 words on the part, with the addressed one lit. Double-click a ROM to type its contents, one hex digit per address.
- **Contracts.** After the basics, clients post jobs on a contract board: a parity check, a memory map, a missed-call lamp, an alarm panel, a knock lock, lift call lamps, a code lock, a high-score keeper, radio presets, a lap time log, a calendar chip, an undo history and more. Offers are drawn at random from what your rank allows, and each job needs only the chapters it lists.
- **Company money.** Your company starts with 100 cr. Clients pay the fee as soon as you accept a job, and the parts you build with are paid when you deliver, so cheaper builds keep more. There are no budgets: any working build is accepted. Give a job back unfinished and you repay the fee. Rebuild a delivered job more cheaply to raise your best profit, which counts toward your rank.
- **Bitsy Robotics.** The parcel robot from ByteGPU and ByteCPU needs a memory: bump flags, a bump log, a route it learns by being shown once, and a parcel queue for Bitsy 3.
- **Cellar Memory.** The main story: two founders make memory chips in a wine cellar. Design their quad latch, register chip, bank select, SRAM bank, boot ROM and calculator stack, and finally the cache module that goes into production.
- **Chip workshop.** Design your own parts: name a chip, choose its pins, build what's inside and save it. Custom chips appear in your parts bar for contracts and the sandbox, cost what their insides cost, can be built from other custom chips, and can hold as much memory as you build into them. Chips with up to 6 bits of memory are stored as a lookup table, exactly as in ByteGPU and ByteCPU; bigger ones run the board inside them live (a chip with more memory than that loads in the older games but its outputs stay 0).
- **Buses.** A pin can carry 4 bits at once: write `A:4` when you name a chip's pins. A bus is one thick wire showing its value; SPLIT4 and JOIN4 turn it into wires and back, and HIGH gives a steady 1. Chips with bus pins work the same in ByteCPU.
- **Look inside.** Double-click any part to open the board it was built from: your lesson or contract build, your own chip, or a NAND flip-flop for REG. Next to it are your results for that build: its truth table or timing diagram, how many parts you used and whether it was NAND only.
- **Debugger.** In the sandbox and the chip workshop, press Debug (or F10) to step through your circuit: the signal moves one layer of parts per step, parts it hasn't reached yet are greyed out, and the ones it just reached are outlined. On boards with memory, stepping past the end ticks the clock. Run all inputs plays every input combination through the board like a test run, fills in the truth table row by row and sums up what each output did, with no pass or fail.
- **Achievements.** 33 local achievements for progress, frugal or clever builds and using the tools, a couple of them secret.
- **Ranks.** Profits raise your rank from Apprentice to Chip architect, and higher ranks unlock bigger clients.
- **Your company.** When the contract board opens you found your own company: clients hire it by name, and you can rename it in Settings.

Test results only appear once you run the tests. The run plays every input combination through your board while signals flow along the wires.

## Install

Download the latest version from [Releases](https://github.com/DevStarByte/ByteMemory/releases/latest):

| System | File |
| --- | --- |
| Windows | `ByteMemory-win-x64-Setup.exe` |
| macOS (Apple Silicon) | `ByteMemory-osx-arm64-Setup.pkg` |
| macOS (Intel) | `ByteMemory-osx-x64-Setup.pkg` |
| Linux | `ByteMemory-linux-x64.AppImage` |

### Arch Linux

ByteMemory is in the signed `[devstarbyte]` pacman repo. Add it to `/etc/pacman.conf`:

```ini
[devstarbyte]
SigLevel = Required
Server = https://raw.githubusercontent.com/DevStarByte/arch-repo/master/$arch
```

trust its signing key once:

```sh
curl -sL https://raw.githubusercontent.com/DevStarByte/arch-repo/master/devstarbyte.asc | sudo pacman-key --add -
sudo pacman-key --lsign-key 2F59DCCF36A08B6C4BB5556DF8E225736ED216F0
```

then install it (or `bytememory-beta` for pre-releases):

```sh
sudo pacman -Sy bytememory
```

pacman keeps it up to date with `sudo pacman -Syu`.

### Updates

Installed copies update themselves: new versions download in the background and install when you choose **Restart to update** on the main menu. You can turn this off in Settings.

The installers aren't code-signed yet. On macOS, right-click the installer and choose **Open** the first time; on Windows, choose **More info → Run anyway** if SmartScreen warns you.

## Build and run

You need the [.NET 11 SDK](https://dotnet.microsoft.com/download).

```sh
dotnet run
```

Check that every lesson and job can still be solved (the release workflow runs this too):

```sh
dotnet run --project Tests/Checks
```

Progress is saved to your local app data folder (`~/.local/share/ByteMemory/save.json` on Linux).

## Controls

| Input | Action |
| --- | --- |
| Drag from pin to pin | Connect a wire |
| Ctrl + drop on a pin | Connect and keep the wire for more pins |
| Click an input | Flip it between 0 and 1, or count a bus input up (Ctrl + click counts down) |
| Right-click | Remove a part or wire |
| Drag empty space | Select parts (Shift adds to the selection) |
| Right-drag | Pan the board |
| Ctrl + Z / Ctrl + Shift + Z | Undo / redo |
| Ctrl + C / X / V | Copy, cut and paste parts |
| Ctrl + D | Duplicate the selection |
| Delete | Remove the selected parts |
| C over a wire | Cycle the wire's color (all wires from that output change together) |
| C over a part | Cycle the part's color (over a selected part, every selected part changes together) |
| Share / import buttons | Copy the board as a code, or import a code from the clipboard |
| Double-click a part | Look inside it: see how it's built |
| Double-click a ROM | Type its contents: one hex digit per address (Enter keeps them, Esc cancels) |
| Pencil button / double-click a note | Add a note to the board / edit it |
| Shift + click | Place several of the same part |
| Scroll / Home | Zoom / fit the board to the view |
| Esc | Pause menu |
| F1 | Show the controls in-game (also in the pause and title menus) |
| F11 | Fullscreen |

## License

Copyright (c) 2026 DevStarByte

ByteMemory is source-available under the [PolyForm Strict License 1.0.0](LICENSE.md): you may use it for noncommercial purposes, but not distribute it, modify it or build on it.

Bundled fonts, icons and libraries keep their own licenses. See [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).
