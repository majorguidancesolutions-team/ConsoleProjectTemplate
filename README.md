# ConsoleProjectTemplate

A reusable .NET 11 console application template for demo projects. It includes a menu system that discovers demos automatically, the Generic Host (configuration, DI, Serilog), and a `ConsoleHelpers` library for formatted output and validated input.

---

## Quick Start

```bash
dotnet run --project ConsoleAppProject     # run the app
dotnet test                                # run all tests
```

Requires the .NET 11 SDK (pinned in `global.json`).

---

## Using as a `dotnet new` Template

Install this folder as a template once (run the command again after pulling changes):

```bash
dotnet new install C:\path\to\ConsoleProjectTemplate
```

Then create a new demo solution:

```bash
dotnet new demo-console -n PetStoreDemo --title "Pet Store Demo"
```

| Option | Effect |
|---|---|
| `-n`, `--name` | Replaces `ConsoleAppProject` everywhere: folders, files, namespaces, the solution, the test project (`TestPetStoreDemo`). Also creates a folder with that name. |
| `--title` | Display name in `appsettings.json` (default `Console Demo`). |

Each generated project gets fresh GUIDs, including its own `UserSecretsId`, so demos never share secrets. `bin/`, `obj/`, `.git/`, `.vs/` and `logs/` are excluded. The template definition is in `.template.config/template.json`.

Uninstall with `dotnet new uninstall C:\path\to\ConsoleProjectTemplate`.

---

## Adding a New Demo

1. Create a folder under `ConsoleAppProject/Demos/` (copying `Demos/TemplateFeatures` is a good start).
2. Add a class that extends `DemoMenu`:

    ```csharp
    public class MyDemoMenu : DemoMenu
    {
        private readonly MyDemo _demo;

        public MyDemoMenu(MyDemo demo)
        {
            _demo = demo;
        }

        public override string Title
        {
            get
            {
                return "My Demo";
            }
        }

        public override List<MenuItem> GetItems()
        {
            // Pass the method name without parentheses: the menu calls it when the user picks that option.
            List<MenuItem> items = new List<MenuItem>();
            items.Add(new MenuItem("Do something", _demo.DoSomething));             // a void method
            items.Add(new MenuItem("Do something async", _demo.DoSomethingAsync));  // a method that returns Task
            return items;
        }
    }
    ```

3. If the menu depends on your own classes (like `MyDemo` above), register them in `ServiceRegistration.AddApplicationServices`.

That's it. The menu is registered with DI and added to the main menu automatically. You don't need to edit any switch statements or the main menu.

**Things handled for you:**

- The **Exit** / **Back** option is appended automatically.
- After an item runs, the user is prompted to press Enter before the menu redraws.
- An exception thrown by a menu item is logged and shown, and the menu keeps running.
- Use `Order` to control position on the main menu (lower first, then alphabetical).

**Submenus:** create a class that inherits from `Menu` (not `DemoMenu`), take it as a constructor parameter in the parent menu, and add `new MenuItem(_subMenu)` to the parent's items. See `TemplateFeaturesSubMenu`.

---

## Code Style

This template is used to teach entry-level programming, so the code is written to be read by beginners:

- An explicit `Program` class with `static Main` (no top-level statements).
- Classes declare `private readonly` fields and a normal constructor (no primary constructors).
- Methods and properties have full bodies with braces and `return` (no `=>` expression bodies).
- Types are written out: `List<MenuItem> items = new List<MenuItem>();` (no `var`, `new()` or `[ ... ]` shorthand in app code).
- Plain `foreach`/`for` loops and `if`/`else` instead of LINQ, `?:` chains, `??` or pattern matching.
- Named methods instead of inline lambdas, and one class per file.

Please keep new code in the same style. The `.editorconfig` file at the root enforces most of these rules in Visual Studio, VS Code and Rider: the editor stops suggesting the shorthand forms and flags them if they're used. Run `dotnet build -p:EnforceCodeStyleInBuild=true` to check the whole solution from the command line.

---

## Solution Structure

```
ConsoleAppProject/
  Program.cs                 # Host setup: configuration + Serilog
  ServiceRegistration.cs     # DI registration (menus are discovered automatically)
  Application.cs             # Startup banner, runs the main menu
  Configuration/             # Strongly typed options (AppOptions, LoggingOptions)
  Menus/                     # Menu framework (Menu, DemoMenu, MenuItem, MenuRunner, MainMenu, MenuGenerator)
  Demos/
    ConsoleHelpersDemo/      # Demonstrates the ConsoleHelpers library
    TemplateFeatures/        # Async, configuration, logging, errors, submenus
ConsoleHelpers/              # Reusable helpers library (no dependencies)
TestConsoleAppProject/       # Tests for menus and DI wiring
TestConsoleHelpers/          # Tests for ConsoleHelpers
Directory.Build.props        # Shared project settings (target framework, nullable, etc.)
Directory.Packages.props     # Central NuGet package versions
global.json                  # SDK pin + Microsoft.Testing.Platform opt-in
```

---

## Configuration

Configuration sources, from lowest to highest priority:

