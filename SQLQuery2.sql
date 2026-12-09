USE master;
GO

IF DB_ID('casaconta') IS NOT NULL
BEGIN
    ALTER DATABASE casaconta SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE casaconta;
END
GO

CREATE DATABASE casaconta;
GO

USE casaconta;
GO

CREATE TABLE usuarios (
    id          INT IDENTITY(1,1) NOT NULL,
    nome        VARCHAR(100) NOT NULL,
    email       VARCHAR(150) NOT NULL,
    senha_hash  VARCHAR(255) NOT NULL,
    perfil      VARCHAR(20)  NOT NULL,
    CONSTRAINT pk_usuarios PRIMARY KEY (id),
    CONSTRAINT uq_usuarios_email UNIQUE (email),
    CONSTRAINT ck_usuarios_perfil CHECK (perfil IN ('Admin', 'Cliente'))
);
GO

CREATE TABLE categorias (
    id     INT IDENTITY(1,1) NOT NULL,
    nome   VARCHAR(60) NOT NULL,
    ativa  BIT NOT NULL CONSTRAINT df_categorias_ativa DEFAULT 1,
    CONSTRAINT pk_categorias PRIMARY KEY (id),
    CONSTRAINT uq_categorias_nome UNIQUE (nome)
);
GO

CREATE TABLE lancamentos (
    id               INT IDENTITY(1,1) NOT NULL,
    descricao        VARCHAR(150)  NOT NULL,
    valor            DECIMAL(10,2) NOT NULL,
    data_lancamento  DATE          NOT NULL,
    pago             BIT           NOT NULL CONSTRAINT df_lancamentos_pago DEFAULT 0,
    usuario_id       INT NOT NULL,
    categoria_id     INT NOT NULL,
    CONSTRAINT pk_lancamentos PRIMARY KEY (id),
    CONSTRAINT fk_lancamentos_usuario   FOREIGN KEY (usuario_id)   REFERENCES usuarios(id),
    CONSTRAINT fk_lancamentos_categoria FOREIGN KEY (categoria_id) REFERENCES categorias(id),
    CONSTRAINT ck_lancamentos_valor CHECK (valor > 0),
    CONSTRAINT ck_lancamentos_descricao CHECK (LEN(LTRIM(RTRIM(descricao))) > 0)
);
GO

-- Índices para os filtros e o resumo mensal (RF03 / RF04)
CREATE INDEX ix_lancamentos_data      ON lancamentos (data_lancamento);
CREATE INDEX ix_lancamentos_usuario   ON lancamentos (usuario_id);
CREATE INDEX ix_lancamentos_categoria ON lancamentos (categoria_id);
GO








-- =====================================================
-- CasaConta - Seed (SQL Server)
-- Senha de todos os usuários de teste: Senha123
-- (hash bcrypt; atende RN01: 8+ caracteres, 1 maiúscula, 1 número)
-- =====================================================
USE casaconta;
GO

INSERT INTO usuarios (nome, email, senha_hash, perfil) VALUES
(N'Ana Souza',    'ana@casaconta.com',   '$2b$10$pvBX00l9apsmuc70gCBQkOjBAovDJw3hAeozd8Mh0YxomwIPjKBE2', 'Admin'),
(N'Bruno Lima',   'bruno@casaconta.com', '$2b$10$pvBX00l9apsmuc70gCBQkOjBAovDJw3hAeozd8Mh0YxomwIPjKBE2', 'Cliente'),
(N'Carla Mendes', 'carla@casaconta.com', '$2b$10$pvBX00l9apsmuc70gCBQkOjBAovDJw3hAeozd8Mh0YxomwIPjKBE2', 'Cliente'),
(N'Diego Alves',  'diego@casaconta.com', '$2b$10$pvBX00l9apsmuc70gCBQkOjBAovDJw3hAeozd8Mh0YxomwIPjKBE2', 'Cliente'),
(N'Elisa Rocha',  'elisa@casaconta.com', '$2b$10$pvBX00l9apsmuc70gCBQkOjBAovDJw3hAeozd8Mh0YxomwIPjKBE2', 'Cliente');
GO

INSERT INTO categorias (nome, ativa) VALUES
(N'Mercado',  1),
(N'Limpeza',  1),
(N'Energia',  1),
(N'Água',     1),
(N'Internet', 1),
(N'Farmácia', 1),
(N'Lazer',    0);
GO

INSERT INTO lancamentos (descricao, valor, data_lancamento, pago, usuario_id, categoria_id) VALUES
-- Novembro/2026
(N'Compras do mês no atacadão',       412.90, '2026-11-03', 1, 2, 1),
(N'Conta de energia',                 289.35, '2026-11-10', 1, 1, 3),
(N'Conta de água',                     96.40, '2026-11-12', 1, 3, 4),
(N'Internet fibra',                   119.90, '2026-11-15', 1, 1, 5),
(N'Produtos de limpeza',               74.50, '2026-11-20', 1, 4, 2),
-- Dezembro/2026
(N'Feira da semana',                   87.60, '2026-12-01', 1, 2, 1),
(N'Detergente, sabão e esponjas',      58.20, '2026-12-02', 1, 3, 2),
(N'Conta de energia',                 301.15, '2026-12-05', 0, 1, 3),
(N'Conta de água',                    102.80, '2026-12-07', 0, 4, 4),
(N'Internet fibra',                   119.90, '2026-12-10', 0, 1, 5),
(N'Remédios (dipirona e vitamina C)',  45.70, '2026-12-11', 1, 5, 6),
(N'Compras de fim de ano',            530.00, '2026-12-14', 0, 2, 1),
(N'Material de limpeza pesada',        64.30, '2026-12-15', 0, 5, 2);
GO

select * from usuarios;
select * from categorias;
select * from lancamentos;