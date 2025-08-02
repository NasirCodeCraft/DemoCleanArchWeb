using CleanArchitectureDemo.Application.DTOs;
using CleanArchitectureDemo.Application.Interfaces;
using CleanArchitectureDemo.Domain.Entities;
using CleanArchitectureDemo.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitectureDemo.Infrastructure.Repositories;
public class ProductService : IProductService
{
    private readonly AppDbContext _context;
    public ProductService(AppDbContext context) => _context = context;

    public async Task<IEnumerable<ProductDto>> GetAllAsync() =>
        await _context.Products.Select(p => new ProductDto { Id = p.Id, Name = p.Name, Price = p.Price }).ToListAsync();

    public async Task<ProductDto> GetByIdAsync(int id)
    {
        var p = await _context.Products.FindAsync(id);
        return p == null ? null : new ProductDto { Id = p.Id, Name = p.Name, Price = p.Price };
    }

    public async Task<ProductDto> AddAsync(ProductDto dto)
    {
        var entity = new Product { Name = dto.Name, Price = dto.Price };
        _context.Products.Add(entity);
        await _context.SaveChangesAsync();
        dto.Id = entity.Id;
        return dto;
    }
}