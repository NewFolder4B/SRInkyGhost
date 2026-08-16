using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SRInkyGhost.BLL.Services;
using SRInkyGhost.Core.Common.Results;
using SRInkyGhost.Core.DTOs.UserDTOs;
using SRInkyGhost.Core.Entities.UserEntities;
using SRInkyGhost.Core.Interfaces.Repositories;
using SRInkyGhost.Core.Interfaces.Services;
using SRInkyGhost.DAL.DbContexts;
using SRInkyGhost.DAL.Repository;
using System.IdentityModel.Tokens.Jwt;
using System.Linq.Expressions;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace SRInkyGhost.API.Controllers
{

	[ApiController]
	[Route("api/[controller]")]
	public class TelecommunicationController : ControllerBase
	{

		private readonly IUserService _userService;

		public TelecommunicationController(IUserService userService)
		{
			_userService = userService;
		}

		[HttpPost(nameof(Ear))]
		public async Task<IActionResult> Ear([FromBody] string command)
		{
			return Ok(new { received = command, message = "The holy Ear is listening on your voice..." });
		}
		[HttpPost("login")]
		public async Task<IActionResult> Login([FromBody] LoginAndSignInRequest request)
		{

			AuthenticationResult result = await _userService.LoginUserAsync(request, CancellationToken.None);

			if (!result.Result.Success)
			{
				return Unauthorized(new { message = result.Result.Message });
			}
			else
			{
				Response.Cookies.Append("jwt", result.Token, new CookieOptions
				{
					HttpOnly = true,
					Secure = true,
					SameSite = SameSiteMode.Strict,
					Expires = DateTimeOffset.UtcNow.AddHours(2)

				});
				return Ok(new { message = result.Result.Message });
			}
		}
		[HttpPost("signup")]
		public async Task<IActionResult> SignUp([FromBody] LoginAndSignInRequest request)
		{

			AuthenticationResult result = await _userService.LoginUserAsync(request, CancellationToken.None);

			if (!result.Result.Success)
			{
				return Unauthorized(new { message = result.Result.Message });
			}
			else
			{
				Response.Cookies.Append("jwt", result.Token, new CookieOptions
				{
					HttpOnly = true,
					Secure = true,
					SameSite = SameSiteMode.Strict,
					Expires = DateTimeOffset.UtcNow.AddHours(2)

				});
				return Ok(new { message = result.Result.Message });
			}
		}
	}
}
