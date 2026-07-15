using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductManagement.Application.DTOs;
using ProductManagement.Application.DTOs.Product;
using ProductManagement.Application.Services.Interfaces;

namespace ProductManagement.API.Controllers.V1
{

    [ApiController]
    [Authorize]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IValidator<CreateProductRequest> _validator;
        private readonly ILogger<ProductsController> _logger;
        public ProductsController(IProductService productService,
                                  IValidator<CreateProductRequest> validator,
                                  ILogger<ProductsController> logger)
        {
            _productService = productService;
            _validator = validator;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _productService.GetAllAsync();

            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _productService.GetByIdAsync(id);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> Create(CreateProductRequest request)
        {
            var validationResult = await _validator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var id = await _productService.CreateAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { id },
                new { Id = id });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateProductRequest request)
        {
            var updated = await _productService.UpdateAsync(id, request);

            if (!updated)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _productService.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search(string? keyword)
        {
            var result = await _productService.SearchAsync(keyword);

            return Ok(result);
        }

        [HttpGet("paged")]
        public async Task<IActionResult> Paged(
            int pageNumber = 1,
            int pageSize = 10)
        {
            var result = await _productService
                .GetPagedAsync(pageNumber, pageSize);

            return Ok(result);
        }
    }
}
