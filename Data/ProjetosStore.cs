using System.Collections.Generic;
using HomePageMVC.Models;

namespace HomePageMVC.Data
{
    public static class ProjetosStore
    {
        public static readonly List<Projeto> Projetos = new List<Projeto>
        {
           new Projeto { Id = 1, Titulo = "Portfólio MVC", Descricao = "Migração bem-sucedida de site estático para ASP.NET Core MVC.", Tecnologia = "C# / MVC" },
           new Projeto { Id = 2, Titulo = "Landing Page", Descricao = "Página de apresentação responsiva focada na experiência mobile.", Tecnologia = "HTML / CSS" },
           new Projeto { Id = 3, Titulo = "App de Tarefas", Descricao = "Pequena aplicação interativa em JavaScript puro para gestão diária.", Tecnologia = "JavaScript" },
           new Projeto { Id = 4, Titulo = "Gestor de Stock", Descricao = "Sistema simples de controlo e listagem de produtos.", Tecnologia = "C# / LINQ" },
           new Projeto { Id = 5, Titulo = "Blog Pessoal", Descricao = "Plataforma de artigos dinâmicos com suporte a comentários.", Tecnologia = "Bootstrap 5" }
        };

        private static int _proximoId = 6;

        public static int GerarProximoId()
        {
            int idAtual = _proximoId;
            _proximoId++;
            return idAtual;
        }
    }
}