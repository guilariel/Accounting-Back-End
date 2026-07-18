using Accounting.Application.Dtos;
using Accounting.Application.UseCases;
using Accounting.Domain;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;

namespace Accounting.Controllers
{

    [ApiController]
    [Route("auth")]
    public class OAuthController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly GoogleAuthSettings _settings;
        public OAuthController(IMediator mediator, IOptions<GoogleAuthSettings> googleAuth)
        {
            _mediator = mediator;
            _settings = googleAuth.Value;
        }

        [HttpGet("login")]
        public IActionResult Login()
        {
            var clientId = _settings.ClientId;
            var redirectUri = _settings.RedirectUri;

            var url =
                "https://accounts.google.com/o/oauth2/v2/auth" +
                "?client_id=" + clientId +
                "&redirect_uri=" + redirectUri +
                "&response_type=code" +
                "&scope=openid email profile";

            return Redirect(url);
        }

        [HttpGet("callback")]
        public async Task<IActionResult> Callback(string code)
        {
            OAuthResponseDto result = await _mediator.Send(new GoogleOAuthCommand(code));
            //return Ok(new { token = jwt });
            return Redirect(
                     $"http://localhost:5173/auth-success" +
    $"?token={Uri.EscapeDataString(result.token)}" +
    $"&email={Uri.EscapeDataString(result.email)}"
            );
        }
    }
}
