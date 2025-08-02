using CleanArchitectureDemo.Application.Interfaces;
using CleanArchitectureDemo.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitectureDemo.MVC.Controllers;

public class ProductController : Controller
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    public async Task<IActionResult> Index()
    {
        var products = await _productService.GetAllAsync();
        return View(products);
    }

    public IActionResult Create() => View();

    [HttpPost]
    public async Task<IActionResult> Create(ProductDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        await _productService.AddAsync(dto);
        return RedirectToAction(nameof(Index));
    }
}
