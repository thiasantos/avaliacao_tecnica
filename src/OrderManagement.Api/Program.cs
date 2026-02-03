using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using OrderManagement.Application.Orders.Handlers;
using OrderManagement.Infrastructure;
using OrderManagement.Infrastructure.Data.Context;
using System.Data;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString, b => b.MigrationsAssembly("OrderManagement.Infrastructure")));

//builder.Services.AddSingleton<IMongoClient>(sp =>
//{
//    var connectionString = builder.Configuration.GetConnectionString("MongoDbConnection");
//    return new MongoClient(connectionString);
//});

BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

builder.Services.AddSingleton<IMongoClient>(_ =>
{
    var conn = builder.Configuration.GetConnectionString("MongoDbConnection");
    var settings = MongoClientSettings.FromConnectionString(conn);
    //settings.GuidRepresentation = GuidRepresentation.Standard;
    return new MongoClient(settings);
});

builder.Services.AddScoped(sp =>
{
    var client = sp.GetRequiredService<IMongoClient>();
    var dbName = builder.Configuration.GetConnectionString("MongoDbDatabase");
    return client.GetDatabase(dbName);
});

builder.Services.AddScoped<IDbConnection>(_ =>
    new SqlConnection(connectionString));

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateOrderHandler).Assembly));
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddRepositories(builder.Configuration);

builder.Services.AddCors(options => {
    options.AddPolicy("DefaultPolicy", policy => {
        policy.WithOrigins("http://localhost:4200") // URL padrão do Angular
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Antes do app.Run()
app.UseCors("DefaultPolicy");

app.Run();
