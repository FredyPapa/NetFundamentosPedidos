using PedidosApiRest.Comun;
using PedidosApiRest.Dto;
using PedidosApiRest.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

var listaCliente = new List<Cliente>();
/*{
    new Cliente(){Id=1,Nombres="Fredy",Apellidos="Papa",Direccion="Puente Piedra"},
    new Cliente(){Id=1,Nombres="Magda",Apellidos="Vera",Direccion="Puente Piedra"},
    new Cliente(){Id=1,Nombres="Magda Tulita",Apellidos="Papa Vera",Direccion="Puente Piedra"}
};*/
var listaProductos = new List<Producto>();
var listaPedidos = new List<Pedido>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json","API REST de Pedidos v1"));
}

app.UseHttpsRedirection();

app.MapGet("api/Pedidos", () => Results.Ok(listaPedidos));
app.MapPost("api/Pedidos", (PedidoDto request) =>
{
    var response = new RespuestaComun();

    //Buscamos el cliente en base al ID
    var cliente = listaCliente.FirstOrDefault(c => c.Id == request.ClienteId);
    if(cliente is null)
    {
        response.Mensaje = "No se encontró el cliente";
        return Results.BadRequest(response);
    }

    var pedido = new Pedido();
    pedido.Cliente = cliente;

    var items = new List<PedidoItem>();
    //Hacemos un foreach por la clase PedidoDto con los Items
    foreach(var itemDto in request.Productos)
    {
        //Buscamos el producto de la lista
        var producto = listaProductos.FirstOrDefault(p => p.Id == itemDto.ProductoId);
        if(producto is null)
        {
            response.Mensaje = $"El ID {itemDto.ProductoId} no existe en la lista de productos";
            return Results.BadRequest(response);
        }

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

    pedido.NumeroPedido = $"PED-{(listaPedidos.Count + 1):0000}";

    listaPedidos.Add(pedido);

    return Results.Ok();
});

app.MapGet("api/Clientes", () => {
    var respuesta = new RespuestaData<List<Cliente>>();

    respuesta.Data = listaCliente;
    respuesta.Resultado = true;
    respuesta.Mensaje = $"Lista cargada correctamente con {listaCliente.Count} registros";

    return Results.Ok(respuesta);
});
app.MapPost("api/Clientes", (Cliente request) =>
{
    var resultado = !string.IsNullOrEmpty(request.Direccion);    // resultado puede ser true o false dependiendo de la dirección
    request.Id = listaCliente.Count + 1;

    var response = new RespuestaData<Cliente>();
    response.Resultado = resultado;
    response.Mensaje = resultado ? "Se agregó el cliente correctamente" : "La dirección es obligatoria";
    response.Data = request;
    //
    if(response.Resultado)
        listaCliente.Add(request);
    //
    return response.Resultado ? Results.Ok(response):Results.BadRequest(response);

});

app.MapGet("api/Productos", () => Results.Ok(listaProductos));
app.MapPost("api/Productos", (Producto request) =>
{
    var resultado = request.Precio > 0;
    request.Id = listaProductos.Count + 1;
    //
    var response = new RespuestaComun();
    response.Resultado = resultado;
    response.Mensaje = resultado ? "Se agregó el producto correctamente" : "El precio debe ser mayor a 0";
    //
    if (response.Resultado)
        listaProductos.Add(request);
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

app.Run();

