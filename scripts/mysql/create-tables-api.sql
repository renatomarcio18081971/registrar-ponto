-- =============================================================================
-- Registrar Ponto — criação das tabelas da API (MySQL)
-- Baseado em: Empregado, Marcacao e EntidadeAuditada (Domain)
-- =============================================================================
-- Execute no banco configurado na API (ex.: xxacom40_licencas).
-- Em hospedagem compartilhada, o banco já existe — use apenas o USE abaixo.
-- =============================================================================

USE xxacom40_licencas;

-- -----------------------------------------------------------------------------
-- Tabela: empregados
-- Entidade: RegistrarPonto.Api.Domain.Entities.Empregado : EntidadeAuditada
-- -----------------------------------------------------------------------------
-- id              <- EntityBase.Id (GUID gerado no app)
-- nome            <- Empregado.Nome
-- cpf             <- Empregado.Cpf
-- pis_pasep       <- Empregado.PisPasep
-- cnpj_empregador <- Empregado.CnpjEmpregador
-- data_cadastro   <- Empregado.DataCadastro
-- latitude        <- Empregado.Latitude
-- longitude       <- Empregado.Longitude
-- cerca_virtual   <- Empregado.CercaVirtual (raio em metros)
-- device_id       <- Empregado.DeviceId
-- data_inclusao   <- EntidadeAuditada.DataInclusao
-- data_exclusao   <- EntidadeAuditada.DataExclusao
-- flag_exclusao   <- EntidadeAuditada.FlagExclusao (exclusão lógica)
-- -----------------------------------------------------------------------------

CREATE TABLE IF NOT EXISTS empregados
(
    id               CHAR(36)       NOT NULL COMMENT 'PK — GUID enviado pelo app',
    nome             VARCHAR(200)   NOT NULL,
    cpf              VARCHAR(14)    NOT NULL,
    pis_pasep        VARCHAR(20)    NOT NULL,
    cnpj_empregador  VARCHAR(18)    NOT NULL,
    data_cadastro    DATETIME       NOT NULL,
    latitude         DOUBLE         NOT NULL DEFAULT 0,
    longitude        DOUBLE         NOT NULL DEFAULT 0,
    cerca_virtual    INT            NOT NULL DEFAULT 0 COMMENT 'Raio em metros da cerca virtual',
    device_id        CHAR(36)       NOT NULL COMMENT 'GUID do dispositivo móvel',
    data_inclusao    DATETIME       NOT NULL,
    data_exclusao    DATETIME       NULL,
    flag_exclusao    TINYINT(1)     NOT NULL DEFAULT 0 COMMENT '0=ativo, 1=excluído logicamente',
    PRIMARY KEY (id),
    INDEX idx_empregados_cpf_cnpj (cpf, cnpj_empregador),
    INDEX idx_empregados_device_id (device_id),
    INDEX idx_empregados_flag_exclusao (flag_exclusao)
) ENGINE=InnoDB
  DEFAULT CHARSET=utf8mb4
  COLLATE=utf8mb4_unicode_ci;

-- -----------------------------------------------------------------------------
-- Tabela: marcacoes
-- Entidade: RegistrarPonto.Api.Domain.Entities.Marcacao : EntidadeAuditada
-- -----------------------------------------------------------------------------
-- id              <- EntityBase.Id (GUID gerado no app — idempotência)
-- empregado_id      <- Marcacao.EmpregadoId (FK empregados.id)
-- tipo            <- Marcacao.Tipo (enum TipoMarcacao: 1=Entrada, 2=Saida,
--                                   3=VoltaAlmoco, 4=SaidaFinal)
-- data_marcacao   <- Marcacao.DataMarcacao
-- latitude        <- Marcacao.Latitude
-- longitude       <- Marcacao.Longitude
-- observacao      <- Marcacao.Observacao
-- data_inclusao   <- EntidadeAuditada.DataInclusao
-- data_exclusao   <- EntidadeAuditada.DataExclusao
-- flag_exclusao   <- EntidadeAuditada.FlagExclusao
-- -----------------------------------------------------------------------------

CREATE TABLE IF NOT EXISTS marcacoes
(
    id              CHAR(36)       NOT NULL COMMENT 'PK — GUID enviado pelo app',
    nsr             BIGINT UNSIGNED NOT NULL AUTO_INCREMENT UNIQUE
                    COMMENT 'NSR — Número Sequencial de Registro (AFD)',
    empregado_id      CHAR(36)       NOT NULL,
    tipo            INT            NOT NULL COMMENT '1=Entrada, 2=Saida, 3=VoltaAlmoco, 4=SaidaFinal',
    data_marcacao   DATETIME       NOT NULL,
    latitude        DOUBLE         NOT NULL DEFAULT 0,
    longitude       DOUBLE         NOT NULL DEFAULT 0,
    observacao      VARCHAR(500)   NOT NULL DEFAULT '',
    data_inclusao   DATETIME       NOT NULL,
    data_exclusao   DATETIME       NULL,
    flag_exclusao   TINYINT(1)     NOT NULL DEFAULT 0 COMMENT '0=ativo, 1=excluído logicamente',
    PRIMARY KEY (id),
    INDEX idx_marcacoes_empregado_id (empregado_id),
    INDEX idx_marcacoes_data_marcacao (data_marcacao),
    INDEX idx_marcacoes_flag_exclusao (flag_exclusao),
    CONSTRAINT fk_marcacoes_empregado
        FOREIGN KEY (empregado_id) REFERENCES empregados (id)
) ENGINE=InnoDB
  DEFAULT CHARSET=utf8mb4
  COLLATE=utf8mb4_unicode_ci;

-- -----------------------------------------------------------------------------
-- Tabela: empregador
-- Dados da empresa empregadora para registro tipo 2 do AFD.
-- -----------------------------------------------------------------------------
-- id              <- GUID da empresa
-- nsr             <- NSR sequencial do empregador (registro tipo 2)
-- cnpj            <- CNPJ (com ou sem máscara; comparado normalizado na API)
-- razao_social    <- Razão social (registro tipo 2)
-- data_inclusao   <- Data de cadastro
-- -----------------------------------------------------------------------------

CREATE TABLE IF NOT EXISTS empregador
(
    id              CHAR(36)       NOT NULL COMMENT 'PK — GUID da empresa',
    nsr             INT UNSIGNED   NOT NULL AUTO_INCREMENT UNIQUE
                    COMMENT 'NSR do empregador para AFD (registro tipo 2)',
    cnpj            VARCHAR(18)    NOT NULL COMMENT 'CNPJ do empregador',
    razao_social    VARCHAR(255)   NOT NULL COMMENT 'Razão social do empregador',
    data_inclusao   DATETIME       NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    INDEX idx_empregador_cnpj (cnpj)
) ENGINE=InnoDB
  DEFAULT CHARSET=utf8mb4
  COLLATE=utf8mb4_unicode_ci;