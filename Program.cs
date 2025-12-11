using Microsoft.EntityFrameworkCore;
using PustokMvc.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("PustokDb"));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
 app.UseDeveloperExceptionPage();
 app.UseSwagger();
 app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

// Seed sample data
using (var scope = app.Services.CreateScope())
{
 var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
 if (!db.Products.Any())
 {
 db.Products.AddRange(
 new PustokMvc.Models.Product { Id =1, Name = "Sample Product1", Description = "A sample product", Price =9.99M },
 new PustokMvc.Models.Product { Id =2, Name = "Sample Product2", Description = "Another sample product", Price =19.99M }
 );
 db.SaveChanges();
 }
}

app.Run();