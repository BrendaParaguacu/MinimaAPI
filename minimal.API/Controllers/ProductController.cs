using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using minimal.Application.Services;

namespace minimal.API.Controllers;

[ApiController]
[Route("api/products")]
[Authorize] // 🔥 exige token
public class ProductController(ProductService productService) : ControllerBase
{
    private readonly ProductService _productService = productService;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductRequest request)
    {
        var id = await _productService.Create(request.Name);

        return Ok(new { id });
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var products = _productService.GetAll();

        return Ok(products);
    }
}

public record CreateProductRequest(string Name);