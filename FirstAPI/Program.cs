using FirstAPI.Data;
using FirstAPI.Endpoints;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<FirstAPIContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<FirstAPI.Services.IBookService, FirstAPI.Services.BookService>();

var app = builder.Build();

app.MapBookEndpoints();

app.Run();
