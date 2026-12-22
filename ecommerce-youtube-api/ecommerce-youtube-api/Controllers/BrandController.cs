using System.Collections.Generic;
using BRAND.SERVICE;
using COMMON.ENUMS;
using DTO;
using Microsoft.AspNetCore.Mvc;
using SIZE.SERVICE;

namespace ecommerce_youtube_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BrandController : ControllerBase
    {

        private readonly IBrandService _brandService;

        public BrandController(IBrandService brandService)
        {
            _brandService = brandService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BrandDto>>> GetBrands()
        {
            var result = await _brandService.GetAllBrandsAsync();

            if (result.StatusCode == ResponseStatusCode.Success)
                return Ok(result);

            if (result.StatusCode == ResponseStatusCode.InternalServerError)
                return StatusCode((int)result.StatusCode, result.Message);

            return StatusCode((int)result.StatusCode, result.Message);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BrandDto>> GetBrand(int id)
        {
            var result = await _brandService.GetBrandByIdAsync(id);
            if (result.StatusCode == ResponseStatusCode.Success)
                return Ok(result);

            if (result.StatusCode == ResponseStatusCode.InternalServerError)
                return StatusCode((int)result.StatusCode, result.Message);

            return StatusCode((int)result.StatusCode, result.Message);
        }

        [HttpPost]
        public async Task<ActionResult<BrandDto>> CreateBrand(BrandDto brand)
        {
            var result = await _brandService.CreateBrandAsync(brand);
            if (result.StatusCode == ResponseStatusCode.Success)
                return Ok(result);

            if (result.StatusCode == ResponseStatusCode.InternalServerError)
                return StatusCode((int)result.StatusCode, result.Message);

            return StatusCode((int)result.StatusCode, result.Message);
        }

        [HttpPut("")]
        public async Task<IActionResult> UpdateBrand( BrandDto brand)
        {
            var result = await _brandService.UpdateBrandAsync(brand);

            if (result.StatusCode == ResponseStatusCode.Success)
                return Ok(result);

            if (result.StatusCode == ResponseStatusCode.InternalServerError)
                return StatusCode((int)result.StatusCode, result.Message);

            return StatusCode((int)result.StatusCode, result.Message);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBrand(int id)
        {
            var result = await _brandService.DeleteBrandAsync(id);
            if (result.StatusCode == ResponseStatusCode.Success)
                return Ok(result);

            if (result.StatusCode == ResponseStatusCode.InternalServerError)
                return StatusCode((int)result.StatusCode, result.Message);

            return StatusCode((int)result.StatusCode, result.Message);
        }
    }
}
