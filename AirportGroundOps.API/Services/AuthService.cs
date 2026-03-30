using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using AirportGroundOps.Core.Entities;
using AirportGroundOps.Core.Enums;
using AirportGroundOps.Infrastructure.Services;
using AirportGroundOps.API.DTOs.Auth;

namespace AirportGroundOps.API.Services
{
    public class AuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly JwtService _jwtService;
        private readonly RefreshTokenService _refreshTokenService;
        private readonly JwtSettings _jwtSettings;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            JwtService jwtService,
            RefreshTokenService refreshTokenService,
            IOptions<JwtSettings> jwtSettings)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtService = jwtService;
            _refreshTokenService = refreshTokenService;
            _jwtSettings = jwtSettings.Value;
        }

        public async Task<TokenResponse> LoginAsync(LoginRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);

            if (user == null || !user.IsActive)
            {
                throw new UnauthorizedAccessException("Invalid credentials");
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);

            if (!result.Succeeded)
            {
                if (result.IsLockedOut)
                {
                    throw new UnauthorizedAccessException("Account is locked out. Try again later.");
                }
                throw new UnauthorizedAccessException("Invalid credentials");
            }

            var accessToken = _jwtService.GenerateAccessToken(user);
            var refreshTokenString = _jwtService.GenerateRefreshToken();

            await _refreshTokenService.CreateAsync(user.Id, refreshTokenString, _jwtSettings.RefreshTokenExpirationDays);

            return new TokenResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshTokenString,
                ExpiresIn = _jwtSettings.AccessTokenExpirationMinutes * 60,
                TokenType = "Bearer"
            };
        }

        public async Task<TokenResponse> RefreshAsync(RefreshRequest request)
        {
            var storedRefreshToken = await _refreshTokenService.GetByTokenAsync(request.RefreshToken);

            if (storedRefreshToken == null)
            {
                throw new UnauthorizedAccessException("Invalid refresh token");
            }

            if (!storedRefreshToken.IsActive)
            {
                if (storedRefreshToken.IsExpired)
                {
                    throw new UnauthorizedAccessException("Refresh token has expired. Please login again.");
                }
                if (storedRefreshToken.IsRevoked)
                {
                    throw new UnauthorizedAccessException("Refresh token has been revoked. Please login again.");
                }
                throw new UnauthorizedAccessException("Refresh token is not valid");
            }

            var user = storedRefreshToken.User;

            if (user == null || !user.IsActive)
            {
                throw new UnauthorizedAccessException("User not found or inactive");
            }

            var newAccessToken = _jwtService.GenerateAccessToken(user);
            var newRefreshTokenString = _jwtService.GenerateRefreshToken();

            await _refreshTokenService.CreateAsync(user.Id, newRefreshTokenString, _jwtSettings.RefreshTokenExpirationDays);
            await _refreshTokenService.RevokeAsync(request.RefreshToken, newRefreshTokenString);

            return new TokenResponse
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshTokenString,
                ExpiresIn = _jwtSettings.AccessTokenExpirationMinutes * 60,
                TokenType = "Bearer"
            };
        }

        public async Task<UserInfoResponse> GetMeAsync(ClaimsPrincipal userPrincipal)
        {
            var userId = userPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
            {
                throw new UnauthorizedAccessException("Invalid token");
            }

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                throw new InvalidOperationException("User not found");
            }

            return UserInfoResponse.FromEntity(user);
        }

        public async Task RevokeAsync(ClaimsPrincipal userPrincipal, RevokeRequest request)
        {
            var userId = userPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
            {
                throw new UnauthorizedAccessException("Invalid token");
            }

            var refreshToken = await _refreshTokenService.GetByTokenAsync(request.RefreshToken);

            if (refreshToken == null)
            {
                throw new InvalidOperationException("Refresh token not found");
            }

            var currentUser = await _userManager.FindByIdAsync(userId);
            if (refreshToken.UserId.ToString() != userId && currentUser?.Role != UserRole.Admin)
            {
                throw new UnauthorizedAccessException("You cannot revoke this token");
            }

            await _refreshTokenService.RevokeAsync(request.RefreshToken);
        }

        public async Task RevokeAllAsync(ClaimsPrincipal userPrincipal)
        {
            var userId = userPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
            {
                throw new UnauthorizedAccessException("Invalid token");
            }

            await _refreshTokenService.RevokeAllUserTokensAsync(Guid.Parse(userId));
        }

        public async Task LogoutAsync(LogoutRequest request)
        {
            if (!string.IsNullOrEmpty(request.RefreshToken))
            {
                await _refreshTokenService.RevokeAsync(request.RefreshToken);
            }
        }
    }
}
