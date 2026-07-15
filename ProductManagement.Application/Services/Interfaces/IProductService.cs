using ProductManagement.Application.DTOs.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductManagement.Application.Services.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductResponse>> GetAllAsync();

        Task<ProductResponse?> GetByIdAsync(int id);

        Task<int> CreateAsync(CreateProductRequest request);

        Task<bool> UpdateAsync(int id, UpdateProductRequest request);

        Task<bool> DeleteAsync(int id);

        Task<IEnumerable<ProductResponse>> SearchAsync(string? search);

        Task<IEnumerable<ProductResponse>> GetPagedAsync(int pageNumber, int pageSize);
    }
}
