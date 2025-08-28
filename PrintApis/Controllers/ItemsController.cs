using Microsoft.AspNetCore.Mvc;

namespace PrintApis.Controllers;

[ApiController]
[Route("[controller]")]
public class ItemsController : ControllerBase
{
    private static readonly string[] Summaries = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };

    private readonly ILogger<ItemsController> _logger;

    public ItemsController(ILogger<ItemsController> logger)
    {
        _logger = logger;
    }

    [HttpGet(Name = "GetItems")]
    public IEnumerable<Item> Get()
    {
        return Summaries.Select(summary => new Item
        {
            Name = summary,
            Description = summary + " description"
        });
    }
}
