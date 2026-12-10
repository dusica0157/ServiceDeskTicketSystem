namespace ServiceDesk.Api.Controllers;

using ServiceDesk.Api.DTOs.Categories;
using Microsoft.AspNetCore.Mvc;
using ServiceDesk.Api.Services.Interfaces;
using ServiceDesk.Api.Enums;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/categories")]
[Authorize]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;
    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }
    [HttpGet]
    public async Task<IActionResult> GetAllCategories()
    {
        var categories = await _categoryService.GetAllCategoriesAsync();
        return Ok(categories);
    }
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> CreateCategory(CreateCategoryDto dto)
    {
        var response = await _categoryService.CreateCategoryAsync(dto);
        return Ok(response);
    }
    [Authorize(Roles = "Admin")]
    [HttpPut("{categoryId}")]
    public async Task<IActionResult> UpdateCategory(int categoryId, UpdateCategoryDto dto)
    {
        var response = await _categoryService.UpdateCategoryAsync(categoryId, dto);
        if (response == null)
        {
            return NotFound();
        }
        return Ok(response);
    }
    [Authorize(Roles = "Admin")]
    [HttpDelete("{categoryId}")]
    public async Task<IActionResult> DeleteCategory(int categoryId)
    {
        var response = await _categoryService.DeleteCategoryAsync(categoryId);
        if (response == CategoryDeleteResult.NotFound)
        {
            return NotFound();
        }
        if (response == CategoryDeleteResult.HasTickets)
        {
            return Conflict();
        }
        return NoContent();
    }
}