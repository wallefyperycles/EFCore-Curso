using System;
using FuscaFilmes.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace FuscaFilmes.API.DbContexts;

public class Context(DbContextOptions<Context> options) : DbContext(options)//NECESSÁRIO PARA INJEÇÃO DE DEPENDENCIA
{
    public DbSet<Filme> Filmes { get; set; }
    public DbSet<Diretor> Diretores { get; set; }

    //ESTA PARTE FOI MOVIDA PARA PROGRAM.CS E PARA O appsettings.json
    // protected override void OnConfiguring(DbContextOptionsBuilder options)
    // => options.UseSqlite("Data Source = FuscaFilmes.db");

}
