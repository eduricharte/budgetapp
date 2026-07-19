using BudgetApp.Application.DTOs;
using BudgetApp.Application.Interfaces;
using BudgetApp.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BudgetApp.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryRepository _categoryRepo;

    public CategoriesController(ICategoryRepository categoryRepo) => _categoryRepo = categoryRepo;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAll(CancellationToken ct)
    {
        var categorias = await _categoryRepo.GetActiveAsync(ct);
        return Ok(categorias.Select(ToDto));
    }

    [HttpPost]
    public async Task<ActionResult<CategoryDto>> Create([FromBody] CreateCategoryRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var category = new Category
        {
            Nombre = request.Nombre,
            Prioridad = request.Prioridad,
            Orden = request.Orden,
            MontoObjetivo = request.MontoObjetivo
        };

        await _categoryRepo.AddAsync(category, ct);
        return Ok(ToDto(category));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] CreateCategoryRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var category = await _categoryRepo.GetByIdAsync(id, ct);
        if (category is null) return NotFound();

        category.Nombre = request.Nombre;
        category.Prioridad = request.Prioridad;
        category.Orden = request.Orden;
        category.MontoObjetivo = request.MontoObjetivo;

        await _categoryRepo.UpdateAsync(category, ct);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _categoryRepo.DeleteAsync(id, ct);
        return NoContent();
    }

    private static CategoryDto ToDto(Category c) => new()
    {
        Id = c.Id,
        Nombre = c.Nombre,
        Prioridad = c.Prioridad,
        Orden = c.Orden,
        MontoObjetivo = c.MontoObjetivo
    };
}
