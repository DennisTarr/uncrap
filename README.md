# uncrap.exe

Recursive filename cleaner for Windows.

## Usage

```
uncrap.exe <path> <search_string> [replace_string] [/r] [/d]
```

### Arguments

| Argument | Description |
|----------|-------------|
| `<path>` | Directory to scan for matching files |
| `<search_string>` | Substring to find in filenames (case-insensitive) |
| `[replace_string]` | Replacement string. If omitted, the search string is simply removed |

### Switches

| Switch | Description |
|--------|-------------|
| `/r` | Process recursively (include subdirectories). Without this, only files directly in `<path>` are processed |
| `/d` | Also rename directories. Without this, only files are renamed |

### Examples

```
uncrap.exe C:\temp 2025
```
Removes `2025` from filenames in `C:\temp` (non-recursive, files only).

```
uncrap.exe C:\temp _backup .bak /r
```
Replaces `_backup` with `.bak` recursively, files only.

```
uncrap.exe C:\temp old new /r /d
```
Recursively renames both files and directories.

## Build

```
dotnet publish uncrap.csproj -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o out
```

Requires .NET 8 SDK. Output: single `uncrap.exe` (~162KB) targeting Windows x64.
