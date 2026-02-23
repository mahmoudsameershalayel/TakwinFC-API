using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Takwin.Data.DBEntities.Identity;
using TakwinFC.Data.Enums;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.AuthDTOs;
using TakwinFC.Infrastructure.Extensions;

namespace TakwinFC.UseCases.AuthCases.LoginCommand;

public class LoginHandler : IRequestHandler<LoginCommand, ResponseResult<LoginResponseDto>>
{
    private readonly IConfiguration _configuration;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly LocalizationService _localizationService;
    private readonly ITokenService _tokenService;
    private readonly ILogger<LoginHandler> _logger;
    private ApplicationUser? _user;

    public LoginHandler(
        IConfiguration configuration,
        SignInManager<ApplicationUser> signInManager,
        UserManager<ApplicationUser> userManager,
        LocalizationService localizationService,
        ITokenService tokenService,
        ILogger<LoginHandler> logger)
    {
        _configuration = configuration;
        _signInManager = signInManager;
        _userManager = userManager;
        _localizationService = localizationService;
        _tokenService = tokenService;
        _logger = logger;
    }


    private async Task<bool> ValidateUser(LoginDto dto)
    {
        _user = await _userManager.FindByEmailAsync(dto.Email);
        var result = (_user != null && await _userManager.CheckPasswordAsync(_user, dto.Password));
        return result;
    }
    private string GenerateRefreshToken()
    {
        var randomNumber = new byte[32];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }
    }
    private SigningCredentials GetSigningCredentials()
    {
        var key = Encoding.UTF8.GetBytes(_configuration.GetSection("JwtSettings:TokenKey").Value);
        var secret = new SymmetricSecurityKey(key);

        return new SigningCredentials(secret, SecurityAlgorithms.HmacSha256);
    }
    private async Task<List<Claim>> GetClaims()
    {
        var claims = new List<Claim> {
                new Claim(ClaimTypes.Name, _user.UserName),
                new Claim(ClaimTypes.NameIdentifier , _user.Id) ,
               new Claim("academyId", _user.AcademyId?.ToString() ?? string.Empty)

            };
        var roles = await _userManager.GetRolesAsync(_user);
        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }
        return claims;

    }
    private JwtSecurityToken GenerateTokenOptions(SigningCredentials signingCredentials, List<Claim> claims)
    {
        var isAdmin = claims.Any(c => c.Type == ClaimTypes.Role && c.Value == "Administrator");

        var isSystemAdmin = claims.Any(c => c.Type == ClaimTypes.Role && c.Value == "SystemAdministrator");
        var expiration = (isAdmin || isSystemAdmin) ? DateTime.Now.AddDays(30) : DateTime.Now.AddDays(1);

        var tokenOptions = new JwtSecurityToken
        (
            claims: claims,
            expires: expiration,
            signingCredentials: signingCredentials
        );
        return tokenOptions;
    }

    public async Task<ResponseResult<LoginResponseDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        _user = await _userManager.FindByEmailAsync(request.Dto.Email);
        if (_user is not null && _user.IsActive == false)
        {
            return ResponseResult<LoginResponseDto>.GetResult(ResultCodeStatus.BadRequest, null, _localizationService.GetLocalizedString(MessageLocalize.TeacherAccountUnderReview));
        }
        bool validateUser = await ValidateUser(request.Dto);
        if (validateUser)
        {
            var signingCredentials = GetSigningCredentials();
            var claims = await GetClaims();
            var tokenOptions = GenerateTokenOptions(signingCredentials, claims);
            var refreshToken = GenerateRefreshToken();
            _user.RefreshToken = refreshToken;
            await _userManager.UpdateAsync(_user);
            var accessToken = new JwtSecurityTokenHandler().WriteToken(tokenOptions);

            var roles = await _userManager.GetRolesAsync(_user);
            var primaryRole = roles.FirstOrDefault() ?? "User";

            var data = new LoginResponseDto()
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = tokenOptions.ValidTo,
                User = new UserInfoDto
                {
                    Id = _user.Id,
                    FullName = _user.FullName,
                    Email = _user.Email ?? string.Empty,
                    Role = primaryRole,
                    NeedsProfileCompletion = _user.NeedsProfileCompletion,
                    ProfileCompletionStep = _user.ProfileCompletionStep
                }
            };
            return ResponseResult<LoginResponseDto>.GetResult(ResultCodeStatus.Success, data, _localizationService.GetLocalizedString(MessageLocalize.AuthenticateSuccess));
        }
        return ResponseResult<LoginResponseDto>.GetResult(ResultCodeStatus.BadRequest, _localizationService.GetLocalizedString(MessageLocalize.AuthenticateFailed));
    }
}
