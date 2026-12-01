using Microsoft.AspNetCore.Mvc;

namespace ContosoUniversity.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
}