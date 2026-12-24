using System;
using System.Collections.Generic;
using System.Text;
using ShopSphere.Application.DTOs;

namespace ShopSphere.Application.Interfaces
{
    public interface ICategoryService
    {
        Task<List<CategoryDtos>> GetAllAsync();
        Task<CategoryDtos?> GetByIdAsync(int id);
        Task<CategoryDtos> CreateAsync(SaveCategoryDto dto);
        Task<bool> UpdateAsync(int id, SaveCategoryDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
