
using MyJewelry.interfaces;
using MyJewelry.Services;
using MyUsers.interfaces;
using MyUsers.Services;
using  MyJewelry.MyLogMiddleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.addJewelleryService();
builder.Services.addUsersServices();
builder.Services.AddControllers();
// builder.Logging.ClearProviders();//log4net seriLog
// builder.Logging.AddConsole(); 
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
var app = builder.Build();
app.UseMyLogMiddleware();
// app.Use(async (context, next) => 
// {
//     await context.Response.WriteAsync("our 1st middleware!\n");
//     await next.Invoke();
//     await context.Response.WriteAsync("our 1st middleware end!\n");
// });

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
      app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "v1");
    });
}

 /*js*/
            app.UseDefaultFiles();
            app.UseStaticFiles();
            /*js (remove "launchUrl" from Properties\launchSettings.json*/

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
