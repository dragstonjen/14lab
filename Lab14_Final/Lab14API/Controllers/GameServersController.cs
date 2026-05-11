using Microsoft.AspNetCore.Mvc;
[ApiController]
[Route("api/[controller]")]
public class GameServersController : ControllerBase {
    private readonly GameService _service;
    public GameServersController(GameService service) => _service = service;
    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await _service.GetServersAsync());
}