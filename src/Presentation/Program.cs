using Presentation.Erros;
using Presentation.Pedidos;

var builder = WebApplication.CreateBuilder(args);

var atrasoMs = builder.Configuration.GetValue("Pedidos:AtrasoMilissegundos", 50);
if (atrasoMs < 0)
    atrasoMs = 0;

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<TratamentoErroDominio>();
builder.Services.AdicionarPedidos(TimeSpan.FromMilliseconds(atrasoMs));

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(opcoes =>
    {
        opcoes.SwaggerEndpoint("/swagger/v1/swagger.json", "Pedidos");
        opcoes.DocumentTitle = "Pedidos";
    });
}

if (!app.Environment.IsDevelopment())
    app.UseHttpsRedirection();

app.MapControllers();
app.Run();

/// <summary>
/// Ponto de entrada da API de pedidos.
/// </summary>
public partial class Program;
