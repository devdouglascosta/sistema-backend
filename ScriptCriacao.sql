-- 1 - CRIAR O BANCO
CREATE DATABASE programacao_do_zero;

-- USAR O BANCO
USE programacao_do_zero;

-- CRIAR TABELA USUÁRIO
CREATE TABLE usuario (
	id INT NOT NULL AUTO_INCREMENT,
	nome VARCHAR(50) NOT NULL,
	sobrenome VARCHAR(150) NOT NULL,
	telefone VARCHAR(15) NOT NULL,
	email VARCHAR(50) NOT NULL,
	genero VARCHAR(20) NOT NULL,
	senha VARCHAR(30) NOT NULL,
	PRIMARY KEY (id)
);

-- CRIAR TABELA ENDEREÇO
CREATE TABLE endereco (
	id INT NOT NULL AUTO_INCREMENT,
    rua VARCHAR(250) NOT NULL,
    numero VARCHAR(30) NOT NULL,
    bairro VARCHAR(150) NOT NULL,
    cidade VARCHAR(250) NOT NULL,
    complemento VARCHAR(150) NULL,
    cep VARCHAR(9) NOT NULL,
    estado VARCHAR(2) NOT NULL,
    PRIMARY KEY(id)
);

-- ALTERAR TABELA ENDERECO
ALTER TABLE endereco ADD usuario_id INT NOT NULL;

-- ADICIONAR CHAVE ESTRANGEIRA [
ALTER TABLE endereco ADD CONSTRAINT FK_usuario FOREIGN KEY (usuario_id) REFERENCES usuario(id);

-- INSERIR USUÁRIOS
INSERT INTO usuario (nome, sobrenome, telefone, email, genero, senha) values ('Douglas', 'Costa', '(22) 98859-9351', 'douglaspcosta14@hotmail.com', 'Masculino', '123');

-- SELECIONAR USUÁRIO
SELECT * FROM usuario;

-- SELECIONAR APENAS 1 USUÁRIO ESPECÍFICO
SELECT * FROM usuario WHERE email = 'douglaspcosta14@hotmail.com';

-- ALTERAR USUÁRIO (algum dado especifico)
UPDATE usuario SET email = 'usebealy@gmail.com' WHERE id = 3;

-- EXCLUIR UM USUÁRIO 
DELETE FROM usuario WHERE id = 3;

-- EXCLUIR MAIS DE UM USUÁRIO 
DELETE FROM usuario WHERE id IN (2,3);

-- EXCLUIR TODOS OS USUÁRIOS COM ID MAIOR QUE O NÚMERO ESPECIFICADO
DELETE FROM usuario WHERE id > 2;








