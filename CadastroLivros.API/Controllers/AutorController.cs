using Microsoft.AspNetCore.Mvc;
using CadastroLivros.API.Models;
using CadastroLivros.API.Repositories;

namespace CadastroLivros.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AutorController : ControllerBase
    {
        private readonly IAutorRepository _repository;

        public AutorController(IAutorRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_repository.ObterTodos());
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var autor = _repository.ObterPorId(id);
            
            if (autor == null)
            {
                return NotFound( new { message = "Autor não encontrado." });
            }

            return Ok(autor);
        }

        [HttpPost]
        public IActionResult Post([FromBody] Autor autor)
        {
            if (string.IsNullOrWhiteSpace(autor.Nome))
                return BadRequest("O nome do autor é obrigatório.");

            _repository.Adicionar(autor);
            return Ok();
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, Autor autor)
        {
            autor.CodAu = id;
            _repository.Atualizar(autor);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _repository.Excluir(id);
            return NoContent();
        }
    }
}