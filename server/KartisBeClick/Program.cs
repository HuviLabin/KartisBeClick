using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IBLL.IEvents, BLL.Events>();
builder.Services.AddScoped<DAL.IDAL.IEvents,DAL.Events>();

builder.Services.AddScoped<IBLL.IOrder, BLL.Order>();
builder.Services.AddScoped<DAL.IDAL.IOrder, DAL.Order>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularClient", policy =>
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

builder.Services.AddDbContext<DAL.Models.KartisBeClickContext>(
    options =>
    {
        options
            .UseLazyLoadingProxies()
            .UseSqlServer(
                builder.Configuration.GetConnectionString(
                    "KartisBeClick"))
            .LogTo(Console.WriteLine);
    });

var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

else
{
    app.UseHttpsRedirection();
}

app.UseRouting();
app.UseCors("AngularClient");

app.UseAuthorization();

app.MapControllers();

app.Run();
