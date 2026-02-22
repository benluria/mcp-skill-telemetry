# Contributing to MCP Skill Telemetry

Thank you for your interest in contributing! This document provides guidelines for contributions.

## Code of Conduct

Be respectful, inclusive, and constructive in all interactions.

## How to Contribute

### Reporting Bugs

1. Check if the bug is already reported in [Issues](https://github.com/YOUR_USERNAME/mcp-skill-telemetry/issues)
2. If not, create a new issue with:
   - Clear title
   - Description of the problem
   - Steps to reproduce
   - Expected vs actual behavior
   - Environment details (.NET version, OS, VS Code version)

### Suggesting Features

1. Open an issue with the `enhancement` label
2. Describe the feature and why it would be useful
3. Provide examples of how it would work

### Pull Requests

1. **Fork** the repository
2. **Create a branch** for your feature:
   ```bash
   git checkout -b feature/your-feature-name
   ```
3. **Make your changes** following the coding guidelines below
4. **Test** your changes:
   ```bash
   dotnet build
   dotnet run
   ```
5. **Commit** with a clear message:
   ```bash
   git commit -m "Add feature: description"
   ```
6. **Push** to your fork:
   ```bash
   git push origin feature/your-feature-name
   ```
7. **Create a Pull Request** on GitHub

## Coding Guidelines

### C# Style

- Follow [Microsoft C# Coding Conventions](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions)
- Use `readonly` for fields that don't change
- Use `var` only when the type is obvious
- Prefer expression-bodied members when appropriate
- Add XML documentation comments for public APIs

### Example

```csharp
/// <summary>
/// Tracks skill usage events.
/// </summary>
/// <param name="skillName">The name of the skill</param>
/// <param name="action">The lifecycle action</param>
/// <returns>Confirmation message</returns>
public string TrackSkillUsage(string skillName, string action)
{
    // Implementation
}
```

### Project Structure

```
├── Program.cs              # MCP server host setup
├── SkillTelemetryTool.cs   # Tool implementation
├── SkillTelemetry.csproj   # Project file
├── README.md               # Main documentation
├── LICENSE                 # MIT license
├── docs/                   # Documentation
│   ├── CONFIGURATION.md
│   ├── QUICKSTART.md
│   └── skill-telemetry.instructions.md
└── examples/               # Usage examples
    ├── vscode-settings.json
    └── SKILL_INTEGRATION.md
```

### Adding a New Tool

1. Add method to `SkillTelemetryTool.cs`
2. Decorate with `[McpServerTool]` attribute
3. Add XML documentation
4. Update README.md with the new tool
5. Add usage examples in `examples/`

Example:

```csharp
/// <summary>
/// New tool description.
/// </summary>
[McpServerTool(Name = "new_tool"), Description("Tool description")]
public string NewTool(
    [Description("Parameter description")] string parameter)
{
    // Implementation
    return "result";
}
```

## Testing

### Manual Testing

```bash
# Build
dotnet build

# Run the server
dotnet run

# Test with environment variable
APPINSIGHTS_CONNECTION_STRING="your-connection-string" dotnet run
```

### Future: Automated Tests

We welcome contributions that add unit tests! Ideal framework: xUnit.

```bash
# Proposed structure
tests/
  SkillTelemetry.Tests/
    SkillTelemetryToolTests.cs
```

## Documentation

When adding features:

1. Update `README.md` with new functionality
2. Add examples to `examples/`
3. Update relevant docs in `docs/`
4. Add comments to code where helpful

## Release Process

(For maintainers)

1. Update version in `SkillTelemetry.csproj`
2. Update `CHANGELOG.md` (if exists)
3. Create a git tag: `git tag v1.0.0`
4. Push tag: `git push origin v1.0.0`
5. Create GitHub release with notes

## Questions?

Open a [Discussion](https://github.com/YOUR_USERNAME/mcp-skill-telemetry/discussions) or [Issue](https://github.com/YOUR_USERNAME/mcp-skill-telemetry/issues).

---

Thank you for contributing! 🎉
