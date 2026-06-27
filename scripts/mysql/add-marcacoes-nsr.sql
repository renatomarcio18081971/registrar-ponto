-- Adiciona NSR (Número Sequencial de Registro) à tabela marcacoes.
-- Execute uma vez no banco da API.

USE xxacom40_licencas;

ALTER TABLE marcacoes
    ADD COLUMN nsr BIGINT UNSIGNED NOT NULL AUTO_INCREMENT UNIQUE
        COMMENT 'NSR — Número Sequencial de Registro (AFD)'
        AFTER id;
