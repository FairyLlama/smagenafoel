using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace TEMPLATE.Controllers;

[ApiController]
[Route("api/[controller]")]

public abstract class ApiControllerBase : ControllerBase
{
   private ISender _Mediator = null!;
   protected ISender Mediator => _Mediator ??= HttpContext.RequestServices.GetRequiredService<ISender>();
}