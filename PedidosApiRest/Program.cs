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

builder.Services.AddTransient<IRepositorioClientes, RepositorioClientes>();
builder.Services.AddTransient<IRepositorioProductos, RepositorioProductos>();
builder.Services.AddTransient<IRepositorioPedidos, RepositorioPedidos>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json","API REST de Pedidos v1"));
}

app.UseHttpsRedirection();

app.MapGet("api/Pedidos", () => Results.Ok(listaPedidos.ListarTodos()));
app.MapPost("api/Pedidos", (PedidoDto request) =>
{
    var response = new RespuestaComun();

    try
    {
        //Buscamos el cliente en base al ID
        var cliente = listaClientes.BuscarPorId(request.ClienteId);

        var pedido = new Pedido();
        pedido.Cliente = cliente;

        var items = new List<PedidoItem>();
        //Hacemos un foreach por la clase PedidoDto con los Items
        foreach (var itemDto in request.Productos)
        {
            //Buscamos el producto de la lista
            var producto = listaProductos.BuscarPorId(itemDto.ProductoId);

            items.Add(new PedidoItem()
            {
                Producto = producto,
                PrecioUnitario = itemDto.PrecioUnitario,
                Cantidad = itemDto.Cantidad,
                SubTotal = itemDto.Cantidad * itemDto.PrecioUnitario
            });
        }

        pedido.Productos = items;
        pedido.Total = items.Sum(i => i.SubTotal);

        listaPedidos.Agregar(pedido);

        response.Resultado = true;
        response.Mensaje = $"Pedido N° {pedido.NumeroPedido} creado exitosamente";
    }
    catch (Exception ex)
    {
        response.Mensaje = ex.Message;
    }

    return response.Resultado? Results.Ok(response):Results.BadRequest(response);
});

app.MapGet("api/Clientes/{filtro}", async (string filtro, IRepositorioClientes repositorio) => {
    var respuesta = new RespuestaData<List<Cliente>>();

    try
    {
        respuesta.Data = await repositorio.BuscarClientesAsync(filtro);
        respuesta.Resultado = true;
        respuesta.Mensaje = $"Lista cargada correctamente con {respuesta.Data.Count} registros";
    }
    catch (Exception ex)
    {
        respuesta.Resultado = false;
        respuesta.Mensaje= ex.Message;
    }

    return Results.Ok(respuesta);
});
app.MapGet("api/Clientes", async (IRepositorioClientes repositorio) => {
    var respuesta = new RespuestaData<List<Cliente>>();

    try
    {
        respuesta.Data = await repositorio.ListarTodosAsync();
        respuesta.Resultado = true;
        respuesta.Mensaje = $"Lista cargada correctamente con {listaClientes.Count} registros";
    }
    catch (Exception ex)
    {
        respuesta.Resultado = false;
        respuesta.Mensaje = ex.Message;
    }

    return Results.Ok(respuesta);
});
app.MapPost("api/Clientes", (Cliente request) =>
{
    var resultado = !string.IsNullOrEmpty(request.Direccion);    // resultado puede ser true o false dependiendo de la dirección
    request.Id = listaClientes.Count + 1;

    var response = new RespuestaData<Cliente>();
    response.Resultado = resultado;
    response.Mensaje = resultado ? "Se agregó el cliente correctamente" : "La dirección es obligatoria";
    response.Data = request;
    //
    if(response.Resultado)
        listaClientes.Agregar(request);
    //
    return response.Resultado ? Results.Ok(response):Results.BadRequest(response);

});

app.MapGet("api/Productos", () => 
{
    var resultado = listaProductos.ListarTodos();
    return Results.Ok(resultado.OrdenarDescendente());
});

app.MapGet("api/Productos/{valor:int}", (int valor) =>
{
    var resultado = listaProductos.ListarTodos();
    return Results.Ok(resultado.Filtrar(valor));
});

app.MapPost("api/Productos", (Producto request) =>
{
    var resultado = request.Precio > 0;
    //
    var response = new RespuestaComun();
    response.Resultado = resultado;
    response.Mensaje = resultado ? "Se agregó el producto correctamente" : "El precio debe ser mayor a 0";
    //
    if (response.Resultado)
        listaProductos.Agregar(request,"Desde el API de Productos");
    //
    return response.Resultado ? Results.Ok(response) : Results.BadRequest(response);

});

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

app.Run();

