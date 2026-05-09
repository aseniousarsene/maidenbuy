using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


//Services

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<StoreContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));

});


//  midleware . Software that runs on the request as it comes through 

var app = builder.Build();

// Configure the HTTP request pipeline.


app.MapControllers();

app.Run();
