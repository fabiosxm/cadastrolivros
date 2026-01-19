/* DESAFIO TÉCNICO - CADASTRO DE LIVROS
   DDL - CRIAÇÃO DA ESTRUTURA DO BANCO DE DATOS
*/

-- Criação do Banco de Dados (Opcional, caso já não tenha criado)
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'LivrosDB')
BEGIN
    CREATE DATABASE LivrosDB;
END
GO

USE LivrosDB;
GO

-- Exclui a View e as Tabelas do banco
DROP VIEW vw_RelatorioLivros;
DROP TABLE Livro_Preco;
DROP TABLE Forma_Compra;
DROP TABLE Livro_Assunto;
DROP TABLE Livro_Autor;
DROP TABLE Livro;
DROP TABLE Assunto;
DROP TABLE Autor;

-- 1. Tabela de Autores
CREATE TABLE Autor (
    CodAu INT IDENTITY(1,1) NOT NULL,
    Nome VARCHAR(40) NOT NULL,
    CONSTRAINT PK_Autor PRIMARY KEY (CodAu)
);

-- 2. Tabela de Assuntos
CREATE TABLE Assunto (
    CodAs INT IDENTITY(1,1) NOT NULL,
    Descricao VARCHAR(20) NOT NULL,
    CONSTRAINT PK_Assunto PRIMARY KEY (CodAs)
);

-- 3. Tabela de Livros
CREATE TABLE Livro (
    Codl INT IDENTITY(1,1) NOT NULL,
    Titulo VARCHAR(40) NOT NULL,
    Editora VARCHAR(40) NOT NULL,
    Edicao INT NOT NULL,
    AnoPublicacao VARCHAR(4) NOT NULL,
    CONSTRAINT PK_Livro PRIMARY KEY (Codl)
);

-- Tabelas de Ligação (Relacionamentos N:N)
-- 4. Tabela de Autores dos Livros
CREATE TABLE Livro_Autor (
    Livro_Codl INT NOT NULL,
    Autor_CodAu INT NOT NULL,
    CONSTRAINT PK_Livro_Autor PRIMARY KEY (Livro_Codl, Autor_CodAu),
    CONSTRAINT FK_LivroAutor_Livro FOREIGN KEY (Livro_Codl) REFERENCES Livro(Codl) ON DELETE CASCADE,
    CONSTRAINT FK_LivroAutor_Autor FOREIGN KEY (Autor_CodAu) REFERENCES Autor(CodAu) ON DELETE CASCADE
);

-- 5. Tabela de Assuntos dos Livros
CREATE TABLE Livro_Assunto (
    Livro_Codl INT NOT NULL,
    Assunto_codAs INT NOT NULL,
    CONSTRAINT PK_Livro_Assunto PRIMARY KEY (Livro_Codl, Assunto_codAs),
    CONSTRAINT FK_LivroAssunto_Livro FOREIGN KEY (Livro_Codl) REFERENCES Livro(Codl) ON DELETE CASCADE,
    CONSTRAINT FK_LivroAssunto_Assunto FOREIGN KEY (Assunto_codAs) REFERENCES Assunto(CodAs) ON DELETE CASCADE
);

-- 6. Tabela de Formas de Compras (ex: balcão, self-service, internet, evento)
CREATE TABLE Forma_Compra (
    CodFc INT IDENTITY(1,1) NOT NULL,
    Descricao VARCHAR(30) NOT NULL,
    CONSTRAINT PK_Forma_Compra PRIMARY KEY (CodFc)
);

-- 7. Tabela de Preços dos Livros
CREATE TABLE Livro_Preco (
    Livro_Codl INT NOT NULL,
    FormaCompra_CodFc INT NOT NULL,
    Valor DECIMAL(18, 2) NOT NULL,
    CONSTRAINT PK_Livro_Preco PRIMARY KEY (Livro_Codl, FormaCompra_CodFc),
    CONSTRAINT FK_LivroPreco_Livro FOREIGN KEY (Livro_Codl) REFERENCES Livro(Codl) ON DELETE CASCADE,
    CONSTRAINT FK_LivroPreco_FormaCompra FOREIGN KEY (FormaCompra_CodFc) REFERENCES Forma_Compra(CodFc)
);
GO

-- Carga inicial de Canais de Venda (Conforme solicitado no desafio)
/*INSERT INTO Forma_Compra (CodFc, Descricao) VALUES 
(1, 'Balcão'), 
(2, 'Self-service'), 
(3, 'Internet'), 
(4, 'Evento');
GO
*/

-- View para o Relatório (junta os dados dos livros e facilita o agrupamento por autor)
CREATE VIEW vw_RelatorioLivros AS
SELECT
    A.CodAu AS Autor_CodAu,
    A.Nome AS AutorNome,
    L.Codl AS Codl,
    L.Titulo AS Titulo,
    L.Editora AS Editora,
    L.Edicao AS Edicao,
    L.AnoPublicacao AS AnoPublicacao,
    S.CodAs AS Assunto_CodAs,
    S.Descricao AS AssuntoDescricao,
    FC.CodFc AS FormaCompra_CodFc,
    FC.Descricao AS FormaCompraDescricao,
    LP.Valor AS Valor
FROM Autor A
LEFT JOIN Livro_Autor LA ON A.CodAu = LA.Autor_CodAu
LEFT JOIN Livro L ON LA.Livro_Codl = L.Codl
LEFT JOIN Livro_Assunto LS ON L.Codl = LS.Livro_Codl
LEFT JOIN Assunto S ON LS.Assunto_codAs = S.CodAs
LEFT JOIN Livro_Preco LP ON L.Codl = LP.Livro_Codl
LEFT JOIN Forma_Compra FC ON LP.FormaCompra_CodFc = FC.CodFc;
GO