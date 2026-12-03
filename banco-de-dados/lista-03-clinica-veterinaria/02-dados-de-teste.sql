/* =========================================================
   POVOAMENTO (DML) - DADOS DE TESTE (PostgreSQL)
   ========================================================= */

BEGIN;

INSERT INTO especie (id_especie, nome) VALUES
(1, 'Cão'),
(2, 'Gato'),
(3, 'Coelho'),
(4, 'Ave')
ON CONFLICT (id_especie) DO NOTHING;

INSERT INTO cliente (id_cliente, nome, endereco) VALUES
(1, 'Ana Costa', 'Rua das Flores, 120'),
(2, 'Bruno Lima', 'Av. Central, 450'),
(3, 'Carla Souza', 'Rua do Parque, 35'),
(4, 'Diego Martins', 'Rua Azul, 80')
ON CONFLICT (id_cliente) DO NOTHING;

INSERT INTO veterinario (crmv, nome) VALUES
('CRMV-SP-12345', 'Mariana Alves'),
('CRMV-SP-23456', 'Rafael Mendes'),
('CRMV-SP-34567', 'Camila Rocha')
ON CONFLICT (crmv) DO NOTHING;

INSERT INTO animal (id_animal, nome, sexo, id_cliente, id_especie) VALUES
(1, 'Luna', 'Fêmea', 1, 1),
(2, 'Thor', 'Macho', 1, 1),
(3, 'Mingau', 'Macho', 2, 2),
(4, 'Nala', 'Fêmea', 3, 2),
(5, 'Pipoca', 'Fêmea', 2, 3)
ON CONFLICT (id_animal) DO NOTHING;

INSERT INTO telefone (telefone_pk, telefone, id_cliente) VALUES
(501, '+55 (11) 98888-1111', 1),
(502, '+55 (11) 97777-2222', 1),
(503, '+55 (21) 96666-3333', 2),
(504, '+55 (31) 95555-4444', 3)
ON CONFLICT (telefone_pk) DO NOTHING;

INSERT INTO tratamento (id_tratamento, status, descricao, data_fim, data_inicio, id_animal) VALUES
(1, 'Concluído', 'Vacinação anual', '2026-01-10', '2026-01-10', 1),
(2, 'Concluído', 'Tratamento dermatológico', '2026-02-15', '2026-02-01', 1),
(3, 'Concluído', 'Vermifugação', '2026-02-03', '2026-02-03', 2),
(4, 'Em andamento', 'Acompanhamento digestivo', NULL, '2026-03-01', 3),
(5, 'Concluído', 'Tratamento odontológico', '2026-03-20', '2026-03-05', 4),
(6, 'Agendado', 'Consulta pré-operatória', NULL, '2026-04-01', 5)
ON CONFLICT (id_tratamento) DO NOTHING;

INSERT INTO consulta (id_consulta, tipo_consulta, resumo, data_hora, id_tratamento, crmv) VALUES
(101, 'Inicial', 'Avaliação e vacinação de rotina.', '2026-01-10 09:00:00', 1, 'CRMV-SP-12345'),
(102, 'Inicial', 'Avaliação de irritação na pele.', '2026-02-01 10:15:00', 2, 'CRMV-SP-23456'),
(103, 'Retorno', 'Reavaliação da resposta ao tratamento.', '2026-02-08 10:00:00', 2, 'CRMV-SP-23456'),
(104, 'Inicial', 'Avaliação clínica e solicitação de exame.', '2026-02-03 11:30:00', 3, 'CRMV-SP-12345'),
(105, 'Inicial', 'Consulta de acompanhamento digestivo.', '2026-03-01 14:00:00', 4, 'CRMV-SP-34567'),
(106, 'Inicial', 'Avaliação odontológica.', '2026-03-05 15:30:00', 5, 'CRMV-SP-12345'),
(107, 'Inicial', 'Avaliação pré-operatória.', '2026-04-01 09:30:00', 6, 'CRMV-SP-23456')
ON CONFLICT (id_consulta) DO NOTHING;

INSERT INTO exame (id_exame, data_solicitacao, resultado, status, tipo, id_consulta) VALUES
(1001, '2026-01-10', 'Resultados dentro dos parâmetros esperados.', 'Concluído', 'Hemograma', 101),
(1002, '2026-01-10', 'Sem alterações relevantes.', 'Concluído', 'Ultrassonografia', 101),
(1003, '2026-02-03', 'Resultado registrado para acompanhamento.', 'Concluído', 'Exame de fezes', 104),
(1004, '2026-03-05', 'Sem alterações relevantes.', 'Concluído', 'Radiografia', 106)
ON CONFLICT (id_exame) DO NOTHING;

COMMIT;
