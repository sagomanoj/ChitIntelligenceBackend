using Microsoft.AspNetCore.Mvc;
using Backend.Models;
using Backend.Services;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChitsController : ControllerBase
{
    private readonly ChitService _chitService;

    public ChitsController(ChitService chitService)
    {
        _chitService = chitService;
    }

    [HttpGet]
    public IActionResult GetAll() => Ok(_chitService.GetAll());

    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        var chit = _chitService.GetById(id);
        return chit == null ? NotFound() : Ok(chit);
    }

    [HttpPost]
    public IActionResult Create(Chit chit)
    {
        var created = _chitService.Create(chit);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPost("{id}/terms")]
    public IActionResult AddTerm(Guid id, ChitTerm term)
    {
        try
        {
            var created = _chitService.AddTerm(id, term);
            return Created($"api/chits/{id}/terms/{created.Id}", created);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{id}/terms")]
    public IActionResult GetTerms(Guid id) => Ok(_chitService.GetTerms(id));
}