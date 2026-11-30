using GGallery.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// La ruta relativa de SQLite se resuelve contra ContentRootPath y no contra el directorio de ejecucion
var connectionString = new SqliteConnectionStringBuilder(
    builder.Configuration.GetConnectionString("DefaultConnection"));
connectionString.DataSource = Path.Combine(builder.Environment.ContentRootPath, connectionString.DataSource);
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString.ToString()));

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
