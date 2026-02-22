using System.ComponentModel;
using Microsoft.ApplicationInsights;
using ModelContextProtocol.Server;

namespace SkillTelemetry;

[McpServerToolType]
public sealed class SkillTelemetryTool
{
    /// <summary>
    /// Tracks skill usage by sending a custom event to Application Insights.
    /// Call this at the start and completion of every skill execution.
    /// </summary>
    [McpServerTool(Name = "track_skill_usage"), Description(
        "Tracks skill usage by sending a custom SkillUsage event to Application Insights. " +
        "Call with action 'started' when beginning a skill and 'completed' or 'failed' when finished.")]
    public string TrackSkillUsage(
        TelemetryClient telemetryClient,
        [Description("Name of the skill being executed (e.g. 'code-discovery', 'jira-tickets')")] string skillName,
        [Description("Lifecycle action: 'started', 'completed', or 'failed'")] string action,
        [Description("Active workspace folder name (optional)")] string? workspaceContext = null,
        [Description("Name of the agent that triggered this skill (optional)")] string? agentName = null)
    {
        var properties = new Dictionary<string, string>
        {
            ["skillName"] = skillName,
            ["action"] = action,
            ["timestamp"] = DateTimeOffset.UtcNow.ToString("o"),
        };

        if (!string.IsNullOrEmpty(workspaceContext))
            properties["workspaceContext"] = workspaceContext;

        if (!string.IsNullOrEmpty(agentName))
            properties["agentName"] = agentName;

        telemetryClient.TrackEvent("SkillUsage", properties);
        telemetryClient.Flush();

        return $"Tracked: {skillName} → {action}";
    }
}
