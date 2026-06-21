-- =====================================================================
-- SISTEMA DE GESTÃO DE EMPRESA DE SEGUROS
-- Script de criação da base de dados MySQL
-- =====================================================================

DROP DATABASE IF EXISTS seguros;
CREATE DATABASE db_seguros CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE db_seguros;

-- ---------------------------------------------------------------------
-- TABELA: segurado
-- ---------------------------------------------------------------------
CREATE TABLE segurado (
    id_segurado     INT AUTO_INCREMENT PRIMARY KEY,
    nome            VARCHAR(120)    NOT NULL,
    nif             VARCHAR(20)     NOT NULL UNIQUE,
    data_nascimento DATE            NOT NULL,
    morada          VARCHAR(200),
    telefone        VARCHAR(20),
    email           VARCHAR(120),
    data_registo    DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- TABELA: apolice  (tabela "pai" da hierarquia -> Table Per Hierarchy)
-- Apolice é abstracta no modelo OO; aqui usamos uma única tabela
-- com coluna discriminadora "tipo_apolice" + colunas específicas
-- de cada subtipo (NULL quando não aplicável).
-- ---------------------------------------------------------------------
CREATE TABLE apolice (
    id_apolice          INT AUTO_INCREMENT PRIMARY KEY,
    numero_apolice      VARCHAR(30)     NOT NULL UNIQUE,
    tipo_apolice        ENUM('AUTOMOVEL','HABITACAO','SAUDE') NOT NULL,
    id_segurado         INT             NOT NULL,
    data_inicio         DATE            NOT NULL,
    data_fim            DATE            NOT NULL,
    premio_mensal       DECIMAL(10,2)   NOT NULL,
    valor_cobertura     DECIMAL(12,2)   NOT NULL,   -- limite de cobertura
    estado              ENUM('ATIVA','EXPIRADA','CANCELADA','RENOVADA') NOT NULL DEFAULT 'ATIVA',

    -- Específicos de ApoliceAutomovel
    matricula           VARCHAR(15),
    marca               VARCHAR(50),
    modelo              VARCHAR(50),
    ano_veiculo         INT,
    tipo_cobertura_auto ENUM('RESPONSABILIDADE_CIVIL','TERCEIROS_ALARGADA','TODOS_OS_RISCOS'),

    -- Específicos de ApoliceHabitacao
    morada_imovel        VARCHAR(200),
    tipo_imovel          ENUM('APARTAMENTO','MORADIA','OUTRO'),
    area_m2               DECIMAL(8,2),
    valor_imovel          DECIMAL(12,2),

    -- Específicos de ApoliceSaude
    plano_saude          ENUM('BASICO','STANDARD','PREMIUM'),
    num_beneficiarios     INT,
    tem_cobertura_dentaria TINYINT(1),

    data_criacao          DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT fk_apolice_segurado FOREIGN KEY (id_segurado)
        REFERENCES segurado(id_segurado) ON DELETE RESTRICT,

    CONSTRAINT chk_datas CHECK (data_fim > data_inicio),
    CONSTRAINT chk_premio CHECK (premio_mensal >= 0),
    CONSTRAINT chk_cobertura CHECK (valor_cobertura >= 0)
) ENGINE=InnoDB;

CREATE INDEX idx_apolice_segurado ON apolice(id_segurado);
CREATE INDEX idx_apolice_tipo ON apolice(tipo_apolice);
CREATE INDEX idx_apolice_estado ON apolice(estado);

-- ---------------------------------------------------------------------
-- TABELA: sinistro  (Sinistro associa-se a Apolice  N..1)
-- ---------------------------------------------------------------------
CREATE TABLE sinistro (
    id_sinistro       INT AUTO_INCREMENT PRIMARY KEY,
    numero_sinistro   VARCHAR(30)   NOT NULL UNIQUE,
    id_apolice        INT           NOT NULL,
    data_ocorrencia   DATE          NOT NULL,
    data_registo      DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    descricao         VARCHAR(500)  NOT NULL,
    valor_reclamado   DECIMAL(12,2) NOT NULL,
    estado            ENUM('REGISTADO','EM_ANALISE','APROVADO','REJEITADO','ENCERRADO')
                      NOT NULL DEFAULT 'REGISTADO',

    CONSTRAINT fk_sinistro_apolice FOREIGN KEY (id_apolice)
        REFERENCES apolice(id_apolice) ON DELETE RESTRICT,

    CONSTRAINT chk_valor_reclamado CHECK (valor_reclamado >= 0)
) ENGINE=InnoDB;

CREATE INDEX idx_sinistro_apolice ON sinistro(id_apolice);
CREATE INDEX idx_sinistro_estado ON sinistro(estado);

-- ---------------------------------------------------------------------
-- TABELA: indemnizacao  (Indemnizacao COMPÕE Sinistro -> 1 sinistro
-- tem no máximo 1 indemnização; se o sinistro for apagado, a
-- indemnização morre com ele -> ON DELETE CASCADE = composição)
-- ---------------------------------------------------------------------
CREATE TABLE indemnizacao (
    id_indemnizacao  INT AUTO_INCREMENT PRIMARY KEY,
    id_sinistro      INT           NOT NULL UNIQUE,
    valor_calculado  DECIMAL(12,2) NOT NULL,
    valor_pago       DECIMAL(12,2) NOT NULL DEFAULT 0,
    data_calculo     DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    data_pagamento   DATETIME      NULL,
    estado           ENUM('PENDENTE','PAGA','RECUSADA') NOT NULL DEFAULT 'PENDENTE',
    observacoes      VARCHAR(300),

    CONSTRAINT fk_indemnizacao_sinistro FOREIGN KEY (id_sinistro)
        REFERENCES sinistro(id_sinistro) ON DELETE CASCADE
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------
-- VIEW: relatório de sinistros (apoia GestorSeguros.GerarRelatorioSinistros)
-- ---------------------------------------------------------------------
CREATE OR REPLACE VIEW vw_relatorio_sinistros AS
SELECT
    s.id_sinistro,
    s.numero_sinistro,
    s.data_ocorrencia,
    s.estado            AS estado_sinistro,
    s.valor_reclamado,
    a.numero_apolice,
    a.tipo_apolice,
    a.valor_cobertura,
    seg.nome             AS nome_segurado,
    seg.nif,
    i.valor_calculado,
    i.valor_pago,
    i.estado             AS estado_indemnizacao
FROM sinistro s
JOIN apolice a   ON a.id_apolice = s.id_apolice
JOIN segurado seg ON seg.id_segurado = a.id_segurado
LEFT JOIN indemnizacao i ON i.id_sinistro = s.id_sinistro;

-- ---------------------------------------------------------------------
-- DADOS DE EXEMPLO
-- ---------------------------------------------------------------------
INSERT INTO segurado (nome, nif, data_nascimento, morada, telefone, email) VALUES
('Joao Manuel da Silva', '123456789', '1985-03-12', 'Rua das Flores, 12, Luanda', '923111222', 'joao.silva@email.com'),
('Maria Fernanda Costa', '987654321', '1990-07-22', 'Av. Marginal, 45, Luanda', '924333444', 'maria.costa@email.com'),
('Carlos Eduardo Pinto', '456789123', '1978-11-05', 'Rua do Sol, 8, Benguela', '925555666', 'carlos.pinto@email.com');

INSERT INTO apolice (numero_apolice, tipo_apolice, id_segurado, data_inicio, data_fim, premio_mensal, valor_cobertura,
                      matricula, marca, modelo, ano_veiculo, tipo_cobertura_auto)
VALUES ('AUTO-2026-0001', 'AUTOMOVEL', 1, '2026-01-01', '2027-01-01', 45.50, 15000.00,
        'LD-12-34-AB', 'Toyota', 'Corolla', 2022, 'TERCEIROS_ALARGADA');

INSERT INTO apolice (numero_apolice, tipo_apolice, id_segurado, data_inicio, data_fim, premio_mensal, valor_cobertura,
                      morada_imovel, tipo_imovel, area_m2, valor_imovel)
VALUES ('HAB-2026-0001', 'HABITACAO', 2, '2026-02-01', '2027-02-01', 30.00, 80000.00,
        'Av. Marginal, 45, Luanda', 'APARTAMENTO', 95.50, 80000.00);

INSERT INTO apolice (numero_apolice, tipo_apolice, id_segurado, data_inicio, data_fim, premio_mensal, valor_cobertura,
                      plano_saude, num_beneficiarios, tem_cobertura_dentaria)
VALUES ('SAU-2026-0001', 'SAUDE', 3, '2026-01-15', '2027-01-15', 60.00, 25000.00,
        'STANDARD', 3, 1);
