--CREATE DATABASE Pro5010;
USE Pro5010;

-- Tabela Distrito
CREATE TABLE Distrito (
    DistritoID INT PRIMARY KEY IDENTITY (1,1),
    Nome VARCHAR(255) NOT NULL
);

-- Tabela Localidade
CREATE TABLE Localidade (
    LocalidadeID INT PRIMARY KEY IDENTITY (1,1),
    Nome VARCHAR(255) NOT NULL,
    DistritoId INT,
    FOREIGN KEY (DistritoId) REFERENCES Distrito(DistritoID)
);

-- Tabela CodigoPostal
CREATE TABLE CodigoPostal (
    CodigoPostal VARCHAR(8) PRIMARY KEY,
    LocalidadeId INT,
    FOREIGN KEY (LocalidadeId) REFERENCES Localidade(LocalidadeID),
    UNIQUE (CodigoPostal)
);


-- Tabela Utilizador
CREATE TABLE Utilizador (
    UtilizadorID INT IDENTITY (1,1) PRIMARY KEY,
    Nome VARCHAR(255) NOT NULL,
    Idade INT NOT NULL,
    Contato VARCHAR(9) NOT NULL,
    Email VARCHAR(255) UNIQUE NOT NULL,
	Password NVARCHAR(72),
    Morada VARCHAR(255) NOT NULL,
    CodigoPostal VARCHAR (8) NOT NULL,
	isSupport BIT NOT NULL,
    FOREIGN KEY (CodigoPostal) REFERENCES CodigoPostal(CodigoPostal)
);


-- Tabela Angariacao
CREATE TABLE Angariacao (
    AngariacaoID INT PRIMARY KEY IDENTITY (1,1),
	Titulo VARCHAR(255) NOT NULL,
    Descricao VARCHAR(255) NOT NULL,
    ValorAtual INT NOT NULL,
    ValorMeta INT NOT NULL,
    Estado VARCHAR(255) NOT NULL,
    DataInicio DATE NOT NULL,
    Duracao INT NOT NULL,
    UtilizadorID INT,
    FOREIGN KEY (UtilizadorID) REFERENCES Utilizador(UtilizadorID)
);

CREATE TABLE AngariacaoImagem (
	ImagemID INT PRIMARY KEY IDENTITY (1,1),
	Path VARCHAR(255),
	AngariacaoID INT,
	FOREIGN KEY (AngariacaoID) REFERENCES Angariacao(AngariacaoID)
);

-- Tabela Doacao
CREATE TABLE Doacao (
    DoacaoID INT PRIMARY KEY IDENTITY (1,1),
    Valor INT NOT NULL,
    UtilizadorID INT NOT NULL,
    AngariacaoId INT NOT NULL,
    FOREIGN KEY (UtilizadorID) REFERENCES Utilizador(UtilizadorID),
    FOREIGN KEY (AngariacaoId) REFERENCES Angariacao(AngariacaoID)
);

-- Tabela Leilao
CREATE TABLE Leilao (
    LeilaoID INT PRIMARY KEY IDENTITY (1,1),
	Titulo VARCHAR(255) NOT NULL,
    Descricao VARCHAR(255),
    Valor INT NOT NULL,
    MaiorLance INT,
    DataInicio DATE NOT NULL,
    Estado VARCHAR(255) NOT NULL,
    Duracao INT NOT NULL,
    UtilizadorID INT NOT NULL,
    FOREIGN KEY (UtilizadorID) REFERENCES Utilizador(UtilizadorID)
);

CREATE TABLE LeilaoImagem (
	ImagemID INT PRIMARY KEY IDENTITY (1,1),
	Path VARCHAR(255),
	LeilaoID INT,
	FOREIGN KEY (LeilaoID) REFERENCES Leilao(LeilaoID)
);
-- Tabela Licitacao
CREATE TABLE Licitacao (
    LicitacaoID INT PRIMARY KEY IDENTITY (1,1),
    Valor INT NOT NULL,
    UtilizadorID INT NOT NULL,
    LeilaoId INT NULL,
    FOREIGN KEY (UtilizadorID) REFERENCES Utilizador(UtilizadorID),
    FOREIGN KEY (LeilaoId) REFERENCES Leilao(LeilaoID)
);

-- Tabela Tickets
CREATE TABLE Tickets (
    TicketID INT PRIMARY KEY IDENTITY (1,1), 
    Estado VARCHAR(255) NOT NULL,
	Titulo VARCHAR(80) NOT NULL,
	Descricao VARCHAR(500),
	Importancia INT DEFAULT 0,
	Detalhes VARCHAR (255),
	SuporteID INT NOT NULL,
	Local VARCHAR(8) NOT NULL,
	FOREIGN KEY (SuporteID) REFERENCES Utilizador(UtilizadorID),
	CONSTRAINT FK_Ticket_CodigoPostal FOREIGN KEY (Local) REFERENCES CodigoPostal(CodigoPostal)
);

-- Tabela Reclamacao
CREATE TABLE Reclamacao (
    ReclamacaoID INT PRIMARY KEY IDENTITY (1,1),
	Titulo VARCHAR (100) NOT NULL,
    Descricao VARCHAR(500) NOT NULL,
    Data DATE NOT NULL,
    UtilizadorID INT NOT NULL,
    TicketsId INT,
    FOREIGN KEY (UtilizadorID) REFERENCES Utilizador(UtilizadorID),
    FOREIGN KEY (TicketsId) REFERENCES Tickets(TicketID)
);


--drop table Reclamacao;
--drop table Tickets;
--drop table Licitacao;
--drop table Leilao;
--drop table Doacao;
--drop table Angariacao;
--drop table Utilizador;
--drop table CodigoPostal;
--drop table Localidade;
--drop table Distrito;
--drop table LeilaoImagem;
--drop table AngariacaoImagem;