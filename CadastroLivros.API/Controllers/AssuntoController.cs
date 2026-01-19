using Microsoft.AspNetCore.Mvc;
using CadastroLivros.API.Models;
using CadastroLivros.API.Repositories;

namespace CadastroLivros.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AssuntoController : ControllerBase
    {
        private readonly IAssuntoRepository _repository;

        public AssuntoController(IAssuntoRepository repository)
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
            var assunto = _repository.ObterPorId(id);

            if (assunto == null)
            {
                return NotFound( new { message = "Assunto não encontrado." });
            }

            return Ok(assunto);
        }

        [HttpPost]
        public IActionResult Post([FromBody] Assunto assunto)
        {
            if (string.IsNullOrWhiteSpace(assunto.Descricao))
                return BadRequest("O nome do assunto é obrigatório.");

            _repository.Adicionar(assunto);
            return Ok();
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, Assunto assunto) {
            assunto.CodAs = id;
            _repository.Atualizar(assunto);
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