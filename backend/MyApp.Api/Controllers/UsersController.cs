using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
namespace MyApp.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _svc;
    public UsersController(IUserService svc)=>_svc=svc;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserRequest request)
    {
        var user = await _svc.CreateAsync(request);
        return Ok(new { message="User created", user });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var user = await _svc.GetAsync(id);
        return user is null ? NotFound() : Ok(user);
    }
}