using System.Collections.Generic;
using COMMON.ENUMS;
using DTO;
using Microsoft.AspNetCore.Mvc;
using SIZE.SERVICE;

namespace ecommerce_youtube_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SizeController : ControllerBase
    {

        private readonly ISizeService _sizeService;

        public SizeController(ISizeService sizeService)
        {
            _sizeService = sizeService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SizeDto>>> GetSizes()
        {
            var result = await _sizeService.GetAllSizesAsync();

            if (result.StatusCode == ResponseStatusCode.Success)
                return Ok(result);

            if (result.StatusCode == ResponseStatusCode.InternalServerError)
                return StatusCode((int)result.StatusCode, result.Message);

            return StatusCode((int)result.StatusCode, result.Message);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SizeDto>> GetSize(int id)
        {
            var result = await _sizeService.GetSizeByIdAsync(id);
            if (result.StatusCode == ResponseStatusCode.Success)
                return Ok(result);

            if (result.StatusCode == ResponseStatusCode.InternalServerError)
                return StatusCode((int)result.StatusCode, result.Message);

            return StatusCode((int)result.StatusCode, result.Message);
        }

        [HttpPost]
        public async Task<ActionResult<SizeDto>> CreateSize(SizeDto size)
        {
            var result = await _sizeService.CreateSizeAsync(size);
            if (result.StatusCode == ResponseStatusCode.Success)
                return Ok(result);

            if (result.StatusCode == ResponseStatusCode.InternalServerError)
                return StatusCode((int)result.StatusCode, result.Message);

            return StatusCode((int)result.StatusCode, result.Message);
        }

        [HttpPut("")]
        public async Task<IActionResult> UpdateSize( SizeDto size)
        {
            var result = await _sizeService.UpdateSizeAsync(size);

            if (result.StatusCode == ResponseStatusCode.Success)
                return Ok(result);

            if (result.StatusCode == ResponseStatusCode.InternalServerError)
                return StatusCode((int)result.StatusCode, result.Message);

            return StatusCode((int)result.StatusCode, result.Message);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSize(int id)
        {
            var result = await _sizeService.DeleteSizeAsync(id);
            if (result.StatusCode == ResponseStatusCode.Success)
                return Ok(result);

            if (result.StatusCode == ResponseStatusCode.InternalServerError)
                return StatusCode((int)result.StatusCode, result.Message);

            return StatusCode((int)result.StatusCode, result.Message);
        }
    }
}
