using FluentAssertions;
using Moq;
using ProductManagement.Application.DTOs.Product;
using ProductManagement.Application.Interfaces;
using ProductManagement.Application.Services.Implementations;
using ProductManagement.Domain.Entities;
using Xunit;

namespace ProductManagement.Application.Tests.Services
{
    public class ProductServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IProductRepository> _productRepositoryMock;
        private readonly ProductService _service;

        public ProductServiceTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _productRepositoryMock = new Mock<IProductRepository>();

            _unitOfWorkMock
                .Setup(x => x.Products)
                .Returns(_productRepositoryMock.Object);

            _service = new ProductService(_unitOfWorkMock.Object);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnProducts()
        {
            // Arrange
            var products = new List<Product>
            {
                new Product
                {
                    Id = 1,
                    ProductName = "Laptop",
                    CreatedBy = "Admin",
                    CreatedOn = DateTime.UtcNow
                },
                new Product
                {
                    Id = 2,
                    ProductName = "Mouse",
                    CreatedBy = "Admin",
                    CreatedOn = DateTime.UtcNow
                }
            };

            _productRepositoryMock
                .Setup(x => x.GetAllAsync())
                .ReturnsAsync(products);

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            result.Should().HaveCount(2);
            result.First().ProductName.Should().Be("Laptop");
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnProduct_WhenExists()
        {
            // Arrange
            var product = new Product
            {
                Id = 1,
                ProductName = "Laptop",
                CreatedBy = "Admin",
                CreatedOn = DateTime.UtcNow
            };

            _productRepositoryMock
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(product);

            // Act
            var result = await _service.GetByIdAsync(1);

            // Assert
            result.Should().NotBeNull();
            result!.Id.Should().Be(1);
            result.ProductName.Should().Be("Laptop");
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenNotFound()
        {
            // Arrange
            _productRepositoryMock
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync((Product?)null);

            // Act
            var result = await _service.GetByIdAsync(1);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task CreateAsync_ShouldCreateProduct()
        {
            // Arrange
            var request = new CreateProductRequest
            {
                ProductName = "Keyboard",
                CreatedBy = "Admin",
            };

            _productRepositoryMock
                .Setup(x => x.ExistsAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Product, bool>>>()))
                .ReturnsAsync(false);

            _unitOfWorkMock
                .Setup(x => x.SaveChangesAsync())
                .ReturnsAsync(1);

            // Act
            var id = await _service.CreateAsync(request);

            // Assert
            _productRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Product>()), Times.Once);

            _unitOfWorkMock.Verify(x => x.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_ShouldThrowException_WhenDuplicateProduct()
        {
            // Arrange
            var request = new CreateProductRequest
            {
                ProductName = "Laptop",
                CreatedBy = "Admin"
            };

            _productRepositoryMock
                .Setup(x => x.ExistsAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Product, bool>>>()))
                .ReturnsAsync(true);

            // Act
            Func<Task> action = async () => await _service.CreateAsync(request);

            // Assert
            await action.Should().ThrowAsync<Exception>()
                .WithMessage("Product already exists.");
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnFalse_WhenProductNotFound()
        {
            _productRepositoryMock
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync((Product?)null);

            var result = await _service.DeleteAsync(1);

            result.Should().BeFalse();
        }

        [Fact]
        public async Task DeleteAsync_ShouldDeleteProduct()
        {
            var product = new Product
            {
                Id = 1,
                ProductName = "Laptop"
            };

            _productRepositoryMock
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(product);

            _unitOfWorkMock
                .Setup(x => x.SaveChangesAsync())
                .ReturnsAsync(1);

            var result = await _service.DeleteAsync(1);

            result.Should().BeTrue();

            _productRepositoryMock.Verify(x => x.Delete(product), Times.Once);

            _unitOfWorkMock.Verify(x => x.SaveChangesAsync(), Times.Once);
        }
    }
}