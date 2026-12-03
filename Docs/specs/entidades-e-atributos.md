# Entidades e Atributos — Sistema de Biblioteca

## 1. Entidades Identificadas

| Entidade | Por que ela existe no sistema? | Com quais outras entidades se relaciona? |
| :--- | :--- | :--- |
| **Aluno** | Representa o aluno cadastrado que utiliza a biblioteca e realiza empréstimos. | Empréstimo |
| **Livro** | Representa os livros pertencentes ao acervo da biblioteca. | ItemEmprestimo |
| **Funcionario** | Representa o funcionário da biblioteca responsável pelo atendimento e registro dos empréstimos. | Empréstimo |
| **Emprestimo** | Representa uma operação de empréstimo realizada por um aluno e registrada por um funcionário. | Aluno, Funcionario e ItemEmprestimo |
| **ItemEmprestimo** | Representa cada livro incluído em uma operação de empréstimo (tabela associativa N:N). | Emprestimo e Livro |

---

## 2. Atributos das Entidades

### 2.1 Entidade: `aluno`

| Atributo | O que representa? | Tipo de dado | Restrições |
| :--- | :--- | :--- | :--- |
| `matricula` | Número de matrícula único do aluno. | `INTEGER` | `PRIMARY KEY` |
| `nome` | Nome completo do aluno. | `VARCHAR(100)` | `NOT NULL` |
| `data_nascimento` | Data de nascimento do aluno. | `DATE` | `NOT NULL` |
| `email` | Endereço de e-mail para contato. | `VARCHAR(150)` | `NOT NULL`, `UNIQUE` |
| `telefone` | Telefone para contato. | `VARCHAR(20)` | `NOT NULL` |

### 2.2 Entidade: `livro`

| Atributo | O que representa? | Tipo de dado | Restrições |
| :--- | :--- | :--- | :--- |
| `id_livro` | Identificador único do livro no sistema. | `INTEGER` | `PRIMARY KEY`, `IDENTITY` |
| `titulo` | Título da obra. | `VARCHAR(150)` | `NOT NULL` |
| `autor` | Autor da obra. | `VARCHAR(100)` | `NOT NULL` |
| `editora` | Editora responsável pela publicação. | `VARCHAR(100)` | `NOT NULL` |
| `ano_publicacao` | Ano de publicação do livro. | `INTEGER` | `NOT NULL` |
| `isbn` | Código internacional padrão do livro. | `VARCHAR(20)` | `NOT NULL`, `UNIQUE` |
| `quantidade_total` | Total de exemplares pertencentes ao acervo. | `INTEGER` | `NOT NULL`, `>= 0` |
| `quantidade_disponivel` | Exemplares disponíveis no momento para empréstimo. | `INTEGER` | `NOT NULL`, `>= 0` e `<= quantidade_total` |

### 2.3 Entidade: `funcionario`

| Atributo | O que representa? | Tipo de dado | Restrições |
| :--- | :--- | :--- | :--- |
| `id_funcionario` | Identificador único do funcionário. | `INTEGER` | `PRIMARY KEY`, `IDENTITY` |
| `nome` | Nome completo do funcionário. | `VARCHAR(100)` | `NOT NULL` |

### 2.4 Entidade: `emprestimo`

| Atributo | O que representa? | Tipo de dado | Restrições |
| :--- | :--- | :--- | :--- |
| `id_emprestimo` | Identificador único da operação de empréstimo. | `INTEGER` | `PRIMARY KEY`, `IDENTITY` |
| `matricula` | Matrícula do aluno que realizou o empréstimo. | `INTEGER` | `NOT NULL`, `FOREIGN KEY (aluno)` |
| `id_funcionario` | Funcionário que registrou o empréstimo. | `INTEGER` | `NOT NULL`, `FOREIGN KEY (funcionario)` |
| `data_emprestimo` | Data em que o empréstimo foi realizado. | `DATE` | `NOT NULL` |
| `data_prevista_devolucao` | Data prevista para devolução dos livros. | `DATE` | `NOT NULL`, `>= data_emprestimo` |
| `data_devolucao` | Data efetiva da devolução (nula enquanto em aberto). | `DATE` | `NULL` ou `>= data_emprestimo` |

### 2.5 Entidade: `item_emprestimo`

| Atributo | O que representa? | Tipo de dado | Restrições |
| :--- | :--- | :--- | :--- |
| `id_emprestimo` | Identifica a operação de empréstimo. | `INTEGER` | `PRIMARY KEY`, `FOREIGN KEY (emprestimo)` |
| `id_livro` | Identifica o livro incluído no empréstimo. | `INTEGER` | `PRIMARY KEY`, `FOREIGN KEY (livro)` |

---

## 3. Relacionamentos

- **Aluno (1) —— (N) Empréstimo:** Um aluno pode realizar vários empréstimos ao longo do tempo, mas apenas um em aberto por vez.
- **Funcionário (1) —— (N) Empréstimo:** Um funcionário pode registrar diversos empréstimos.
- **Empréstimo (1) —— (N) ItemEmprestimo:** Cada empréstimo pode conter de 1 até 3 livros diferentes.
- **Livro (1) —— (N) ItemEmprestimo:** Um mesmo livro pode constar em vários registros de empréstimos ao longo do tempo.
