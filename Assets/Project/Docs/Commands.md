# Terminal commands

Commands are registered in `TerminalController.Awake()` and listed at runtime via `help`.

Shell prompt fields (`username`, `host`, `path`), welcome text (`welcomeLines`), and `printmsg` preset text (`presetMessages`) live on a **Terminal Profile** asset (`Assets/Project/Data/TerminalProfile_Default.asset` or **Create → Terminal → Terminal Profile**). Edit that asset instead of the controller.

| Command | Usage | Description |
|---------|--------|-------------|
| `help` | `help` | Lists every registered command with usage and description. |
| `clear` | `clear` | Clears terminal history output. |
| `echo` | `echo <text>` | Prints the text after the command name (arguments are preserved as a single string). |
| `whoami` | `whoami` | Prints the current username from the active shell session (from the terminal profile). |
| `pwd` | `pwd` | Prints the current working directory path from the shell session. |
| `date` | `date` | Prints the local date and time (e.g. weekday, month day year, 12-hour clock with am/pm). |
| `printmsg` | `printmsg [index]` · `printmsg wmsg [index]` | Prints preset or welcome message lines from the terminal profile (see below). |

## `printmsg`

Message text comes from the active **Terminal Profile** asset:

- **Preset messages** — `presetMessages` (header *Preset Messages* in the inspector).
- **Welcome messages** — `welcomeLines` (header *Welcome*). Same array printed at shell startup; `printmsg wmsg` re-prints all or one line on demand.

### Preset messages (one-based index)

| Input | Behavior |
|-------|----------|
| `printmsg` | Prints every preset message, one line per array entry. |
| `printmsg <n>` | Prints the preset at index **n** (`1` = first preset, `2` = second, …). |

### Welcome messages (`wmsg`, zero-based index)

| Input | Behavior |
|-------|----------|
| `printmsg wmsg` | Prints every welcome line. |
| `printmsg wmsg <n>` | Prints the welcome line at index **n** (`0` = first line, `1` = second, …). |

`wmsg` is case-insensitive.

### Errors

Failures are printed as themed error lines when a terminal theme is active (`theme.error`); otherwise plain text.

| Situation | Message (summary) |
|-----------|-------------------|
| No profile on the command | `No terminal profile available.` |
| Empty preset or welcome array | `No preset messages available.` / `No welcome messages available.` |
| Non-numeric index | `Invalid preset message index.` / `Invalid welcome message index.` |
| Index out of range | `Index out of range. Valid indices: <min>-<max>` (presets: `1`–count; welcome: `0`–count−1) |
| Too many arguments | `Usage: printmsg [index]` or `Usage: printmsg wmsg [index]` |

## Adding a command

1. Create a class implementing `ITerminalCommand` under `Assets/Project/Scripts/Terminal/Commands/`.
2. Implement `Name`, `Usage`, `Description`, and `Execute(ParsedCommand)`.
3. Register it in `TerminalController.Awake()` with `commandRegistry.Register(new YourCommand(...))`.
4. Add a row to this file.

`help` picks up new commands automatically from the registry.
