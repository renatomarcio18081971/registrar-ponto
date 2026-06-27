CREATE DATABASE IF NOT EXISTS registrarponto
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE registrarponto;

CREATE TABLE IF NOT EXISTS empregados
(
    id               CHAR(36)       NOT NULL,
    nome             VARCHAR(200)   NOT NULL,
    cpf              VARCHAR(14)    NOT NULL,
    pis_pasep        VARCHAR(20)    NOT NULL,
    cnpj_empregador  VARCHAR(18)    NOT NULL,
    data_cadastro    DATETIME       NOT NULL,
    latitude         DOUBLE         NOT NULL DEFAULT 0,
    longitude        DOUBLE         NOT NULL DEFAULT 0,
    cerca_virtual    INT            NOT NULL DEFAULT 0,
    device_id        CHAR(36)       NOT NULL,
    data_inclusao    DATETIME       NOT NULL,
    data_exclusao    DATETIME       NULL,
    flag_exclusao    TINYINT(1)     NOT NULL DEFAULT 0,
    PRIMARY KEY (id),
    INDEX idx_empregados_device_id (device_id),
    INDEX idx_empregados_flag_exclusao (flag_exclusao)
);

CREATE TABLE IF NOT EXISTS marcacoes
(
    id              CHAR(36)       NOT NULL,
    empregado_id      CHAR(36)       NOT NULL,
    tipo            INT            NOT NULL,
    data_marcacao   DATETIME       NOT NULL,
    latitude        DOUBLE         NOT NULL DEFAULT 0,
    longitude       DOUBLE         NOT NULL DEFAULT 0,
    observacao      VARCHAR(500)   NOT NULL DEFAULT '',
    data_inclusao   DATETIME       NOT NULL,
    data_exclusao   DATETIME       NULL,
    flag_exclusao   TINYINT(1)     NOT NULL DEFAULT 0,
    PRIMARY KEY (id),
    INDEX idx_marcacoes_empregado_id (empregado_id),
    INDEX idx_marcacoes_data_marcacao (data_marcacao),
    INDEX idx_marcacoes_flag_exclusao (flag_exclusao),
    CONSTRAINT fk_marcacoes_empregado
        FOREIGN KEY (empregado_id) REFERENCES empregados (id)
);

CREATE TABLE IF NOT EXISTS empregador
(
    id              CHAR(36)       NOT NULL,
    nsr             INT UNSIGNED   NOT NULL AUTO_INCREMENT UNIQUE,
    cnpj            VARCHAR(18)    NOT NULL,
    razao_social    VARCHAR(255)   NOT NULL,
    data_inclusao   DATETIME       NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    INDEX idx_empregador_cnpj (cnpj)
);
