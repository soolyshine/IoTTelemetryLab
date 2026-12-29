using FluentValidation;
using IoTTelemetryLab.Contracts;
using IoTTelemetryLab.Data;
using IoTTelemetryLab.Models;
using IoTTelemetryLab.Security;
using IoTTelemetryLab.Services;
using IoTTelemetryLab.Validation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace IoTTelemetryLab.Controllers;

[ApiController]
[Route("api/auth")]
[AllowAnonymous]
public class AuthController(
    IUserRepository users,
    IPasswordHasher<AppUser> hasher,
    ITokenService tokens,
    IValidator<RegisterRequest> registerValidator,
    ILogger<AuthController> logger) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request, CancellationToken ct)
    {
        var userName = request.UserName.Trim().ToLowerInvariant();
        var user = await users.FindByUserNameAsync(userName, ct);
        if (user is null || hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
        {
            logger.LogWarning("Невдала спроба входу для {UserName}", userName);
            return Problem(title: "Помилка автентифікації", detail: "Невірне ім'я користувача або пароль.",
                statusCode: StatusCodes.Status401Unauthorized);
        }

        var token = tokens.CreateToken(user);
        logger.LogInformation("Користувач {UserName} увійшов у систему", user.UserName);
        return new LoginResponse(token.Value, token.ExpiresAtUtc, user.UserName, user.Role);
    }

    [HttpPost("register")]
    public async Task<ActionResult<UserResponse>> Register(RegisterRequest request, CancellationToken ct)
    {
        var validation = await registerValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            validation.AddTo(ModelState);
            return ValidationProblem(ModelState);
        }

        var userName = request.UserName!.Trim().ToLowerInvariant();
        if (await users.UserNameExistsAsync(userName, ct))
            return Problem(title: "Конфлікт даних", detail: $"Користувач '{userName}' уже існує.",
                statusCode: StatusCodes.Status409Conflict);

        var user = new AppUser { UserName = userName, Role = Roles.User };
        user.PasswordHash = hasher.HashPassword(user, request.Password!);
        await users.AddAsync(user, ct);
        logger.LogInformation("Зареєстровано користувача {UserName}", userName);
        return StatusCode(StatusCodes.Status201Created, new UserResponse(user.Id, user.UserName, user.Role));
    }
}
