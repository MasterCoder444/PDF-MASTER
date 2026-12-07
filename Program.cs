using PDFMaster.Services;
using PdfSharp;
var builder = WebApplication.CreateBuilder(args);

PdfSharpLicense.SetAgplLicense();

//cache memory for pdfsharp
builder.Services.AddMemoryCache();

// Add services to the container.
builder.Services.AddControllersWithViews();


builder.Services.AddScoped<IMergeService, MergeService>();

builder.Services.AddMemoryCache();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
