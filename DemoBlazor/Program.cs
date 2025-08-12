using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

var app = builder.Build();

//Redirect root to fetch files under wwwroot/wasm
//Must serve unknown file types to avoid 404 for .dat files
app.UseStaticFiles(new StaticFileOptions()
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(builder.Environment.ContentRootPath, "wwwroot/wasm")),
    RequestPath = "",
    ServeUnknownFileTypes = true,
});

app.MapDefaultEndpoints();
app.Run();