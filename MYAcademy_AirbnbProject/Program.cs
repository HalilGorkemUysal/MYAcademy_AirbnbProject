using Microsoft.AspNetCore.Localization;
using MYAcademy_AirbnbProject;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Services.Concrete;
using MYAcademy_AirbnbProject.Settings;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.Configure<MongoDbSettings>( //OptionsPattern
    builder.Configuration.GetSection("MongoDbSettings"));

//AutoMapper
builder.Services.AddAutoMapper(typeof(Program).Assembly);

//Dependency Injection
builder.Services.AddScoped<ICategoryService,CategoryService>();
builder.Services.AddScoped<ICityService,CityService>();
builder.Services.AddScoped<IReviewService,ReviewService>();
builder.Services.AddScoped<IAppUserService,AppUserService>();
builder.Services.AddScoped<IHouseService,HouseService>();

// Localization
builder.Services.AddLocalization(o => o.ResourcesPath = "Resources");

builder.Services.AddControllersWithViews()
    .AddViewLocalization()
    .AddDataAnnotationsLocalization(o =>
    o.DataAnnotationLocalizerProvider = (type, factory) => factory.Create(typeof(SharedResource)));

var cultures = new[] { new CultureInfo("tr-TR"), new CultureInfo("en-US"), new CultureInfo("de-DE") };
builder.Services.Configure<RequestLocalizationOptions>(o =>
{
    o.DefaultRequestCulture = new RequestCulture("tr-TR");
    o.SupportedCultures = cultures;
    o.SupportedUICultures = cultures;
    o.RequestCultureProviders = new List<IRequestCultureProvider> { new CookieRequestCultureProvider() };
});



builder.Services.AddHttpClient();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRequestLocalization();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
