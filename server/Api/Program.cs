using Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors();

var cs = builder.Configuration.GetConnectionString("Db")
         ?? builder.Configuration["ConnectionStrings:Db"]
         ?? "Data Source=" + Path.Combine(AppContext.BaseDirectory, "Data", "app.db");

builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlite(cs));

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors(c => c.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin().SetIsOriginAllowed(_ => true));
app.MapControllers();

// إنشاء قاعدة البيانات وترحيلها
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.Run();

public partial class Program { }