using ImplementRabbitMQ.API.Abstractions;
using ImplementRabbitMQ.API.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ImplementRabbitMQ.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductController : ControllerBase
    {
        public readonly ILogger<ProductController> _logger;
        public readonly IProductService _productService;
        public ProductController(ILogger<ProductController> logger, IProductService productService)
        {
            _logger = logger;
            _productService = productService;
        }

        // POST: ProductController/Create
        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([FromBody] ProductsDTO productsDTO)
        {
            var result = await _productService.CreateProduct(productsDTO);

            if (result == null)
            {
                return BadRequest();
            }
            if (!result) // Fix: Check the boolean value directly instead of accessing a non-existent property.
            {
                return BadRequest();
            }

            return Ok();
        }
    }
}
