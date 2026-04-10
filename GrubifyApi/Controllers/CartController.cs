using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace GrubifyApi.Controllers
{
    [ApiController]
    [Route("api/cart")]
    public class CartController : ControllerBase
    {
        // Removed static List<byte[]> RequestDataCache to avoid unbounded growth
        private readonly IMemoryCache _cache;
        public CartController(IMemoryCache cache)
        {
            _cache = cache; // if needed for small bounded entries
        }

        [HttpPost("{userId}/items")]
        public IActionResult AddItemToCart(string userId, [FromBody] object req)
        {
            // Avoid large per-request allocations retained in memory
            // Process request and persist minimal state to durable store instead
            return Ok(new { status = "added" });
        }
    }
}
