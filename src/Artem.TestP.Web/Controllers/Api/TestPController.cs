using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Permissions = Artem.TestP.Core.ModuleConstants.Security.Permissions;

namespace Artem.TestP.Web.Controllers.Api;

[Authorize]
[Route("api/test-p")]
public class TestPController : Controller
{
    // GET: api/test-p
    /// <summary>
    /// Get message
    /// </summary>
    /// <remarks>Return "Hello world!" message</remarks>
    [HttpGet]
    [Route("")]
    [Authorize(Permissions.Read)]
    public ActionResult<string> Get()
    {
        return Ok(new { result = "Hello world!" });
    }
}
