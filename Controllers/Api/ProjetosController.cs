using HomePageMVC.Data;
using HomePageMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace HomePageMVC.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjetosController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetTodos()
        {
            return Ok(ProjetosStore.Projetos);
        }

        [HttpGet("{id}")]
        public IActionResult GetPorId(int id)
        {
            Projeto? encontrado = null;

            foreach (var projeto in ProjetosStore.Projetos)
            {
                if (projeto.Id == id)
                {
                    encontrado = projeto;
                    break;
                }
            }

            if (encontrado == null)
            {
                return NotFound();
            }

            return Ok(encontrado);
        }

        [HttpPost]
        public IActionResult Criar([FromBody] Projeto novoProjeto)
        {
            if (novoProjeto == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            novoProjeto.Id = ProjetosStore.GerarProximoId();
            ProjetosStore.Projetos.Add(novoProjeto);

            return CreatedAtAction(nameof(GetPorId), new { id = novoProjeto.Id }, novoProjeto);
        }

       [HttpPut("{id}")]
        public IActionResult Atualizar(int id, [FromBody] Projeto projetoAtualizado)
        {
            if (projetoAtualizado == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            Projeto? existente = null;

            foreach (var projeto in ProjetosStore.Projetos)
            {
                if (projeto.Id == id)
                {
                    existente = projeto;
                    break;
                }
            }

            if (existente == null)
            {
                return NotFound();
            }

            existente.Titulo = projetoAtualizado.Titulo;
            existente.Descricao = projetoAtualizado.Descricao;
            existente.Tecnologia = projetoAtualizado.Tecnologia;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Apagar(int id)
        {
            Projeto? existente = null;

            foreach (var projeto in ProjetosStore.Projetos)
            {
                if (projeto.Id == id)
                {
                    existente = projeto;
                    break;
                }
            }

            if (existente == null)
            {
                return NotFound();
            }

            ProjetosStore.Projetos.Remove(existente);

            return NoContent();
        }
    }
}