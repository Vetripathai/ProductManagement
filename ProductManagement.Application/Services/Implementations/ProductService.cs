using ProductManagement.Application.DTOs.Product;
using ProductManagement.Application.Interfaces;
using ProductManagement.Application.Services.Interfaces;
using ProductManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductManagement.Application.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<ProductResponse>> GetAllAsync()
        {
            var products = await _unitOfWork.Products.GetAllAsync();

            return products.Select(MapToResponse);
        }

        public async Task<ProductResponse?> GetByIdAsync(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);

            return product == null ? null : MapToResponse(product);
        }

        public async Task<int> CreateAsync(CreateProductRequest request)
        {
            var exists = await _unitOfWork.Products
                .ExistsAsync(x => x.ProductName == request.ProductName);

            if (exists)
                throw new Exception("Product already exists.");

            var product = new Product
            {
                ProductName = request.ProductName,
                CreatedBy = request.CreatedBy,
                CreatedOn = DateTime.UtcNow
            };

            await _unitOfWork.Products.AddAsync(product);

            await _unitOfWork.SaveChangesAsync();

            return product.Id;
        }

        public async Task<bool> UpdateAsync(int id, UpdateProductRequest request)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);

            if (product == null)
                return false;

            product.ProductName = request.ProductName;
            product.ModifiedBy = request.ModifiedBy;
            product.ModifiedOn = DateTime.UtcNow;

            _unitOfWork.Products.Update(product);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);

            if (product == null)
                return false;

            _unitOfWork.Products.Delete(product);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<ProductResponse>> SearchAsync(string? search)
        {
            var products = await _unitOfWork.Products.SearchAsync(search);

            return products.Select(MapToResponse);
        }

        public async Task<IEnumerable<ProductResponse>> GetPagedAsync(int pageNumber, int pageSize)
        {
            var products = await _unitOfWork.Products.GetPagedAsync(pageNumber, pageSize);

            return products.Select(MapToResponse);
        }

        private static ProductResponse MapToResponse(Product product)
        {
            return new ProductResponse
            {
                Id = product.Id,
                ProductName = product.ProductName,
                CreatedBy = product.CreatedBy,
                CreatedOn = product.CreatedOn,
                ModifiedBy = product.ModifiedBy,
                ModifiedOn = product.ModifiedOn
            };
        }
    }
}
