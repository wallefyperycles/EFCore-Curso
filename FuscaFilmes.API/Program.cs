using System.Text.Json.Serialization;
using FuscaFilmes.API.DbContexts;
using FuscaFilmes.API.Entities;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

//ESTA É A CONFIGURAÇÃO VINDA DO CONTEXT
builder.Services.AddDbContext<Context>(
    options => options.UseSqlite(builder.Configuration["ConnectionStrings:FuscaFilmesStr"])
);//SERVE PARA INJEÇÃO DE DEPENDÊNCIA DO CONTEXT

// using (var context = new Context())
// {
//     context.Database.EnsureCreated();//verifica se o banco de dados existe, se não existir ele cria
// }

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(options =>
{
    options.SerializerOptions.AllowTrailingCommas= true;//serve para ignorar vírgulas no final de arrays e objetos JSON
    options.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;//ignora ciclos de referência para evitar loops infinitos na serialização JSON(evita o loop do diretor e filmes)
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/diretores", (Context context) => //isto é um recurso ( https://dns/api/diretor)
{
    //não será mais usado o using pq o contexto está sendo injetado via parâmetro
    // using var context = new Context(); //using garante que o get foi usado e será fechado após o uso (libera memória e chama o dispose)
    return context.Diretores.Include(diretor => diretor.Filmes).ToList();//o diretor no contexto é uma variável local
})
.WithOpenApi();

app.MapPost("/diretores", (Context context, Diretor diretor) =>//recebe diretor como parâmetro
{
    // using var context = new Context();
    context.Diretores.Add(diretor);
    context.SaveChanges();
})
.WithOpenApi();

app.MapPut("/diretores/{diretorId}", (Context context, int diretorId, Diretor diretorNovo) =>//Context context é injetado automaticamente pelo framework
{
    // using var context = new Context();
    var diretor = context.Diretores.Find(diretorId);

    if(diretor != null)
    {
        diretor.Name = diretorNovo.Name;
        if(diretorNovo.Filmes.Count > 0)
        {
            diretor.Filmes.Clear();
            foreach(var filme in diretorNovo.Filmes)
            {
                diretor.Filmes.Add(filme);
            }
        }
    }
    context.SaveChanges();
})
.WithOpenApi();

app.MapDelete("/diretores/{diretorId}", (Context context, int diretorId) =>
{
    // using var context = new Context();
    var diretor = context.Diretores.Find(diretorId);//antes de deletar tem q pegar o elemento no banco de dados

    if (diretor != null)
        context.Diretores.Remove(diretor);

    context.SaveChanges();
})
.WithOpenApi();


app.Run();
