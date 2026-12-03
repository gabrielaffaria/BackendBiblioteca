-- SPRINT 2 - SISTEMA DE BIBLIOTECA
DROP TABLE IF EXISTS item_emprestimo;
DROP TABLE IF EXISTS emprestimo;
DROP TABLE IF EXISTS livro;
DROP TABLE IF EXISTS funcionario;
DROP TABLE IF EXISTS aluno;

-- 1. TABELA DE ALUNOS
CREATE TABLE aluno (
    matricula INTEGER PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    data_nascimento DATE NOT NULL,
    email VARCHAR(150) NOT NULL UNIQUE,
    telefone VARCHAR(20) NOT NULL
);

-- 2. TABELA DE LIVROS
CREATE TABLE livro (
    id_livro INTEGER GENERATED ALWAYS AS IDENTITY,
    titulo VARCHAR(150) NOT NULL,
    autor VARCHAR(100) NOT NULL,
    editora VARCHAR(100) NOT NULL,
    ano_publicacao INTEGER NOT NULL,
    isbn VARCHAR(20) NOT NULL UNIQUE,
    quantidade_total INTEGER NOT NULL CHECK (quantidade_total >= 0),
    quantidade_disponivel INTEGER NOT NULL CHECK (
        quantidade_disponivel >= 0
        AND quantidade_disponivel <= quantidade_total
    ),
    CONSTRAINT pk_livro PRIMARY KEY (id_livro)
);

-- 3. TABELA DE FUNCIONARIOS
CREATE TABLE funcionario (
    id_funcionario INTEGER GENERATED ALWAYS AS IDENTITY,
    nome VARCHAR(100) NOT NULL,
    CONSTRAINT pk_funcionario PRIMARY KEY (id_funcionario)
);

-- 4. TABELA DE EMPRESTIMOS
CREATE TABLE emprestimo (
    id_emprestimo INTEGER GENERATED ALWAYS AS IDENTITY,
    matricula INTEGER NOT NULL,
    id_funcionario INTEGER NOT NULL,
    data_emprestimo DATE NOT NULL,
    data_prevista_devolucao DATE NOT NULL,
    data_devolucao DATE,
    CONSTRAINT pk_emprestimo PRIMARY KEY (id_emprestimo),
    CONSTRAINT fk_emprestimo_aluno FOREIGN KEY (matricula)
        REFERENCES aluno (matricula),
    CONSTRAINT fk_emprestimo_funcionario FOREIGN KEY (id_funcionario)
        REFERENCES funcionario (id_funcionario),
    CONSTRAINT ck_datas_emprestimo CHECK (
        data_prevista_devolucao >= data_emprestimo
        AND (data_devolucao IS NULL OR data_devolucao >= data_emprestimo)
    )
);

-- Impede que um aluno tenha mais de um emprestimo em aberto.
CREATE UNIQUE INDEX uq_emprestimo_aluno_em_aberto
ON emprestimo (matricula)
WHERE data_devolucao IS NULL;

-- 5. TABELA DE ITENS DO EMPRESTIMO
CREATE TABLE item_emprestimo (
    id_emprestimo INTEGER NOT NULL,
    id_livro INTEGER NOT NULL,
    CONSTRAINT pk_item_emprestimo PRIMARY KEY (id_emprestimo, id_livro),
    CONSTRAINT fk_item_emprestimo_emprestimo FOREIGN KEY (id_emprestimo)
        REFERENCES emprestimo (id_emprestimo),
    CONSTRAINT fk_item_emprestimo_livro FOREIGN KEY (id_livro)
        REFERENCES livro (id_livro)
);

-- DADOS PARA TESTE
-- 8 ALUNOS
INSERT INTO aluno (matricula, nome, data_nascimento, email, telefone) VALUES
(1, 'Ana Souza', '2007-03-12', 'ana@email.com', '16990000001'),
(2, 'Bruno Lima', '2006-07-21', 'bruno@email.com', '16990000002'),
(3, 'Carla Mendes', '2007-11-05', 'carla@email.com', '16990000003'),
(4, 'Diego Alves', '2006-01-18', 'diego@email.com', '16990000004'),
(5, 'Eduarda Santos', '2007-05-30', 'eduarda@email.com', '16990000005'),
(6, 'Felipe Costa', '2006-09-14', 'felipe@email.com', '16990000006'),
(7, 'Giovana Rocha', '2007-02-08', 'giovana@email.com', '16990000007'),
(8, 'Henrique Oliveira', '2006-12-25', 'henrique@email.com', '16990000008');

-- 8 LIVROS
INSERT INTO livro
(titulo, autor, editora, ano_publicacao, isbn, quantidade_total, quantidade_disponivel)
VALUES
('Vidas Secas', 'Graciliano Ramos', 'Record', 1938, '9788501114785', 3, 3),
('Dom Casmurro', 'Machado de Assis', 'Principis', 1899, '9786550970202', 3, 2),
('O Pequeno Principe', 'Antoine de Saint-Exupery', 'Agir', 1943, '9788522005230', 3, 2),
('Capitaes da Areia', 'Jorge Amado', 'Companhia das Letras', 1937, '9788535914061', 3, 3),
('A Hora da Estrela', 'Clarice Lispector', 'Rocco', 1977, '9788532508126', 3, 3),
('O Cortico', 'Aluisio Azevedo', 'Principis', 1890, '9786550970332', 3, 3),
('Iracema', 'Jose de Alencar', 'Martin Claret', 1865, '9788544001337', 3, 3),
('Memorias Postumas de Bras Cubas', 'Machado de Assis', 'Penguin', 1881, '9788563560281', 3, 3);

-- 8 FUNCIONARIOS
INSERT INTO funcionario (nome) VALUES
('Fernanda Alves'),
('Marcos Silva'),
('Juliana Costa'),
('Paulo Santos'),
('Renata Lima'),
('Carlos Mendes'),
('Patricia Rocha'),
('Roberto Oliveira');

-- 3 EMPRESTIMOS
INSERT INTO emprestimo
(matricula, id_funcionario, data_emprestimo, data_prevista_devolucao, data_devolucao)
VALUES
(1, 1, '2026-10-01', '2026-10-15', '2026-10-14'),
(2, 2, '2026-11-10', '2026-11-24', NULL),
(3, 3, '2026-11-12', '2026-11-26', NULL);

-- LIVROS RELACIONADOS AOS EMPRESTIMOS
INSERT INTO item_emprestimo (id_emprestimo, id_livro) VALUES
(1, 1),
(1, 4),
(1, 5),
(2, 2),
(3, 3);
