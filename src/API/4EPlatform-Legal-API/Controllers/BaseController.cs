namespace _4EPlatform_studies_API.Controllers
{
    /// <summary>
    /// Base API controller providing common route attributes, API versioning, authorization, and rate limiting policies.
    /// </summary>
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]
    [Authorize]
    [EnableRateLimiting("FixedWindowPolicy")]
    public class BaseController : ControllerBase
    {

    }
}
