using System.Text.Json.Serialization;
using CatalogApi.Server.Data;
using CatalogApi.Server.Hubs;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddDbContext<CatalogApiDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("ApiConnection")));

builder.Services.AddSignalR();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("ClientPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:5200") // адрес вашего клиента
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // обязательно для SignalR
    });
});


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CatalogApiDbContext>();
    DbSeeder.Initialize(db);
}

app.UseCors("ClientPolicy");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();
app.MapHub<ChatHub>("/chathub");

app.Run();