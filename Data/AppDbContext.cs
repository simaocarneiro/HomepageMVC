using HomePageMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace HomePageMVC.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Projeto> Projetos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Projeto>().HasData(
                new Projeto { Id = 1, Titulo = "Portfólio MVC", Descricao = "Aplicação web desenvolvida em ASP.NET Core MVC.", Tecnologia = "C# / ASP.NET Core" },
                new Projeto { Id = 2, Titulo = "Landing Page", Descricao = "Página de apresentação responsiva focada na experiência mobile.", Tecnologia = "HTML / CSS" },
                new Projeto { Id = 3, Titulo = "App de Tarefas", Descricao = "Pequena aplicação interativa em JavaScript puro para gestão diária.", Tecnologia = "JavaScript" },
                new Projeto { Id = 4, Titulo = "Gestor de Stock", Descricao = "Sistema simples de controlo e listagem de produtos.", Tecnologia = "C# / LINQ" },
                new Projeto { Id = 5, Titulo = "Blog Pessoal", Descricao = "Plataforma de artigos dinâmicos com suporte a comentários.", Tecnologia = "Bootstrap 5" }
            );
        }
    }
}