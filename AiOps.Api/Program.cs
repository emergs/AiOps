using AiOps.Api.Data;
using AiOps.Api.Repositories;
using AiOps.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderService, OrderService>();

builder.Services.AddDbContext<AppDbContext>(options => 
    options.UseInMemoryDatabase("AiOpsDb")
);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    db.Orders.AddRange(
        new() { CustomerName = "João", Total = 100, IsPending = true, CreatedAt = DateTime.Today },
        new() { CustomerName = "Maria", Total = 250, IsPending = false, CreatedAt = DateTime.Today }
    );

    db.SaveChanges();
}

app.Run();