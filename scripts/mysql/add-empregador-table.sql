-- Cria tabela empregador para registro tipo 2 do AFD.
-- Execute no banco configurado na API.

-- USE seu_banco_aqui;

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
