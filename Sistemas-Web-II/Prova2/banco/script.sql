/* ------------------------------------------------------------------
   Prova 2 - CBTSWE2 - Script do banco de dados (SQL Server)

   OPCIONAL: a API já cria o banco e as tabelas sozinha ao iniciar
   (Database.EnsureCreated). Use este script se quiser criar o banco
   manualmente ou mostrar o modelo ao professor.

   O usuário inicial (admin / admin123) é criado pela própria API na
   primeira execução, porque a senha é guardada como hash PBKDF2.
------------------------------------------------------------------- */

IF DB_ID('Prova2Db') IS NULL
    CREATE DATABASE Prova2Db;
GO

USE Prova2Db;
GO

IF OBJECT_ID('dbo.Usuarios') IS NULL
CREATE TABLE dbo.Usuarios (
    Id      INT IDENTITY(1,1) NOT NULL,
    Nome    NVARCHAR(100)     NOT NULL,
    Senha   NVARCHAR(200)     NOT NULL,   -- hash da senha (PBKDF2)
    Status  BIT               NOT NULL,   -- 1 = ativo, 0 = inativo
    CONSTRAINT PK_Usuarios PRIMARY KEY (Id)
);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Usuarios_Nome')
CREATE UNIQUE INDEX IX_Usuarios_Nome ON dbo.Usuarios (Nome);
GO

IF OBJECT_ID('dbo.Produtos') IS NULL
CREATE TABLE dbo.Produtos (
    Id                 INT IDENTITY(1,1) NOT NULL,
    Nome               NVARCHAR(150)     NOT NULL,
    Preco              FLOAT             NOT NULL,
    Status             BIT               NOT NULL,   -- 1 = ativo, 0 = inativo
    IdUsuarioCadastro  INT               NOT NULL,   -- quem cadastrou
    IdUsuarioUpdate    INT               NOT NULL,   -- quem alterou por último
    CONSTRAINT PK_Produtos PRIMARY KEY (Id),
    CONSTRAINT FK_Produtos_Usuarios_Cadastro FOREIGN KEY (IdUsuarioCadastro) REFERENCES dbo.Usuarios (Id),
    CONSTRAINT FK_Produtos_Usuarios_Update   FOREIGN KEY (IdUsuarioUpdate)   REFERENCES dbo.Usuarios (Id)
);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Produtos_IdUsuarioCadastro')
CREATE INDEX IX_Produtos_IdUsuarioCadastro ON dbo.Produtos (IdUsuarioCadastro);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Produtos_IdUsuarioUpdate')
CREATE INDEX IX_Produtos_IdUsuarioUpdate   ON dbo.Produtos (IdUsuarioUpdate);
GO
