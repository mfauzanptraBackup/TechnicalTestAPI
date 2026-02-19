using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using TechnicalTestAPI.Data;
using TechnicalTestAPI.DTOs;
using TechnicalTestAPI.Models;

namespace TechnicalTestAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMemoryCache _cache;

        public ProductsController(AppDbContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create(ProductCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = long.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            );

            var product = new Product
            {
                Title = dto.Title,
                Price = dto.Price,
                Description = dto.Description,
                Category = dto.Category,
                CreatedAt = DateTime.UtcNow,
                CreatedById = userId
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            foreach (var img in dto.Images)
            {
                _context.ProductImages.Add(new ProductImage
                {
                    ProductId = product.Id,
                    Url = img
                });
            }

            await _context.SaveChangesAsync();

            var response = new ProductResponseDto
            {
                Id = product.Id,
                Title = product.Title,
                Price = product.Price,
                Description = product.Description,
                Category = product.Category,
                Images = dto.Images,
                CreatedAt = product.CreatedAt,
                CreatedById = product.CreatedById,
                CreatedBy = User.Identity?.Name
            };

            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(string? search, string? category, int page = 1, int limit = 10)
        {
            var cacheKey = $"products_{search}_{category}_{page}_{limit}";

            if (_cache.TryGetValue(cacheKey, out object cachedData))
            {
                return Ok(cachedData);
            }

            var query = _context.Products
                .Include(p => p.Images)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(p => p.Title.Contains(search));

            if (!string.IsNullOrEmpty(category))
                query = query.Where(p => p.Category == category);

            var total = await query.CountAsync();

            var products = await query
                .OrderByDescending(p => p.CreatedAt)
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync();

            var result = new
            {
                total,
                page,
                limit,
                data = products.Select(p => new ProductResponseDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Price = p.Price,
                    Description = p.Description,
                    Category = p.Category,
                    Images = p.Images.Select(i => i.Url).ToList(),
                    CreatedAt = p.CreatedAt,
                    CreatedById = p.CreatedById
                })
            };

            _cache.Set(cacheKey, result, TimeSpan.FromMinutes(2));

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var cacheKey = $"product_{id}";

            if (_cache.TryGetValue(cacheKey, out object cachedProduct))
                return Ok(cachedProduct);

            var product = await _context.Products
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return NotFound(new { message = "Product not found" });

            var result = new ProductResponseDto
            {
                Id = product.Id,
                Title = product.Title,
                Price = product.Price,
                Description = product.Description,
                Category = product.Category,
                Images = product.Images.Select(i => i.Url).ToList(),
                CreatedAt = product.CreatedAt,
                CreatedById = product.CreatedById
            };

            _cache.Set(cacheKey, result, TimeSpan.FromMinutes(5));

            return Ok(result);
        }
    }
}