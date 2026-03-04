CREATE TABLE [dbo].[Users] (
    [Id]        INT        NOT NULL,
    [Name]      NCHAR (30) NOT NULL,
    [Pasword]   NCHAR (30) NOT NULL,
    [ExtraMinut] INT        NULL,
    [YoneticiGirisi] TINYINT NOT NULL, 
    PRIMARY KEY CLUSTERED ([Id] ASC)
);
