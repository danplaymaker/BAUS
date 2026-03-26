public class MetricRequest
{
    public string VideoId { get; set; }
}

public class MetricsStore
{
    public Dictionary<string, int> Likes { get; set; } = new();
    public Dictionary<string, int> Views { get; set; } = new();
}
