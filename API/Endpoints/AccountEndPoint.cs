
using API.Common;
using API.DTOs;
using API.Extensions;
using API.Models;
using API.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace API.Endpoints;

public static class AccountEndPoint
{
    public static RouteGroupBuilder MapAccountEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/account").WithTags("account");

        group.MapPost("/register", async (HttpContext context,
        UserManager<AppUser> userManager, [FromForm] string fullName,
        [FromForm] string email, [FromForm] string password, [FromForm] string userName,
        [FromForm] IFormFile? profileImage) =>
        {
            var userFromDb = await userManager.FindByEmailAsync(email);

            if (userFromDb is not null)
            {
                return Results.BadRequest(Response<string>.Failure("User with this email already exists"));
            }

            if(profileImage is null)
            {
                return Results.BadRequest(Response<string>.Failure("Profile image is required."));
            }

            var picture = await UploadFile.Upload(profileImage);
            picture = $"{context.Request.Scheme}://{context.Request.Host}/uploads/{picture}";


            var user = new AppUser
            {
                UserName = userName,
                Email = email,
                FullName = fullName,
                ProfileImageUrl = picture
            };

            var result = await userManager.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).FirstOrDefault()!;
                return Results.BadRequest(Response<string>.Failure(errors));
            }
            return Results.Ok(Response<string>.Success("" ,"User created successfully."));
        }).DisableAntiforgery();

        group.MapPost("/login", async (UserManager<AppUser> userManager,
        TokenService tokenService, [FromBody] LoginDto dto) =>
        {
            if (dto is null)
            {
                return Results.BadRequest(Response<string>.Failure("Invalid login details."));
            }

            var user = await userManager.FindByEmailAsync(dto.Email);
            if (user is null)
            {
                return Results.BadRequest(Response<string>.Failure("User with this email does not exist."));
            }

            var isPasswordValid = await userManager.CheckPasswordAsync(user, dto.Password);

            if (!isPasswordValid)
            {
                return Results.BadRequest(Response<string>.Failure("Invalid password."));
            }

            var token = tokenService.GenerateToken(user.Id, user.UserName!);

            return Results.Ok(Response<string>.Success(token, "Login successful."));
        });

        group.MapGet("/me", async (HttpContext context, UserManager<AppUser> userManager) =>
        {
            var currentLoggedInUserId = context.User.GetUserId();

            var currentLoggedInUser = await userManager.FindByIdAsync(currentLoggedInUserId.ToString());

            return Results.Ok(Response<AppUser>.Success(currentLoggedInUser!, "Current logged in user fetched successfully."));
        }).RequireAuthorization();
        return group;
    }
}
