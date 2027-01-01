using System;
using System.Collections.Generic;
using System.Text;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using ShopSphere.Application.DTOs;
using ShopSphere.Application.Interfaces;
using ShopSphere.Domain.Entities;
using ShopSphere.Infrastructure.Data;
using ShopSphere.Application.Exceptions;

namespace ShopSphere.Infrastructure.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _db;

        public ProductService(AppDbContext db) => _db = db;

        private static readonly Expression<Func<Product, ProductDtos>> ToDto = p => new ProductDtos
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            StockQuantity = p.StockQuantity,
            ImageUrl = p.ImageUrl,
            IsActive = p.IsActive,
            CategoryId = p.CategoryId,
            CategoryName = p.Category.Name
        };

        public async Task<PagedResult<ProductDtos>> GetAllAsync(ProductQuery query)
        {
            var page = Math.Max(query.Page, 1);
            var pageSize = Math.Clamp(query.PageSize, 1, 50);

            var products = _db.Products.Where(p => p.IsActive);

            if (!string.IsNullOrWhiteSpace(query.Search))
                products = products.Where(p => p.Name.Contains(query.Search));

            if (query.CategoryId.HasValue)
                products = products.Where(p => p.CategoryId == query.CategoryId.Value);

            var total = await products.CountAsync();

            var items = await products
                .OrderBy(p => p.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(ToDto)
                .ToListAsync();

            return new PagedResult<ProductDtos>
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                TotalCount = total
            };
        }

        public async Task<ProductDtos?> GetByIdAsync(int id) =>
            await _db.Products
                .Where(p => p.Id == id && p.IsActive)
                .Select(ToDto)
                .FirstOrDefaultAsync();

        public async Task<ProductDtos> CreateAsync(SaveProductDto dto)
        {
            await EnsureCategoryExists(dto.CategoryId);

            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                StockQuantity = dto.StockQuantity,
                ImageUrl = dto.ImageUrl,
                CategoryId = dto.CategoryId
            };

            _db.Products.Add(product);

            if (dto.StockQuantity > 0)
            {
                _db.StockMovements.Add(new StockMovement
                {
                    Product = product,
                    Change = dto.StockQuantity,
                    Reason = "Initial stock"
                });
            }

            await _db.SaveChangesAsync();
            return (await GetByIdAsync(product.Id))!;
        }

        public async Task<bool> UpdateAsync(int id, SaveProductDto dto)
        {
            var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id && p.IsActive);
            if (product is null) return false;

            await EnsureCategoryExists(dto.CategoryId);

            var stockChange = dto.StockQuantity - product.StockQuantity;

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.StockQuantity = dto.StockQuantity;
            product.ImageUrl = dto.ImageUrl;
            product.CategoryId = dto.CategoryId;

            if (stockChange != 0)
            {
                _db.StockMovements.Add(new StockMovement
                {
                    ProductId = product.Id,
                    Change = stockChange,
                    Reason = "Manual adjustment"
                });
            }

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id && p.IsActive);
            if (product is null) return false;

            product.IsActive = false;
            await _db.SaveChangesAsync();
            return true;
        }

        private async Task EnsureCategoryExists(int categoryId)
        {
            if (!await _db.Categories.AnyAsync(c => c.Id == categoryId))
                throw new BusinessRuleException("Category does not exist.");
        }
    }
}