1. `appsettings.json`
2. `appsettings.{Environment}.json`
3. User secrets (Development only)
4. Environment variables (use `__` as the separator, e.g. `App__Name`)
5. Command-line arguments

The environment comes from `DOTNET_ENVIRONMENT` and defaults to `Production`. Running from Visual Studio or with `dotnet run` uses `Properties/launchSettings.json`, which sets `Development`.

### `App` section (`AppOptions`)

| Setting | Default | Effect |
|---|---|---|
| `Name` | `Console Project Template` | Shown in the banner and goodbye message |
| `LineLength` | `40` | Width of menus |
| `ShowStartupBanner` | `true` | Show the environment/logging banner at startup |

### `AppLogging` section (`LoggingOptions`)

| Setting | Default | Effect |
|---|---|---|
| `ToConsole` | `false` | Write log events to the console (interleaves with menus) |
| `ToFile` | `false` (`true` in Development) | Write to `{Directory}/log-{timestamp}.txt`, one file per run |
| `Directory` | `logs` | Log folder, relative to the current directory |

Examples: `AppLogging__ToConsole=true`, or `dotnet run -- --AppLogging:ToFile=true`.

Minimum log levels and any extra Serilog sinks go in the standard `Serilog` section (read via `Serilog.Settings.Configuration`). The default level is `Information` (`Debug` in Development).

To read settings in a demo, add an `IOptions<AppOptions>` (or `IConfiguration` for anything else) parameter to its constructor.

---

## Menu System

```
Menu (abstract)            Title, Prompt, GetItems()
 ├── DemoMenu (abstract)   + Order; every subclass appears on the main menu
 │    ├── ConsoleHelpersDemoMenu
 │    └── TemplateFeaturesDemoMenu
 ├── MainMenu              lists all DemoMenus
 └── TemplateFeaturesSubMenu
```

- **`Menu`** only *describes* its items. It doesn't draw anything or read input.
- **`MenuItem`** is one choice. It runs a method, runs an async method, or opens a submenu, depending on which constructor you use.
- **`MenuRunner`** draws the menu with `MenuGenerator`, reads the choice with `InputHelpers.GetInputAsInt`, runs the item, and repeats until Exit/Back.
- **`ServiceRegistration`** finds every menu class in the project and registers it, so you never edit it to add a menu. The one exception: classes your demos depend on (like `ConsoleHelpersDemo`) are registered by hand in `AddApplicationServices`.

---

## ConsoleHelpers Library

A class library with no external dependencies. It has two static classes.

### `InputHelpers`

Every method re-prompts until the input is valid. If the input stream ends (for example, piped input runs out), the method throws `EndOfStreamException` instead of looping forever. The app catches this and exits cleanly.

| Method | Description |
|---|---|
| `GetInputAsDouble(prompt, min, max, confirm)` | Reads a `double` within `[min, max]`. |
| `GetInputAsInt(prompt, min, max, confirm)` | Reads an `int` within `[min, max]`. |
| `GetInputAsBool(prompt, confirm)` | Reads Y/N (any input starting with `y`/`n`, case-insensitive). Returns `true` for Y. |
| `GetInputAsString(prompt, confirm, allowEmpty)` | Reads a string. With `allowEmpty: false`, re-prompts on empty or whitespace input. |
| `WaitForUserInput(message)` | Prints "Press Enter to continue..." and waits for Enter. |

When `confirm` is `true`, the user sees their input and must confirm it (Y/N) before it's accepted.

### `OutputHelpers`

All methods return a `string`. They don't write to the console. Each line is exactly `lineLength` wide (default `80`) unless the content is longer, because content isn't wrapped.

| Method | Description |
|---|---|
| `BoxedMessage(message, borderChar, lineLength)` | A single message in a box. A `*` border uses `*` sides; any other border uses `\|`. |
| `BoxedList(items, borderChar, lineLength)` | A list in one box, one item per line. |
| `BoxedMessageWithTitle(title, message, lineLength)` | A title box, then the message between dashed lines. |
| `BoxedArrayWithTitle(title, items[], lineLength)` | A title box, then the items separated by dashed lines. |
| `BoxedListWithTitle(title, items, lineLength)` | Same as above, for a `List<string>`. |

```
********************************************************************************
* Hello                                                                        *
********************************************************************************
```

---

## Tests

The tests use xUnit v3 with Shouldly and run on **Microsoft.Testing.Platform** (`global.json` opts `dotnet test` into it).

- **`TestConsoleHelpers`** covers input parsing, ranges, retries, confirmation, end of input, and the box formatting and line lengths of output.
- **`TestConsoleAppProject`** covers menu navigation (actions, async, submenus, Back/Exit, error handling), menu rendering, and that DI resolves everything and discovers every demo.

Tests that redirect `Console.In`/`Out` derive from `ConsoleTestBase` and use `[Collection(ConsoleCollection.Name)]` so they never run in parallel with other tests.

```bash
dotnet test                                   # all tests
dotnet test --project TestConsoleHelpers      # one project
dotnet test --coverage                        # with code coverage
```
