using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Projeto5010.Context;

var builder = WebApplication.CreateBuilder(args);

// 1. Add CORS policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy
                .AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

// 2. Register services
builder.Services.AddDbContext<Pro5010Context>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Serve images from imgs_leilao
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "imgs_leilao")),
    RequestPath = "/images/leilao"
});

// Serve images from imgs_ang
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "imgs_ang")),
    RequestPath = "/images/ang"
});

// 3. Use CORS before anything else
app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();
