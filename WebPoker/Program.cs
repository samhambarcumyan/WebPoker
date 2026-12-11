using Microsoft.AspNetCore.Authentication.Cookies;
using WebPoker.DataBaseContext;
using WebPoker.Models;
using WebPoker.PlayersRepository;
using WebPoker.Repository;
using WebPoker.RepositoryInterfaces;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddSingleton<PokerLibrary.PracticeTable>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "WebPoker.Session";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Strict;
    });
builder.Services.AddAuthorization();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<PokerDbContext>();
builder.Services.AddScoped<PlayerRepository>();
builder.Services.AddScoped<IRepositoryReader<PlayerResponse>>(services => services.GetRequiredService<PlayerRepository>());
builder.Services.AddScoped<IPlayerCreator>(services => services.GetRequiredService<PlayerRepository>());
builder.Services.AddScoped<IPlayerUpdater>(services => services.GetRequiredService<PlayerRepository>());
builder.Services.AddScoped<IPlayerDeleter>(services => services.GetRequiredService<PlayerRepository>());
builder.Services.AddScoped<IPlayerFounder>(services => services.GetRequiredService<PlayerRepository>());

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "WebPoker API v1");
    });
}

app.UseHttpsRedirection();

var defaultFiles = new DefaultFilesOptions();

defaultFiles.DefaultFileNames.Clear();

defaultFiles.DefaultFileNames.Add("index.html");

app.UseDefaultFiles(defaultFiles);

app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

using (var context = new PokerDbContext())
{
    await context.Database.EnsureCreatedAsync();
}
app.Run();
