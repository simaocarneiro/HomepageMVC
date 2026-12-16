using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HomePageMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HomePageMVC.Data;
using Microsoft.EntityFrameworkCore;

namespace HomePageMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Sobre()
        {
            return View();
        }

        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> Projetos(string? termo)
        {
            var perfil = new Perfil
            {
                Nome = "Simão",
                Cargo = "Desenvolvedor Web em Formação",
                AnosExperiencia = 1
            };

            IQueryable<Projeto> query = _context.Projetos.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(termo))
            {
                string pesquisa = termo.Trim();

                query = query.Where(p =>
                    p.Titulo.Contains(pesquisa) ||
                    p.Descricao.Contains(pesquisa) ||
                    p.Tecnologia.Contains(pesquisa));
            }

            List<Projeto> projetosFiltrados = await query.ToListAsync();

            var viewModel = new ProjetosPerfilViewModel
            {
                PerfilInfo = perfil,
                ListaProjetos = projetosFiltrados
            };

            ViewData["TermoPesquisa"] = termo;

            return View(viewModel);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Criar()
        {
            return View(new Projeto());
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Criar(Projeto novoProjeto)
        {
            if (!ModelState.IsValid)
            {
                return View(novoProjeto);
            }

            _context.Projetos.Add(novoProjeto);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Projetos));
        }

        [HttpGet]
        [Authorize(Policy = "PodeEditarProjetos")]
        public async Task<IActionResult> Editar(int id)
        {
            var projetoExistente = await _context.Projetos
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (projetoExistente == null)
            {
                return NotFound();
            }

            return View(projetoExistente);
        }

        [HttpPost]
        [Authorize(Policy = "PodeEditarProjetos")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(Projeto projetoEditado)
        {
            if (!ModelState.IsValid)
            {
                return View(projetoEditado);
            }

            var projetoExistente = await _context.Projetos
                .FirstOrDefaultAsync(p => p.Id == projetoEditado.Id);

            if (projetoExistente == null)
            {
                return NotFound();
            }

            projetoExistente.Titulo = projetoEditado.Titulo;
            projetoExistente.Descricao = projetoEditado.Descricao;
            projetoExistente.Tecnologia = projetoEditado.Tecnologia;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Projetos));
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Apagar(int id)
        {
            var projetoExistente = await _context.Projetos
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (projetoExistente == null)
            {
                return NotFound();
            }

            return View(projetoExistente);
        }

        [HttpPost, ActionName("Apagar")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarApagar(int id)
        {
            var projetoParaRemover = await _context.Projetos
                .FirstOrDefaultAsync(p => p.Id == id);

            if (projetoParaRemover != null)
            {
                _context.Projetos.Remove(projetoParaRemover);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Projetos));
        }

        public IActionResult Contato()
        {
            return View();
        }
    }
}
