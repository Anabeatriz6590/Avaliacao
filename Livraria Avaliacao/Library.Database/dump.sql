CREATE TABLE Livros (
    Id INT IDENTITY PRIMARY KEY,
    Titulo VARCHAR(200) NOT NULL,
    Autor VARCHAR(150) NOT NULL,
    QuantidadeDisponivel INT NOT NULL CHECK (QuantidadeDisponivel >= 0)
);

CREATE TABLE Emprestimos (
    Id INT IDENTITY PRIMARY KEY,
    LivroId INT NOT NULL,
    DataEmprestimo DATETIME NOT NULL,
    DataDevolucao DATETIME NULL,
    Status INT NOT NULL,
    CONSTRAINT FK_Emprestimos_Livros
        FOREIGN KEY (LivroId) REFERENCES Livros(Id)
);
