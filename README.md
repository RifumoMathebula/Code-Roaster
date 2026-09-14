# Code Roaster

A command-line static code analysis tool that scans a source file, flags bad coding habits with severity levels, and delivers a code quality score — with a bit of sarcasm along the way.

## What It Does

Code Roaster takes a source file, analyzes it for common issues, and reports:
- Each issue found, tagged by **severity** (`Error`, `Warning`, `Info`) and line number
- An overall **Code Quality Score** out of 100
- A tiered, personality-driven verdict based on that score (from "Perfect score! You are a legend." to "Please refactor this before showing it to anyone.")

## Features

- **Multi-language support** — accepts `.cs`, `.js`, `.ts`, `.py`, `.java`, `.cpp`, and `.txt` files
- **Flexible input** — pass a file path as a command-line argument, or run it and get prompted interactively
- **Color-coded severity output** — errors, warnings, and info messages are visually distinct in the console
- **Scoring engine** — issues are aggregated into a single quality score with contextual feedback

## Tech Stack

- **Language:** C#
- **Architecture:** Separation between the CLI/presentation layer (`Program`) and the analysis logic (`RoastEngine`)

## How to Run

1. Clone the repository:
   ```
   git clone https://github.com/RifumoMathebula/Code-Roaster.git
   ```
2. Open the solution in Visual Studio (or your preferred C# IDE)
3. Build the project
4. Run it either by:
   - Passing a file path as an argument: `CodeRoaster.exe path/to/file.cs`
   - Or running it with no arguments and entering the path when prompted

## Example

```
  ____          _        ____                 _
 / ___|___   __| | ___  |  _ \ ___   __ _ ___| |_ ___ _ __
| |   / _ \ / _` |/ _ \ | |_) / _ \ / _` / __| __/ _ \ '__|
| |__| (_) | (_| |  __/ |  _ < (_) | (_| \__ \ ||  __/ |
 \____\___/ \__,_|\___| |_| \_\___/ \__,_|___/\__\___|_|

Welcome to Code Roaster - We roast your code so you can write better!

Enter the path to a .cs file to roast: MyFile.cs

Roasting MyFile.cs...

[Warning] Line 12: <example issue>
[Info] Line 27: <example issue>

Code Quality Score: 65/100
Yikes. You have some work to do. But hey, that's why we're here.
```

## What I Learned

Building this project helped me practice:
- Designing a CLI tool that handles both scripted (argument-based) and interactive input
- Structuring an application with a clear separation between UI and analysis logic
- Building a scoring/aggregation system from a list of detected issues
- Using console formatting (color, layout) to make CLI output genuinely readable
