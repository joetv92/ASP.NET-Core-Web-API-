using System.Collections.Generic;
using COMMON.ENUMS;
using DTO;
using Microsoft.AspNetCore.Mvc;
using PROMOTION;
using SIZE.SERVICE;

namespace ecommerce_youtube_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PromotionController : ControllerBase
    {

        private readonly IPromotionService _promotionService;

        public PromotionController(IPromotionService promotionService)
        {
            _promotionService = promotionService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PromotionDto>>> GetPromotions()
        {
            var result = await _promotionService.GetAllPromotionsAsync();

            if (result.StatusCode == ResponseStatusCode.Success)
                return Ok(result);

            if (result.StatusCode == ResponseStatusCode.InternalServerError)
                return StatusCode((int)result.StatusCode, result.Message);

            return StatusCode((int)result.StatusCode, result.Message);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PromotionDto>> GetPromotion(int id)
        {
            var result = await _promotionService.GetPromotionByIdAsync(id);
            if (result.StatusCode == ResponseStatusCode.Success)
                return Ok(result);

            if (result.StatusCode == ResponseStatusCode.InternalServerError)
                return StatusCode((int)result.StatusCode, result.Message);

            return StatusCode((int)result.StatusCode, result.Message);
        }

        [HttpPost]
        public async Task<ActionResult<PromotionDto>> CreatePromotion(PromotionDto promotion)
        {
            var result = await _promotionService.CreatePromotionAsync(promotion);
            if (result.StatusCode == ResponseStatusCode.Success)
                return Ok(result);

            if (result.StatusCode == ResponseStatusCode.InternalServerError)
                return StatusCode((int)result.StatusCode, result.Message);

            return StatusCode((int)result.StatusCode, result.Message);
        }

        [HttpPut("")]
        public async Task<IActionResult> UpdatePromotion( PromotionDto promotion)
        {
            var result = await _promotionService.UpdatePromotionAsync(promotion);

            if (result.StatusCode == ResponseStatusCode.Success)
                return Ok(result);

            if (result.StatusCode == ResponseStatusCode.InternalServerError)
                return StatusCode((int)result.StatusCode, result.Message);

            return StatusCode((int)result.StatusCode, result.Message);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePromotion(int id)
        {
            var result = await _promotionService.DeletePromotionAsync(id);
            if (result.StatusCode == ResponseStatusCode.Success)
                return Ok(result);

            if (result.StatusCode == ResponseStatusCode.InternalServerError)
                return StatusCode((int)result.StatusCode, result.Message);

            return StatusCode((int)result.StatusCode, result.Message);
        }
    }
}
