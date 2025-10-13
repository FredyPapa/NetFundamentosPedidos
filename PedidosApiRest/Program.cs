using PedidosApiRest.Comun;
using PedidosApiRest.Dto;
using PedidosApiRest.Extensiones;
using PedidosApiRest.Interfaces;
using PedidosApiRest.Models;
using PedidosApiRest.Repositorios;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//Para indicar que vamos a usar controladores
builder.Services.AddControllers();

builder.Services.AddSingleton<IRepositorioClientes, RepositorioClientes>();
builder.Services.AddSingleton<IRepositorioProductos, RepositorioProductos>();
builder.Services.AddSingleton<IRepositorioPedidos, RepositorioPedidos>();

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

app.MapControllers();

app.Run();

