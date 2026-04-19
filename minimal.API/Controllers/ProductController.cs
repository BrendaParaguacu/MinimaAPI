using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using minimal.Application.Services;
using minimal.Domain.DTOs;
using minimal.Domain.Interfaces;

namespace minimal.API.Controllers;

[ApiController]
[Route("api/products")]
[Authorize] // 🔥 exige token
public class ProductController(IProductService productService) : ControllerBase
{
    private readonly IProductService _productService = productService;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductRequest request)
    {
        CreateProductDto dto = new(request.Name, request.Price);
        
        var id = await _productService.CreateAsync(dto);

        return Ok(new { id });
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var products = _productService.GetAll();

        return Ok(products);
    }
}

public record CreateProductRequest(string Name, decimal Price);