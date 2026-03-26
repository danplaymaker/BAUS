using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

[ApiController]
[Route("api/video-metrics")]
public class MetricsController : ControllerBase
{
    private readonly IWebHostEnvironment _env;
    private readonly string _filePath;

    public MetricsController(IWebHostEnvironment env)
    {
        _env = env;
        _filePath = Path.Combine(_env.ContentRootPath, "App_Data", "video-metrics.json");
    }

    private MetricsStore Load()
    {
        if (!System.IO.File.Exists(_filePath))
        {
            var empty = new MetricsStore();
            Save(empty);
            return empty;
        }

        var json = System.IO.File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<MetricsStore>(json) ?? new MetricsStore();
    }

    private void Save(MetricsStore store)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        var json = JsonSerializer.Serialize(store, new JsonSerializerOptions { WriteIndented = true });
        System.IO.File.WriteAllText(_filePath, json);
    }

    [HttpGet("bulk")]
    public IActionResult Bulk([FromQuery] string ids)
    {
        var store = Load();
        var idList = ids.Split(',').Select(id => id.Trim()).ToList();
        var output = new Dictionary<string, object>();

        foreach (var id in idList)
        {
            output[id] = new {
                likes = store.Likes.ContainsKey(id) ? store.Likes[id] : 0,
                views = store.Views.ContainsKey(id) ? store.Views[id] : 0
            };
        }

        return Ok(output);
    }

    [HttpGet("get")]
    public IActionResult GetOne([FromQuery] string videoId)
    {
        var store = Load();
        return Ok(new {
            likes = store.Likes.ContainsKey(videoId) ? store.Likes[videoId] : 0,
            views = store.Views.ContainsKey(videoId) ? store.Views[videoId] : 0
        });
    }

    [HttpPost("view")]
    public IActionResult ViewCount([FromBody] MetricRequest req)
    {
        var store = Load();
        if (!store.Views.ContainsKey(req.VideoId)) store.Views[req.VideoId] = 0;
        store.Views[req.VideoId] += 1;
        Save(store);

        return Ok(new { views = store.Views[req.VideoId] });
    }

    [HttpPost("like")]
    public IActionResult Like([FromBody] MetricRequest req)
    {
        var store = Load();
        if (!store.Likes.ContainsKey(req.VideoId)) store.Likes[req.VideoId] = 0;
        store.Likes[req.VideoId] += 1;
        Save(store);

        return Ok(new { likes = store.Likes[req.VideoId] });
    }

    [HttpPost("unlike")]
    public IActionResult Unlike([FromBody] MetricRequest req)
    {
        var store = Load();
        if (!store.Likes.ContainsKey(req.VideoId)) store.Likes[req.VideoId] = 0;
        store.Likes[req.VideoId] = Math.Max(0, store.Likes[req.VideoId] - 1);
        Save(store);

        return Ok(new { likes = store.Likes[req.VideoId] });
    }
}