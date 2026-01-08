using Microsoft.EntityFrameworkCore;
using TodoList.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAutoMapper(cfg =>
{

});

// RESTful API için gerekli servis.
builder.Services.AddControllers();

builder.Services.AddDbContext<TodosContext>(opt => opt.UseSqlite(builder.Configuration.GetConnectionString("db")));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();


var app = builder.Build();

//Hsts kullanýmýna gerek yoktur çünkü sadec aPI var, bir UI sunulmadýðý için kaynak dosyalarýnýn (js, css, img vb.) güvenli bir þekilde sunulmasý gerekmemektedir.

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
