using ExamTwo.Repositories;
using ExamTwo.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<ICoffeeRepository, CoffeeRepository>();
builder.Services.AddSingleton<ICoinRepository, CoinRepository>();
builder.Services.AddSingleton<IChangeCalculator, GreedyChangeCalculator>();
builder.Services.AddScoped<ICoffeeVendingService, CoffeeVendingService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
