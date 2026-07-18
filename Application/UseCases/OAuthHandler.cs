using Accounting.Application.Dtos;
using Accounting.Domain;
using AutoMapper;
using MediatR;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Accounting.Application.UseCases
{
    public record GoogleOAuthCommand(string Code) : IRequest<OAuthResponseDto>;
    public class GoogleOAuthHandler : IRequestHandler<GoogleOAuthCommand, OAuthResponseDto>
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;
        private readonly JwtService _jwtService;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly GoogleAuthSettings _googleAuth;

        public GoogleOAuthHandler(JwtService jwtService, IHttpClientFactory httpClientFactory, IMediator mediator, IMapper mapper, IOptions<GoogleAuthSettings> googleAuth)
        {
            _jwtService = jwtService;
            _httpClientFactory = httpClientFactory;
            _mediator = mediator;
            _mapper = mapper;
            _googleAuth = googleAuth.Value;
        }
        public async Task<OAuthResponseDto> Handle(GoogleOAuthCommand request, CancellationToken cancellationToken) 
        {
            var client = _httpClientFactory.CreateClient();

            // 🔹 3. Intercambiar code por token
            var values = new Dictionary<string, string>
            {
                { "client_id", _googleAuth.ClientId },
                { "client_secret", _googleAuth.ClientSecret },
                { "code", request.Code },
                { "redirect_uri", _googleAuth.RedirectUri },
                { "grant_type", "authorization_code" }
            };

            var tokenResponse = await client.PostAsync(
                "https://oauth2.googleapis.com/token",
                new FormUrlEncodedContent(values)
            );

            if (!tokenResponse.IsSuccessStatusCode)
                throw new InvalidOperationException("Error en Google token endpoint");

            var tokenJson = await tokenResponse.Content.ReadAsStringAsync();
            var tokenData = JsonSerializer.Deserialize<JsonElement>(tokenJson);

            if (!tokenData.TryGetProperty("access_token", out var accessTokenElement))
            {
                throw new InvalidOperationException("Error obteniendo access_token");
            }

            var accessToken = tokenData.GetProperty("access_token").GetString();

            var userInfoRequest = new HttpRequestMessage(
               HttpMethod.Get,
               "https://www.googleapis.com/oauth2/v2/userinfo"
            );

            userInfoRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var userResponse = await client.SendAsync(userInfoRequest);
            var userJson = await userResponse.Content.ReadAsStringAsync();

            var googleUser = JsonSerializer.Deserialize<GoogleUserDto>(
                userJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            if (googleUser == null || googleUser.email == null)
                throw new InvalidOperationException("Error obteniendo usuario de Google");
            // 🔹 5. Crear o buscar usuario
            var user = await _mediator.Send(new GetUserByEmailQuery(googleUser.email));

            if (user == null)
            {
                AddUserDto identityUser = _mapper.Map<AddUserDto>(googleUser);

                user = await _mediator.Send(new AddUserCommand(identityUser));
            }

            var jwt = _jwtService.GenerateToken(user.UserName);

            OAuthResponseDto response = new OAuthResponseDto
            {
                token = jwt,
                email = googleUser.email
            };

            return response;
        }
    }
}
