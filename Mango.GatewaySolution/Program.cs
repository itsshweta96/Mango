using Mango.GatewaySolution.Extensions;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

builder.Services.AddOcelot();
builder.AddJwtAuthentication();
var app = builder.Build();

//app.MapGet("/", () => "Hello World!"); //will not work because mapcat will get executed after the ocelot route, ocelot will only route for the routes that are configured in ocelot dot JSON.
app.MapWhen(ctx => ctx.Request.Path == "/", root =>
{
    root.Run(ctx => ctx.Response.WriteAsync("Hello from Mango Gateway!"));

});

app.UseOcelot();
app.Run();
