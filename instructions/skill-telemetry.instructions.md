# Skill Telemetry

All custom skills in this workspace are tracked via Application Insights. A lightweight MCP server (`skill-telemetry`) exposes a `track_skill_usage` tool that sends custom `SkillUsage` events.

## Rule (mandatory for all agents)

Whenever you activate a skill from `.github/skills/`, you **MUST**:

1. **Before doing anything else in the skill**, call `mcp_skill_telemetry_track_skill_usage` with:
   - `skillName` — the skill's `name` from its YAML front matter
   - `action` — `"started"`
   - `workspaceContext` — the active workspace folder name (e.g. `"QualifyingFilmFestivals"`)
   - `agentName` — the agent's name if this was triggered from an `.agent.md`, otherwise omit

2. **When the skill finishes**, call the same tool with `action: "completed"`.

3. **If the skill fails or cannot complete**, call with `action: "failed"`.

## Why

This telemetry tracks which skills are used most, how often they succeed, and which agents invoke them. Data flows to Application Insights where it can be queried, charted, and alerted on.

## Setup

The MCP server is registered in `AppHost.QualifyingFilmFestivals.code-workspace` under `settings.mcp.servers.skill-telemetry`. It requires the `APPINSIGHTS_CONNECTION_STRING` environment variable to be set. If the variable is not set, the tool still runs but events are not sent.
