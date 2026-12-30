CREATE TABLE [accounting].[AccountMap] (
    [AccountMapId]       BIGINT         IDENTITY (1, 1) NOT NULL,
    [CompanyId]          BIGINT         NOT NULL,
    [AccountMainId]      BIGINT         NOT NULL,
    [ParentAccountMapId] BIGINT         NULL,
    [MapCode]            VARCHAR (4)    NOT NULL,
    [MapName]            NVARCHAR (150) NOT NULL,
    CONSTRAINT [PK_accounting_AccountMap] PRIMARY KEY CLUSTERED ([AccountMapId] ASC),
    CONSTRAINT [FK_accounting_AccountMap_AccountMain] FOREIGN KEY ([AccountMainId]) REFERENCES [accounting].[AccountMain] ([AccountMainId]),
    CONSTRAINT [FK_accounting_AccountMap_Company] FOREIGN KEY ([CompanyId]) REFERENCES [accounting].[Company] ([CompanyId]),
    CONSTRAINT [FK_accounting_AccountMap_ParentAccountMap] FOREIGN KEY ([ParentAccountMapId]) REFERENCES [accounting].[AccountMap] ([AccountMapId]),
    CONSTRAINT [UQ_accounting_AccountMap_CompanyId_MapCode] UNIQUE NONCLUSTERED ([CompanyId] ASC, [MapCode] ASC)
);

