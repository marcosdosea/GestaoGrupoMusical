-- Atualiza os tipos de instrumento (tabela tipoinstrumento) para a lista oficial do grupo.
--
-- Regras:
--  * Renomeia in place os tipos antigos (SURDO 1, DOBRA 18, etc.), preservando o id,
--    para que instrumentos, eventos e pessoas já vinculados continuem apontando para o mesmo tipo.
--  * Insere os tipos que ainda não existem, com id = maior id + 1.
--  * Nunca apaga linhas. O tipo interno 'NAO-DEFINIDO' (usado por EventoService) é preservado.
--  * Tipos antigos que não estão na lista NÃO são removidos: a última consulta os lista
--    para revisão manual (podem estar em uso e exigem decisão sua).
--  * Script idempotente: pode ser executado mais de uma vez sem duplicar registros.
--
-- Banco: MySQL/MariaDB. Faça backup antes de executar.

START TRANSACTION;

-- 1) Renomear tipos antigos existentes (sem duplicar caso o nome novo já exista)
UPDATE tipoinstrumento SET nome = 'Surdo 1'
 WHERE nome = 'SURDO 1'
   AND NOT EXISTS (SELECT 1 FROM (SELECT nome FROM tipoinstrumento) t WHERE t.nome = 'Surdo 1');

UPDATE tipoinstrumento SET nome = 'Surdo 2'
 WHERE nome = 'SURDO 2'
   AND NOT EXISTS (SELECT 1 FROM (SELECT nome FROM tipoinstrumento) t WHERE t.nome = 'Surdo 2');

UPDATE tipoinstrumento SET nome = 'Dobra 18'
 WHERE nome = 'DOBRA 18'
   AND NOT EXISTS (SELECT 1 FROM (SELECT nome FROM tipoinstrumento) t WHERE t.nome = 'Dobra 18');

UPDATE tipoinstrumento SET nome = 'Dobra 20'
 WHERE nome = 'DOBRA 20'
   AND NOT EXISTS (SELECT 1 FROM (SELECT nome FROM tipoinstrumento) t WHERE t.nome = 'Dobra 20');

UPDATE tipoinstrumento SET nome = 'Repique'
 WHERE nome = 'REPIQUE'
   AND NOT EXISTS (SELECT 1 FROM (SELECT nome FROM tipoinstrumento) t WHERE t.nome = 'Repique');

UPDATE tipoinstrumento SET nome = 'Caixa'
 WHERE nome = 'CAIXA'
   AND NOT EXISTS (SELECT 1 FROM (SELECT nome FROM tipoinstrumento) t WHERE t.nome = 'Caixa');

-- 2) Inserir os tipos que ainda não existem, com ids sequenciais após o maior id atual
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

-- 3) Conferência: lista final (NAO-DEFINIDO é interno e não aparece para o usuário)
SELECT id, nome FROM tipoinstrumento ORDER BY id;

-- 4) Tipos antigos fora da lista oficial, para revisão manual (NÃO são apagados automaticamente).
--    Antes de apagar qualquer um, verifique se há vínculos em instrumentomusical, eventopessoa,
--    apresentacaotipoinstrumento e pessoatipoinstrumento.
SELECT id, nome FROM tipoinstrumento
 WHERE nome NOT IN ('Surdo 1','Surdo 2','Dobra 18','Dobra 20','Caixa','Repique',
                    'Timbal','Agogô','Pandeiro','Xequere','Chocalho','Meia Lua',
                    'NAO-DEFINIDO')
 ORDER BY id;
