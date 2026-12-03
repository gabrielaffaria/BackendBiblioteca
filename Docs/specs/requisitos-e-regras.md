# Requisitos e Regras de Negócio — Sistema de Biblioteca

## 1. Requisitos Funcionais (RF)

- **RF01:** O sistema deverá permitir o cadastro de alunos.
- **RF02:** O sistema deverá permitir a consulta dos alunos cadastrados.
- **RF03:** O sistema deverá permitir o cadastro de livros no acervo.
- **RF04:** O sistema deverá permitir a consulta dos livros cadastrados.
- **RF05:** O sistema deverá permitir o registro de uma nova operação de empréstimo por um funcionário.
- **RF06:** O sistema deverá permitir incluir livros em um empréstimo.
- **RF07:** O sistema deverá permitir registrar até três livros diferentes em uma mesma operação de empréstimo.
- **RF08:** O sistema deverá permitir registrar a devolução de um empréstimo, preenchendo a data de devolução.
- **RF09:** O sistema deverá atualizar (reduzir) a quantidade disponível de um livro quando ocorrer um empréstimo.
- **RF10:** O sistema deverá atualizar (aumentar) a quantidade disponível de um livro quando ocorrer uma devolução.
- **RF11:** O sistema deverá permitir consultar todos os empréstimos realizados.
- **RF12:** O sistema deverá permitir identificar os empréstimos que ainda estão em aberto (`data_devolucao IS NULL`).
- **RF13:** O sistema deverá permitir consultar os empréstimos já finalizados.

---

## 2. Requisitos Não Funcionais (RNF)

- **RNF01:** O sistema deverá apresentar informações de forma clara e objetiva para o usuário durante o atendimento.
- **RNF02:** O sistema deverá possuir utilização simples e intuitiva para os funcionários da biblioteca.
- **RNF03:** Os dados cadastrados deverão permanecer armazenados de forma persistente em banco de dados relacional (PostgreSQL) mesmo após o encerramento da aplicação.
- **RNF04:** A aplicação deverá possuir organização modular que facilite manutenção e evolução futura.
- **RNF05:** A aplicação deverá utilizar separação de responsabilidades entre suas camadas (Model, Repository/Data, Service, Controller/Endpoints).

---

## 3. Regras de Negócio (RN)

- **RN01:** O aluno deve estar previamente cadastrado no sistema para realizar um empréstimo.
- **RN02:** Um livro somente poderá ser incluído em um empréstimo quando houver pelo menos um exemplar disponível (`quantidade_disponivel >= 1`).
- **RN03:** Sempre que um livro for emprestado, sua quantidade disponível deverá diminuir em 1 unidade.
- **RN04:** Sempre que um livro for devolvido, sua quantidade disponível deverá aumentar em 1 unidade.
- **RN05:** A quantidade disponível de um livro nunca poderá ser menor que zero (`quantidade_disponivel >= 0`).
- **RN06:** A quantidade disponível de um livro nunca poderá ser maior que a quantidade total de exemplares cadastrados (`quantidade_disponivel <= quantidade_total`).
- **RN07:** Cada operação de empréstimo pertence a apenas um aluno e poderá conter no máximo 3 livros diferentes.
- **RN08:** Um aluno não poderá realizar um novo empréstimo enquanto possuir outro empréstimo ainda não finalizado (`data_devolucao IS NULL`).
- **RN09:** Um empréstimo somente será considerado finalizado após a devolução dos livros relacionados a ele e o registro da `data_devolucao`.
