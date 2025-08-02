// Controllers/ProductController.cs
using CleanArchitectureDemo.Application.Interfaces;
using CleanArchitectureDemo.Application.DTOs;
using Microsoft.AspNetCore.MVC;

namespace CleanArchitectureDemo.WebAPI.Controllers;
[Route("api/[controller]")]
[ApiController]
public class ProductController : ControllerBase
{
    private readonly IProductService _service;
    public ProductController(IProductService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id) => Ok(await _service.GetByIdAsync(id));

    [HttpPost]
    public async Task<IActionResult> Post(ProductDto product) => Ok(await _service.AddAsync(product));
}
