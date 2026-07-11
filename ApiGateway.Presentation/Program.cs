using ApiGateway.Presentation.Middleware;
using Ecommerce.SharedLibrary.DependencyInjection;
using Ocelot.Cache.CacheManager;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);
Console.WriteLine(builder.Configuration.GetSection("Routes").GetChildren().Count() + " routes loaded");

builder.Services.AddOcelot().AddCacheManager(manager => manager.WithDictionaryHandle());
builder.Services.AddJwtAuthenticationScheme(builder.Configuration);
builder.Services.AddCors( options =>
{
    options.AddDefaultPolicy(builder =>
    {
        builder.AllowAnyHeader();
        builder.AllowAnyMethod();
        builder.AllowAnyOrigin();
    });
} );


var app = builder.Build();

app.UseRouting();

app.UseCors();
app.UseMiddleware<AttachSignatureToRequest>();
app.UseMiddleware<AttachClientIdFromIp>();
app.UseHttpsRedirection();

app.UseEndpoints(endpoints =>
{
    endpoints.MapGet("/health", () => "Server is healthy");
    endpoints.MapGet("/", () => "Home server reached is healthy");
});

await app.UseOcelot();
app.Run();

