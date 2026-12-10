using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Yomimono.Api.Extensions;
using Yomimono.Application.Comics.Commands;
using Yomimono.Application.Comics.DTOs;
using Yomimono.Application.Comics.Queries;
using Yomimono.Application.Common;

namespace Yomimono.Api.Controllers;

/// <summary>Catálogo de HQ: HQs avulsas e edições contidas nos encadernados do usuário.</summary>
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ComicsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? searchTerm,
        [FromQuery] string? source,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        if (pageSize > 100)
            return BadRequest(Result<object>.Failure("O tamanho da página não pode exceder 100 itens."));

        var result = await mediator.Send(new GetAllComicsQuery(User.GetUserId(), searchTerm, source, page, pageSize));
        return result.Valid ? Ok(result) : BadRequest(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await mediator.Send(new GetComicByIdQuery(id, User.GetUserId()));
        return ToResponse(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateComicDto dto)
    {
        var result = await mediator.Send(new CreateComicCommand(dto, User.GetUserId()));
        if (!result.Valid)
            return BadRequest(result);
        return CreatedAtAction(nameof(GetById), new { id = result.Data?.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateComicDto dto)
    {
        var result = await mediator.Send(new UpdateComicCommand(id, dto, User.GetUserId()));
        return ToResponse(result);
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateComicStatusDto dto)
    {
        var result = await mediator.Send(new UpdateComicStatusCommand(id, dto, User.GetUserId()));
        return ToResponse(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await mediator.Send(new DeleteComicCommand(id, User.GetUserId()));
        return ToResponse(result);
    }

    private ObjectResult ToResponse<T>(Result<T> result) =>
        StatusCode(result.Valid ? StatusCodes.Status200OK : (int)result.StatusCode, result);
}
