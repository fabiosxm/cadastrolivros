using Microsoft.AspNetCore.Mvc;
using CadastroLivros.API.Models;
using CadastroLivros.API.Repositories;
using CadastroLivros.API.Services;

namespace CadastroLivros.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LivroController : ControllerBase
    {
        private readonly IRelatorioService _relatorioService;
        private readonly ILivroRepository _repository;

        public LivroController(IRelatorioService relatorioService, ILivroRepository repository)
        {
            _relatorioService = relatorioService;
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
            var livro = _repository.ObterPorId(id);
            
            if (livro == null)
            {
                return NotFound( new { message = "Livro não encontrado." });
            }

            return Ok(livro);
        }

        [HttpPost]
        public IActionResult Post([FromBody] Livro livro)
        {
            if (string.IsNullOrWhiteSpace(livro.Titulo))
                return BadRequest("O título do livro é obrigatório.");

            _repository.Adicionar(livro);
            return Ok();
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, Livro livro)
        {
            livro.Codl = id;
            _repository.Atualizar(livro);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _repository.Excluir(id);
            return NoContent();
        }

        [HttpGet("relatorio-dados")]
        public IActionResult GetDadosRelatorio()
        {
            // 1. Pega a lista plana do ADO.NET
            IEnumerable<Autor> dadosBrutos = _repository.ListarDadosDaView();

            return Ok(dadosBrutos);
        }

        [HttpGet("exportar-pdf")]
        public IActionResult ExportarPdf()
        {
            // 1. Pega os dados brutos e agrupa (use a mesma função que criou para o GET JSON)
            IEnumerable<Autor> dadosBrutos = _repository.ListarDadosDaView();
            List<Autor> dados = dadosBrutos.ToList();

            // 2. Gera os bytes do PDF
            byte[] pdfBytes = _relatorioService.GerarRelatorioPdf(dados);

            // 3. Retorna o arquivo para o navegador
            return File(pdfBytes, "application/pdf", "RelatorioAcervo.pdf");
        }
    }
}