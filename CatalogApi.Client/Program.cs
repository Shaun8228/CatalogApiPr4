var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Регистрируем HttpClient для обращения к нашему Web API
builder.Services.AddHttpClient("CatalogApi", client =>
{
    client.BaseAddress = new Uri("http://localhost:5150/");
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Products}/{action=Index}/{id?}");

app.Run();