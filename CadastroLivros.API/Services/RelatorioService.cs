using System.Xml.Serialization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using CadastroLivros.API.Models;
using CadastroLivros.API.Repositories;

namespace CadastroLivros.API.Services
{
    public class RelatorioService : IRelatorioService
    {
        private readonly ILivroRepository _repository;

        public RelatorioService(ILivroRepository repository)
        {
            _repository = repository;
        }

        public byte[] GerarRelatorioPdf(List<Autor> autores)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(1, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    
                    // Cabeçalho
                    page.Header().Row(row => {
                        row.RelativeItem().Column(col => {
                            col.Item().Text("Relatório de Autores").FontSize(20).SemiBold().FontColor(Colors.Blue.Medium);
                            col.Item().Text($"Gerado em: {DateTime.Now:dd/MM/yyyy HH:mm}").FontSize(10);
                        });
                    });

                    page.Content().PaddingVertical(10).Column(column =>
                    {
                        foreach (var autor in autores)
                        {
                            // BLOCO DO AUTOR
                            column.Item().Background(Colors.Grey.Lighten3).Padding(5).Text($"AUTOR: {autor.Nome}").Bold();

                            foreach (var livro in autor.Livros)
                            {
                                // BLOCO DO LIVRO
                                column.Item().PaddingLeft(15).PaddingTop(5).Column(lCol => {
                                    lCol.Item().Text(livro.Titulo).FontSize(12).SemiBold();
                                    lCol.Item().Text(text => {
                                        text.Span("Ano: ").Bold().FontSize(10);
                                        text.Span(livro.AnoPublicacao).FontSize(10).Italic();
                                    });
                                    // CONCATENAÇÃO DE ASSUNTOS (Mesma lógica da página)
                                    lCol.Item().Text(text => {
                                        text.Span("Assuntos: ").Bold().FontSize(10);
                                        text.Span(string.Join(", ", livro.Assuntos.Select(a => a.Descricao))).FontSize(10).Italic();
                                    });

                                    // TABELA DE PREÇOS DO LIVRO
                                    lCol.Item().PaddingTop(2).PaddingBottom(10).Table(table => {
                                        table.ColumnsDefinition(cd => {
                                            cd.RelativeColumn(); // Forma de Compra
                                            cd.ConstantColumn(80); // Valor
                                        });

                                        table.Header(header => {
                                            header.Cell().BorderBottom(1).PaddingBottom(2).Text("Forma de Compra").FontSize(9).Bold();
                                            header.Cell().BorderBottom(1).PaddingBottom(2).AlignRight().Text("Valor").FontSize(9).Bold();
                                        });

                                        foreach (var preco in livro.Precos) {
                                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten4).Text(preco.FormaCompra.Descricao).FontSize(9);
                                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten4).AlignRight().Text(preco.Preco.ToString("C")).FontSize(9);
                                        }
                                    });
                                });
                            }
                            column.Item().PaddingVertical(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                        }
                    });

                    page.Footer().AlignCenter().Text(x => {
                        x.Span("Página ");
                        x.CurrentPageNumber();
                    });
                });
            }).GeneratePdf();
        }
    }
}