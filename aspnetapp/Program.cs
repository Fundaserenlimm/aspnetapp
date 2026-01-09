using System.Text.Json.Serialization;
using aspnetapp;

var builder = WebApplication.CreateBuilder(args);

// Kestrel'i dış dünyaya aç ✔
builder.WebHost.UseUrls("http://0.0.0.0:80");

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddHealthChecks();

builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.TypeInfoResolverChain.Add(SampleAppJsonSerializerContext.Default));

var app = builder.Build();

app.MapHealthChecks("/healthz");

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();

app.MapGet("/Environment", () => new EnvironmentInfo());

var cancellation = new CancellationTokenSource();
app.Lifetime.ApplicationStopping.Register(cancellation.Cancel);

app.MapGet("/Delay/{value}", async (int value) =>
{
    try
    {
        await Task.Delay(value, cancellation.Token);
    }
    catch (TaskCanceledException)
    {
    }

    return new Operation(value);
});

app.Run();

[JsonSerializable(typeof(EnvironmentInfo))]
[JsonSerializable(typeof(Operation))]
internal partial class SampleAppJsonSerializerContext : JsonSerializerContext { }
