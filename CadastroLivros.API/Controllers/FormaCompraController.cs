using Microsoft.AspNetCore.Mvc;
using CadastroLivros.API.Models;
using CadastroLivros.API.Repositories;

namespace CadastroLivros.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FormaCompraController : ControllerBase
    {
        private readonly IFormaCompraRepository _repository;

        public FormaCompraController(IFormaCompraRepository repository)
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
            var formaCompra = _repository.ObterPorId(id);
            
            if (formaCompra == null)
            {
                return NotFound( new { message = "Forma de compra não encontrada." });
            }

            return Ok(formaCompra);
        }

        [HttpPost]
        public IActionResult Post([FromBody] FormaCompra formaCompra)
        {
            if (string.IsNullOrWhiteSpace(formaCompra.Descricao))
                return BadRequest("A descrição da forma de compra é obrigatória.");

            _repository.Adicionar(formaCompra);
            return Ok();
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, FormaCompra formaCompra)
        {
            formaCompra.CodFc = id;
            _repository.Atualizar(formaCompra);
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