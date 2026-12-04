using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace HomePageMVC.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class PokeController : ControllerBase
    {
        private readonly HttpClient _httpClient;

        public PokeController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        
        [HttpGet("random")]
        public async Task<IActionResult> GetRandom()
        {
            int idAleatorio = Random.Shared.Next(1, 1026);
            string url = $"https://pokeapi.co/api/v2/pokemon/{idAleatorio}";

            HttpResponseMessage resposta = await _httpClient.GetAsync(url);
            if (!resposta.IsSuccessStatusCode)
            {
                return StatusCode((int)resposta.StatusCode, "Erro ao consultar a PokeAPI.");
            }

            string json = await resposta.Content.ReadAsStringAsync();
            using JsonDocument doc = JsonDocument.Parse(json);
            JsonElement root = doc.RootElement;

            int id = root.GetProperty("id").GetInt32();
            string nome = root.GetProperty("name").GetString() ?? "";

            string tipoPrincipal = "desconhecido";
            if (root.TryGetProperty("types", out JsonElement typesElement) && typesElement.GetArrayLength() > 0)
            {
                tipoPrincipal = typesElement[0]
                    .GetProperty("type")
                    .GetProperty("name")
                    .GetString() ?? "desconhecido";
            }

            var resultado = new
            {
                Id = id,
                Nome = nome,
                TipoPrincipal = tipoPrincipal
            };

            return Ok(resultado);
        }
    }
}