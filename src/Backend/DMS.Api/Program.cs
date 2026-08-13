using DMS.Api.Filters;
using DMS.Application.DependencyInjection;
using DMS.Infrastructure.DependencyInjection;
using DMS.Persistence.DependencyInjection;
using DMS.Persistence.Seed;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<ValidateAntiforgeryApiFilter>();
builder.Services.AddControllers(options =>
{
    var policy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
    options.Filters.Add(new AuthorizeFilter(policy));
    // Web API does not register AutoValidateAntiforgeryTokenAuthorizationFilter;
    // use a custom filter that depends only on IAntiforgery.
    options.Filters.AddService<ValidateAntiforgeryApiFilter>();
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendDev", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration, builder.Environment);
builder.Services.AddPersistence(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    await DevelopmentBootstrapSeeder.SeedAsync(app.Services);
    await EmsVnCompanyAdminSeeder.SeedAsync(app.Services);
}

// Skip HTTPS redirection in Development so the Vite HTTP proxy (port 5293) works with cookies.
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseCors("FrontendDev");
app.UseAuthentication();
app.UseMiddleware<DMS.Api.Middleware.SessionValidationMiddleware>();
app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program;
