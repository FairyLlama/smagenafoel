using Application.TEMPLATEExampleItem.Commands.CreateExampleItem;
using Microsoft.AspNetCore.Mvc;

namespace TEMPLATE.Controllers;

public class TEMPLATEExampleController : ApiControllerBase
{
    [HttpPost("[Action]")]
    public async Task<ActionResult<int>> Create(CreateExampleItemCommand command)
    {
        return await Mediator.Send(command);
    }
}