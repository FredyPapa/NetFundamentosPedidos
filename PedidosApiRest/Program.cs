using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PedidosApiRest.Comun;
using PedidosApiRest.Database;
using PedidosApiRest.Dto;
using PedidosApiRest.Extensiones;
using PedidosApiRest.Interfaces;
using PedidosApiRest.Models;
using PedidosApiRest.Repositorios;

var builder = WebApplication.CreateBuilder(args);

//Configurar CORS
var corsConfiguration = "ApiRestCORS";

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//Para indicar que vamos a usar controladores
builder.Services.AddControllers();

//Configurar CORS
builder.Services.AddCors(config =>
{
    config.AddPolicy(corsConfiguration, policy =>
    {
        policy.AllowAnyOrigin()
        .AllowAnyMethod()
        .AllowAnyHeader();
    });
});

//Para ADO.NET
builder.Services.AddScoped(_ =>
{
    var connectionString = builder.Configuration.GetConnectionString("GalaxyDb");
    var connection = new SqlConnection(connectionString);
    connection.Open();
    return connection;
});

//Para EntityFramework Core
builder.Services.AddDbContext<PedidosDbContext>(options =>
{
    //Esto es para SQL Server
    options.UseSqlServer(builder.Configuration.GetConnectionString("GalaxyDb"));
    options.EnableSensitiveDataLogging(); //Esto habilita los valores de los parámetros en los querys de EF Core

    //Esto es para PostgreSQL
    //options.UseNpgsql(builder.Configuration.GetConnectionString("GalaxyPostgres"));
});

builder.Services.AddScoped<IRepositorioClientes, RepositorioClientes>();
builder.Services.AddScoped<IRepositorioProductos, RepositorioProductos>();
builder.Services.AddScoped<IRepositorioPedidos, RepositorioPedidos>();
builder.Services.AddScoped<IRepositorioUsuarios, RepositorioUsuarios>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json","API REST de Pedidos v1"));
}

app.UseHttpsRedirection();

app.MapGet("api/test", () =>
{
    var response = new RespuestaData<int>();
    response.Data = 100;
    response.Resultado = true;
    response.Mensaje = "Todo Ok";

    return Results.Ok(response);
});

app.MapGet("api/test2", () =>
{
    var response = new RespuestaDataClase<Pedido>();
    response.Datos = new Pedido();
    response.Resultado = true;
    response.Mensaje = "Todo Ok";

    return Results.Ok(response);
});

app.MapPost("/api/login", async(LoginDto request,IRepositorioUsuarios repo) =>
{
    var response = new RespuestaData<bool>();
    
    var resultado = await repo.LoginAsync(request.Usuario,request.Password);

    response.Data = resultado;
    response.Resultado = resultado;
    response.Mensaje = resultado ? "Loging Ok" : "Login Failed";

    return Results.Ok(response);

});

app.MapPost("/api/Usuarios", async (Usuario request, IRepositorioUsuarios repo) =>
{
    var response = new RespuestaComun();

    await repo.AgregarAsync(request);

    response.Resultado = true;

    return Results.Ok(response);

});

app.MapControllers();

app.UseCors(corsConfiguration);

app.Run();

