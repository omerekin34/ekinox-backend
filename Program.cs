using Ekinox.API.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Garsonları Ekle
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2. SQL Bağlantısı
builder.Services.AddDbContext<EkinoxDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ==========================================
// 3. YENİ EKLENEN: GÜVENLİK KAPILARINI AÇ (CORS)
// ==========================================
builder.Services.AddCors(options =>
{
    options.AddPolicy("TumunuKabulEt",
        policy => policy.AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ==========================================
// 4. YENİ EKLENEN: KAPIYI DEVREYE SOK
// ==========================================
app.UseCors("TumunuKabulEt");

app.UseAuthorization();
app.MapControllers();

// Veritabanı tablolarını otomatik oluşturma kodu
using (var scope = app.Services.CreateScope())
{
    // EkinoxDbContext kısmını kendi veritabanı dosyanın adıyla değiştir (Ekran görüntülerinde EkinoxDbContext olarak görmüştüm)
    var db = scope.ServiceProvider.GetRequiredService<EkinoxDbContext>();
    db.Database.Migrate();
}

app.Run();