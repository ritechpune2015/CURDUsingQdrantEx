using CURDUsingQdrantEx.Models;
using CURDUsingQdrantEx.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CURDUsingQdrantEx.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CURDAPIController : ControllerBase
    {
        private readonly QdrantService _service;
        public CURDAPIController(QdrantService service)
        {
            _service = service;

        }

        [HttpPost("create-collection")]

        public async Task<IActionResult> CreateCollection()
        {
            await _service.CreateCollection();
            return Ok("Collection Created");

        }

        [HttpPost]

        public async Task<IActionResult> AddFaq(FaqRequest request) {
            await _service.AddFaq(request);
         return Ok("FAQ Added Successfully");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetFaq(ulong id)
        {
            var faq = await _service.GetFaq(id);
            return Ok(faq);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFaq(ulong id)
        {
            await _service.DeleteFaq(id);
            return Ok("Deleted Successfully");
        }
    }
}
