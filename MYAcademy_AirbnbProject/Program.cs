using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Services.Concrete;
using MYAcademy_AirbnbProject.Settings;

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


builder.Services.AddControllersWithViews();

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
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
