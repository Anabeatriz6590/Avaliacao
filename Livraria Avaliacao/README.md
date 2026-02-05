## Library.Database

Este repositório contém a estrutura de banco de dados do sistema de gerenciamento de biblioteca, responsável por armazenar informações sobre livros e empréstimos.


 ## Estrutura do Banco de Dados

O banco de dados é composto por duas tabelas principais, modeladas para garantir integridade dos dados e refletir as regras de negócio desse domínio.


## PRIMEIRA TABELA: Tabela Livros

- Responsável por armazenar os dados do acervo da biblioteca.

Campos

- Id: Identificador único do livro (PK)

- Titulo: Título do livro

- Autor: Autor do livro

- QuantidadeDisponivel: Quantidade de exemplares disponíveis para o empréstimo

## Regras que foram aplicadas:

- A quantidade disponível não pode ser negativa (CHECK >= 0)

- Os campos obrigatórios foram definidos como NOT NULL


## SEGUNDA TABELA: Tabela Emprestimos

- Responsável por registrar os empréstimos realizados no sistema.

Campos

- Id: Identificador único do empréstimo (PK)

- LivroId: Referência ao livro emprestado (FK)

- DataEmprestimo: Data em que o empréstimo foi realizado

- DataDevolucao: Data da devolução (opcional)

- Status: Situação do empréstimo (Ativo / Devolvido)

## Relacionamentos dessa Tabela:

- A Chave estrangeira (LivroId) vinculada à tabela Livros

O relacionamento é feito para garantir a integridade referencial entre LIVROS e EMPRESTIMOS


## dump.sql

- O arquivo dump.sql contém o script de criação das tabelas do banco de dados, conforme o modelo relacional definido.

## Esse script permite:

- Criar toda a estrutura do banco do zero

- Reproduzir o ambiente em qualquer instância SQL que for compatível


## Considerações Técnicas sobre a Estrutura:

- O modelo foi pensado para ser simples, claro e extensível

- O relacionamento entre LIVROS e EMPRESTIMOS assegura a consistência dos dados

- A coluna Status permite uma evolução futura do domínio (ex.: cancelado, atrasado, etc.)


## Como Utilizar

- Criar um banco de dados vazio em uma instância SQL Server

- Executar o script contido no arquivo dump.sql

- Integrar o banco à aplicação principal

## Considerações Finais:
- Eu acredito que alguns pontos ainda podem ser evoluídos, mas creio que a base está consistente e respeita as regras que foram estabelecidas.
- O código também está com a possibilidade de manutenções e evoluções futuras.