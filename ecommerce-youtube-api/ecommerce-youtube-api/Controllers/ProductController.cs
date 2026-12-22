using COMMON.ENUMS;
using DTO;
using Microsoft.AspNetCore.Mvc;
using PRODUCT;

namespace ecommerce_youtube_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {

        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts(
            [FromQuery] int page = 1,
            [FromQuery] int take = 10,
            [FromQuery] string colors = "",
            [FromQuery] string sizes = "",
            [FromQuery] string categories = "",
            [FromQuery] string brands = "")
        {
            // Convertir les chaînes séparées par des virgules en listes d'IDs
            var colorIds = !string.IsNullOrEmpty(colors)
                ? colors.Split(',').Select(int.Parse).ToList()
                : null;
            var sizeIds = !string.IsNullOrEmpty(sizes)
                ? sizes.Split(',').Select(int.Parse).ToList()
                : null;
            var categoryIds = !string.IsNullOrEmpty(categories)
                ? categories.Split(',').Select(int.Parse).ToList()
                : null;
            var brandIds = !string.IsNullOrEmpty(brands)
                ? brands.Split(',').Select(int.Parse).ToList()
                : null;

            var result = await _productService.GetAllProductsAsync(page, take, colorIds, sizeIds, categoryIds, brandIds);

            if (result.StatusCode == ResponseStatusCode.Success)
                return Ok(result);

            if (result.StatusCode == ResponseStatusCode.InternalServerError)
                return StatusCode((int)result.StatusCode, result.Message);

            return StatusCode((int)result.StatusCode, result.Message);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProduct(int id)
        {
            var result = await _productService.GetProductByIdAsync(id);
            if (result.StatusCode == ResponseStatusCode.Success)
                return Ok(result);

            if (result.StatusCode == ResponseStatusCode.InternalServerError)
                return StatusCode((int)result.StatusCode, result.Message);

            return StatusCode((int)result.StatusCode, result.Message);
        }

        [HttpPost]
        public async Task<ActionResult<ProductDto>> CreateProduct(ProductDto product)
        {
            var result = await _productService.CreateProductAsync(product);
            if (result.StatusCode == ResponseStatusCode.Success)
                return Ok(result);

            if (result.StatusCode == ResponseStatusCode.InternalServerError)
                return StatusCode((int)result.StatusCode, result.Message);

            return StatusCode((int)result.StatusCode, result.Message);
        }

        [HttpPut("")]
        public async Task<IActionResult> UpdateProduct(ProductDto product)
        {
            var result = await _productService.UpdateProductAsync(product);

            if (result.StatusCode == ResponseStatusCode.Success)
                return Ok(result);

            if (result.StatusCode == ResponseStatusCode.InternalServerError)
                return StatusCode((int)result.StatusCode, result.Message);

            return StatusCode((int)result.StatusCode, result.Message);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var result = await _productService.DeleteProductAsync(id);
            if (result.StatusCode == ResponseStatusCode.Success)
                return Ok(result);

            if (result.StatusCode == ResponseStatusCode.InternalServerError)
                return StatusCode((int)result.StatusCode, result.Message);

            return StatusCode((int)result.StatusCode, result.Message);
        }
    }
}
