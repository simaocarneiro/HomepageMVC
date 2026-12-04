using System;
using System.Collections.Generic;
using HomePageMVC.Models;
using Microsoft.AspNetCore.Mvc;
using HomePageMVC.Data;

namespace HomePageMVC.Controllers
{
    public class HomeController : Controller
    {

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Sobre()
        {
            return View();
        }

        public IActionResult Projetos(string? termo)
        {
            var perfil = new Perfil
            {
                Nome = "Simão",
                Cargo = "Desenvolvedor Web em Formação",
                AnosExperiencia = 1
            };

            var projetosFiltrados = new List<Projeto>();

            if (!string.IsNullOrWhiteSpace(termo))
            {
                string pesquisa = termo.Trim();

                foreach (var projeto in ProjetosStore.Projetos)
                {
                    bool correspondeTitulo = projeto.Titulo.Contains(pesquisa, StringComparison.OrdinalIgnoreCase);
                    bool correspondeDescricao = projeto.Descricao.Contains(pesquisa, StringComparison.OrdinalIgnoreCase);
                    bool correspondeTecnologia = projeto.Tecnologia.Contains(pesquisa, StringComparison.OrdinalIgnoreCase);

                    if (correspondeTitulo || correspondeDescricao || correspondeTecnologia)
                    {
                        projetosFiltrados.Add(projeto);
                    }
                }
            }
            else
            {
                foreach (var projeto in ProjetosStore.Projetos)
                {
                    projetosFiltrados.Add(projeto);
                }
            }

            var viewModel = new ProjetosPerfilViewModel
            {
                PerfilInfo = perfil,
                ListaProjetos = projetosFiltrados
            };

            ViewData["TermoPesquisa"] = termo;

            return View(viewModel);
        }

        [HttpGet]
        public IActionResult Criar()
        {
            return View(new Projeto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Criar(Projeto novoProjeto)
        {
            if (!ModelState.IsValid)
            {
                return View(novoProjeto);
            }

            novoProjeto.Id = ProjetosStore.GerarProximoId();
            ProjetosStore.Projetos.Add(novoProjeto);

            return RedirectToAction("Projetos");
        }

        [HttpGet]
        public IActionResult Editar(int id)
        {
            Projeto? projetoExistente = null;

            foreach (var p in ProjetosStore.Projetos)
            {
                if (p.Id == id)
                {
                    projetoExistente = p;
                    break;
                }
            }

            if (projetoExistente == null)
            {
                return NotFound();
            }

            var copia = new Projeto
            {
                Id = projetoExistente.Id,
                Titulo = projetoExistente.Titulo,
                Descricao = projetoExistente.Descricao,
                Tecnologia = projetoExistente.Tecnologia
            };

            return View(copia);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(Projeto projetoEditado)
        {
            if (!ModelState.IsValid)
            {
                return View(projetoEditado);
            }

            Projeto? projetoExistente = null;

            foreach (var p in ProjetosStore.Projetos)
            {
                if (p.Id == projetoEditado.Id)
                {
                    projetoExistente = p;
                    break;
                }
            }

            if (projetoExistente == null)
            {
                return NotFound();
            }

            projetoExistente.Titulo = projetoEditado.Titulo;
            projetoExistente.Descricao = projetoEditado.Descricao;
            projetoExistente.Tecnologia = projetoEditado.Tecnologia;

            return RedirectToAction("Projetos");
        }

        [HttpGet]
        public IActionResult Apagar(int id)
        {
            Projeto? projetoExistente = null;

            foreach (var p in ProjetosStore.Projetos)
            {
                if (p.Id == id)
                {
                    projetoExistente = p;
                    break;
                }
            }

            if (projetoExistente == null)
            {
                return NotFound();
            }

            return View(projetoExistente);
        }

        [HttpPost, ActionName("Apagar")]
        [ValidateAntiForgeryToken]
        public IActionResult ConfirmarApagar(int id)
        {
            Projeto? projetoParaRemover = null;

            foreach (var p in ProjetosStore.Projetos)
            {
                if (p.Id == id)
                {
                    projetoParaRemover = p;
                    break;
                }
            }

            if (projetoParaRemover != null)
            {
                ProjetosStore.Projetos.Remove(projetoParaRemover);
            }

            return RedirectToAction("Projetos");
        }

        public IActionResult Contato()
        {
            return View();
        }
    }
}