-- Insere na tabela tipoinstrumento os tipos de instrumento do grupo que ainda não existem.
--
-- Regras:
--  * Apenas INSERT: não altera nem apaga nenhum registro existente.
--  * Tipos que já existem (comparação de nome sem diferença de maiúsculas/minúsculas) são ignorados.
--  * Novos ids = maior id atual + 1, em sequência (tipoinstrumento.id não é AUTO_INCREMENT).
--  * Idempotente: pode ser executado mais de uma vez sem duplicar registros.
--
-- Banco: MySQL/MariaDB.

START TRANSACTION;

SET @proximo_id = (SELECT COALESCE(MAX(id), 0) FROM tipoinstrumento);

INSERT INTO tipoinstrumento (id, nome)
SELECT @proximo_id := @proximo_id + 1, 'Surdo 1' FROM DUAL
 WHERE NOT EXISTS (SELECT 1 FROM tipoinstrumento WHERE nome = 'Surdo 1');

INSERT INTO tipoinstrumento (id, nome)
SELECT @proximo_id := @proximo_id + 1, 'Surdo 2' FROM DUAL
 WHERE NOT EXISTS (SELECT 1 FROM tipoinstrumento WHERE nome = 'Surdo 2');

INSERT INTO tipoinstrumento (id, nome)
SELECT @proximo_id := @proximo_id + 1, 'Dobra 18' FROM DUAL
 WHERE NOT EXISTS (SELECT 1 FROM tipoinstrumento WHERE nome = 'Dobra 18');

INSERT INTO tipoinstrumento (id, nome)
SELECT @proximo_id := @proximo_id + 1, 'Dobra 20' FROM DUAL
 WHERE NOT EXISTS (SELECT 1 FROM tipoinstrumento WHERE nome = 'Dobra 20');

INSERT INTO tipoinstrumento (id, nome)
SELECT @proximo_id := @proximo_id + 1, 'Caixa' FROM DUAL
 WHERE NOT EXISTS (SELECT 1 FROM tipoinstrumento WHERE nome = 'Caixa');

INSERT INTO tipoinstrumento (id, nome)
SELECT @proximo_id := @proximo_id + 1, 'Repique' FROM DUAL
 WHERE NOT EXISTS (SELECT 1 FROM tipoinstrumento WHERE nome = 'Repique');

INSERT INTO tipoinstrumento (id, nome)
SELECT @proximo_id := @proximo_id + 1, 'Timbal' FROM DUAL
 WHERE NOT EXISTS (SELECT 1 FROM tipoinstrumento WHERE nome = 'Timbal');

INSERT INTO tipoinstrumento (id, nome)
SELECT @proximo_id := @proximo_id + 1, 'Agogô' FROM DUAL
 WHERE NOT EXISTS (SELECT 1 FROM tipoinstrumento WHERE nome = 'Agogô');

INSERT INTO tipoinstrumento (id, nome)
SELECT @proximo_id := @proximo_id + 1, 'Pandeiro' FROM DUAL
 WHERE NOT EXISTS (SELECT 1 FROM tipoinstrumento WHERE nome = 'Pandeiro');

INSERT INTO tipoinstrumento (id, nome)
SELECT @proximo_id := @proximo_id + 1, 'Xequere' FROM DUAL
 WHERE NOT EXISTS (SELECT 1 FROM tipoinstrumento WHERE nome = 'Xequere');

INSERT INTO tipoinstrumento (id, nome)
SELECT @proximo_id := @proximo_id + 1, 'Chocalho' FROM DUAL
 WHERE NOT EXISTS (SELECT 1 FROM tipoinstrumento WHERE nome = 'Chocalho');

INSERT INTO tipoinstrumento (id, nome)
SELECT @proximo_id := @proximo_id + 1, 'Meia Lua' FROM DUAL
 WHERE NOT EXISTS (SELECT 1 FROM tipoinstrumento WHERE nome = 'Meia Lua');

COMMIT;

-- Conferência
SELECT id, nome FROM tipoinstrumento ORDER BY id;
