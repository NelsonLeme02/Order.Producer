using BoilerPlate.Web.Configuration;
using DotNetEnv;

#if DEBUG
Env.Load();
#endif

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var configuration = builder.Configuration;
AddServices(builder, configuration);

var app = builder.Build();

ConfigureApp(app);

static void ConfigureApp(WebApplication app)
{
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
    }

    app.UseHttpsRedirection();
    app.MapControllers();
    app.Run();
}

static void AddServices(WebApplicationBuilder builder, ConfigurationManager configuration)
{
    builder.Services.AddControllers();
    builder.Services.AddOpenApi();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddDependencyInjection();
    builder.Services.AddContexts(configuration);
}