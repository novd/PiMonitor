using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PiMonitor.Api.src.Features.GetLive;

public sealed record GetLiveRequest(
    TimeSpan? Interval = null,
    bool IncludeIdleBreakdown = false);

public sealed record LiveSample(
    DateTimeOffset Timestamp,
    double CpuTotal,
    double RamUsedMb,
    double RamTotalMb,
    double RamUsedPercent,
    double? CpuTempCelsius,
    double? GpuTempCelsius,
    double? SocTempCelsius);

internal static class LiveSse
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public static string FormatEvent(object payload, string? eventName = null, string? id = null)
    {
        var json = JsonSerializer.Serialize(payload, JsonOptions);
        var sb = new StringBuilder();

        if (string.IsNullOrEmpty(id) == false)
            sb.Append("id: ").AppendLine(id);
        if (string.IsNullOrEmpty(eventName) == false)
            sb.Append("event: ").AppendLine(eventName);
        foreach (var line in json.Split('\n'))
            sb.Append("data: ").AppendLine(line);

        sb.AppendLine();
        return sb.ToString();
    }
}


