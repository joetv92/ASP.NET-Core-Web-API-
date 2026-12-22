using System.Collections.Generic;
using COMMON.ENUMS;
using DTO;
using Microsoft.AspNetCore.Mvc;
using NEWSLETTER;
using SIZE.SERVICE;

namespace ecommerce_youtube_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NewsletterController : ControllerBase
    {

        private readonly INewsletterService _newsletterService;

        public NewsletterController(INewsletterService newsletterService)
        {
            _newsletterService = newsletterService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<NewsletterDto>>> GetNewsletters([FromQuery] int page = 1, [FromQuery] int take = 10)
        {
            var result = await _newsletterService.GetAllNewslettersAsync(page, take);

            if (result.StatusCode == ResponseStatusCode.Success)
                return Ok(result);

            if (result.StatusCode == ResponseStatusCode.InternalServerError)
                return StatusCode((int)result.StatusCode, result.Message);

            return StatusCode((int)result.StatusCode, result.Message);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<NewsletterDto>> GetNewsletter(int id)
        {
            var result = await _newsletterService.GetNewsletterByIdAsync(id);
            if (result.StatusCode == ResponseStatusCode.Success)
                return Ok(result);

            if (result.StatusCode == ResponseStatusCode.InternalServerError)
                return StatusCode((int)result.StatusCode, result.Message);

            return StatusCode((int)result.StatusCode, result.Message);
        }

        [HttpPost]
        public async Task<ActionResult<NewsletterDto>> CreateNewsletter(NewsletterDto newsletter)
        {
            var result = await _newsletterService.CreateNewsletterAsync(newsletter);
            if (result.StatusCode == ResponseStatusCode.Success)
                return Ok(result);

            if (result.StatusCode == ResponseStatusCode.InternalServerError)
                return StatusCode((int)result.StatusCode, result.Message);

            return StatusCode((int)result.StatusCode, result.Message);
        }

        [HttpPut("")]
        public async Task<IActionResult> UpdateNewsletter( NewsletterDto newsletter)
        {
            var result = await _newsletterService.UpdateNewsletterAsync(newsletter);

            if (result.StatusCode == ResponseStatusCode.Success)
                return Ok(result);

            if (result.StatusCode == ResponseStatusCode.InternalServerError)
                return StatusCode((int)result.StatusCode, result.Message);

            return StatusCode((int)result.StatusCode, result.Message);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNewsletter(int id)
        {
            var result = await _newsletterService.DeleteNewsletterAsync(id);
            if (result.StatusCode == ResponseStatusCode.Success)
                return Ok(result);

            if (result.StatusCode == ResponseStatusCode.InternalServerError)
                return StatusCode((int)result.StatusCode, result.Message);

            return StatusCode((int)result.StatusCode, result.Message);
        }
    }
}
