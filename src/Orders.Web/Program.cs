using Orders.Web.Configuration;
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
    app.MapControllers();
    if (app.Environment.IsDevelopment())
    {
        app.MapSwagger();
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();
    app.Run();
}

static void AddServices(WebApplicationBuilder builder, ConfigurationManager configuration)
{
    builder.Services.AddControllers();
    builder.Services.AddSwagger();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddDependencyInjection();
    builder.Services.AddContexts(configuration);
}