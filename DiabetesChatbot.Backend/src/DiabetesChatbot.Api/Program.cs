using DiabetesChatbot.Api.Extensions;
using DiabetesChatbot.Application;
using DiabetesChatbot.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddApi()
    .AddJwtAuthentication()
    .AddFrontendCors(builder.Configuration)
    .AddSwaggerDocumentation();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    // En développement, la base est créée et mise à jour automatiquement au démarrage.
    await app.Services.MigrateDatabaseAsync();
}

app.UseHttpsRedirection();
app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
