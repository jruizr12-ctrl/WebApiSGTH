using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using SGTH.Data;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

    app.MapOpenApi();
    app.MapScalarApiReference();
    app.UseDeveloperExceptionPage();

app.UseAuthorization();
app.MapControllers();

app.Run();