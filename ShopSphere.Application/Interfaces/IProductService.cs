using System;
using System.Collections.Generic;
using System.Text;
using ShopSphere.Application.DTOs;

namespace ShopSphere.Application.Interfaces
{
    public interface IProductService
    {
        Task<PagedResult<ProductDtos>> GetAllAsync(ProductQuery query);
        Task<ProductDtos?> GetByIdAsync(int id);
        Task<ProductDtos> CreateAsync(SaveProductDto dto);
        Task<bool> UpdateAsync(int id, SaveProductDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
