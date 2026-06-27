-- Renomeia estrutura legado de usuarios para empregados.
-- Ajuste o nome do banco antes de executar.

-- USE seu_banco_aqui;

SET @table_exists := (
    SELECT COUNT(*)
    FROM information_schema.tables
    WHERE table_schema = DATABASE()
      AND table_name = 'usuarios'
);

SET @rename_table_sql := IF(@table_exists > 0,
    'RENAME TABLE usuarios TO empregados;',
    'SELECT ''Tabela usuarios nao existe; nenhuma acao necessaria.'';'
);
PREPARE stmt FROM @rename_table_sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

SET @column_exists := (
    SELECT COUNT(*)
    FROM information_schema.columns
    WHERE table_schema = DATABASE()
      AND table_name = 'marcacoes'
      AND column_name = 'usuario_id'
);

SET @drop_fk_sql := (
    SELECT IFNULL(CONCAT('ALTER TABLE marcacoes DROP FOREIGN KEY ', constraint_name, ';'),
                  'SELECT ''FK antiga nao encontrada; seguindo.'';')
    FROM information_schema.key_column_usage
    WHERE table_schema = DATABASE()
      AND table_name = 'marcacoes'
      AND column_name = 'usuario_id'
      AND referenced_table_name IS NOT NULL
    LIMIT 1
);
PREPARE stmt FROM @drop_fk_sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

SET @rename_column_sql := IF(@column_exists > 0,
    'ALTER TABLE marcacoes CHANGE COLUMN usuario_id empregado_id CHAR(36) NOT NULL;',
    'SELECT ''Coluna usuario_id nao existe; nenhuma acao necessaria.'';'
);
PREPARE stmt FROM @rename_column_sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

SET @index_exists := (
    SELECT COUNT(*)
    FROM information_schema.statistics
    WHERE table_schema = DATABASE()
      AND table_name = 'marcacoes'
      AND index_name = 'idx_marcacoes_empregado_id'
);

SET @create_index_sql := IF(@index_exists = 0,
    'CREATE INDEX idx_marcacoes_empregado_id ON marcacoes (empregado_id);',
    'SELECT ''Indice idx_marcacoes_empregado_id ja existe.'';'
);
PREPARE stmt FROM @create_index_sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

SET @fk_exists := (
    SELECT COUNT(*)
    FROM information_schema.table_constraints
    WHERE table_schema = DATABASE()
      AND table_name = 'marcacoes'
      AND constraint_name = 'fk_marcacoes_empregado'
      AND constraint_type = 'FOREIGN KEY'
);

SET @create_fk_sql := IF(@fk_exists = 0,
    'ALTER TABLE marcacoes ADD CONSTRAINT fk_marcacoes_empregado FOREIGN KEY (empregado_id) REFERENCES empregados (id);',
    'SELECT ''FK fk_marcacoes_empregado ja existe.'';'
);
PREPARE stmt FROM @create_fk_sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;
