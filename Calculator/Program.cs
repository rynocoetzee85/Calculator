using Calculator.Repositories.Interfaces;
using Calculator.Repositories.Models;
using Calculator.Repositories.Repositories;
using Calculator.Services.Interfaces;
using Calculator.Services.Services;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                     .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
                     .AddEnvironmentVariables();

var calculatorComponentFilepath = Path.Combine(AppContext.BaseDirectory, @"Components\CalculatorComponent.json");
builder.Configuration.AddJsonFile(calculatorComponentFilepath, optional: false, reloadOnChange: true);
builder.Services.Configure<CalculatorComponentModel>(builder.Configuration.GetSection(CalculatorComponentModel.SectionName));

builder.Services.AddTransient<ICalculatorService, CalculatorService>();
builder.Services.AddSingleton<IMemoryRepository, MemoryRepository>();

builder.Services.AddControllersWithViews().AddJsonOptions((jsonOptions) =>
{
    jsonOptions.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.MapStaticAssets();
app.UseHttpsRedirection();
app.UseRouting();

app.MapControllerRoute( 
    name: "default",
    pattern: "{controller=Calculator}/{action=Index}/{id?}")
    .WithStaticAssets();

await app.RunAsync();