using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using ShopSphere.Application.DTOs;
using ShopSphere.Application.Interfaces;
using ShopSphere.Domain.Entities;
using ShopSphere.Infrastructure.Data;
using ShopSphere.Application.Exceptions;

namespace ShopSphere.Infrastructure.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _db;

        public CategoryService(AppDbContext db) => _db = db;

        public async Task<List<CategoryDtos>> GetAllAsync() =>
            await _db.Categories
                .OrderBy(c => c.Name)
                .Select(c => new CategoryDtos { Id = c.Id, Name = c.Name, Description = c.Description })
                .ToListAsync();

        public async Task<CategoryDtos?> GetByIdAsync(int id) =>
            await _db.Categories
                .Where(c => c.Id == id)
                .Select(c => new CategoryDtos { Id = c.Id, Name = c.Name, Description = c.Description })
                .FirstOrDefaultAsync();

        public async Task<CategoryDtos> CreateAsync(SaveCategoryDto dto)
        {
            var category = new Category { Name = dto.Name, Description = dto.Description };
            _db.Categories.Add(category);
            await _db.SaveChangesAsync();
            return new CategoryDtos { Id = category.Id, Name = category.Name, Description = category.Description };
        }

        public async Task<bool> UpdateAsync(int id, SaveCategoryDto dto)
        {
            var category = await _db.Categories.FindAsync(id);
            if (category is null) return false;

            category.Name = dto.Name;
            category.Description = dto.Description;
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var category = await _db.Categories.FindAsync(id);
            if (category is null) return false;

            if (await _db.Products.AnyAsync(p => p.CategoryId == id))
                throw new BusinessRuleException("Cannot delete a category that still has products.");

            _db.Categories.Remove(category);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
