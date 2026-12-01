using API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDataContext>();

var app = builder.Build();

List<Chamado> chamados = new List<Chamado>();

app.MapGet("/", () => "PedroHenriqueTonioloSerra");

//ENDPOINTS DE CHAMADO
//GET: http://localhost:5000/api/chamado/listar
app.MapGet("/api/chamado/listar", ([FromServices] AppDataContext ctx) =>
{
    if (ctx.Chamados.Any())
    {
        return Results.Ok(ctx.Chamados.ToList());
    }
    return Results.NotFound("Nenhum chamado encontrado");
});

//POST: http://localhost:5000/api/chamado/cadastrar
app.MapPost("/api/chamado/cadastrar", ([FromServices] AppDataContext ctx, [FromBody] Chamado chamado) =>
{
    ctx.Chamados.Add(chamado);
    ctx.SaveChanges();
    return Results.Created("", chamado);
});

//PATCH: http://localhost:5000/api/chamado/alterar/{id}
app.MapPatch("/api/chamado/alterar/{id}", ([FromServices] AppDataContext ctx, [FromRoute] int id) =>
{
    //Implementar a alteração do status do chamado
    Chamado? chamadoEncontrado = ctx.Chamados.Find(id);
    if (chamadoEncontrado is null)
    {
        return Results.NotFound("Chamado não encontrado!");
    }

    if (chamadoEncontrado.Status == "Em atendimento"){
        chamadoEncontrado.Status = "Resolvido";
        ctx.Chamados.Update(chamadoEncontrado);
        ctx.SaveChanges();
        return Results.Ok(chamadoEncontrado);
    }

    chamadoEncontrado.Status = "Em atendimento";
    ctx.Chamados.Update(chamadoEncontrado);
    ctx.SaveChanges();
    return Results.Ok(chamadoEncontrado);
});

//GET: http://localhost:5000/api/chamado/naoresolvidos
app.MapGet("/api/chamado/naoresolvidos", ([FromServices] AppDataContext ctx) =>
{
    //Implementar a listagem dos chamados não resolvidos
    if (ctx.Chamados.Count() == 0)
    {
        return Results.BadRequest("A lista de chamados está vazia");
    }

    List<Chamado> chamadosNaoResolvidos = new List<Chamado>();

    foreach (Chamado chamado in ctx.Chamados)
    {
        if (chamado.Status == "Aberto" || chamado.Status == "Em atendimento"){
            chamadosNaoResolvidos.Add(chamado);
        }
    }
    
    return Results.Ok(chamadosNaoResolvidos.ToList());
});

//GET: http://localhost:5000/api/chamado/resolvidos
app.MapGet("/api/chamado/resolvidos", ([FromServices] AppDataContext ctx) =>
{
    //Implementar a listagem dos chamados resolvidos
    if (ctx.Chamados.Count() == 0)
    {
        return Results.BadRequest("A lista de chamados está vazia");
    }

    List<Chamado> chamadosResolvidos = new List<Chamado>();

    foreach (Chamado chamado in ctx.Chamados)
    {
        if (chamado.Status != "Aberto" || chamado.Status != "Em atendimento"){
            chamadosResolvidos.Add(chamado);
        }
    }
    
    return Results.Ok(chamadosResolvidos.ToList());
});

app.Run();
