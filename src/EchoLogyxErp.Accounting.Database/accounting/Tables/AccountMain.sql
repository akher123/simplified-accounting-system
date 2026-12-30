CREATE TABLE [accounting].[AccountMain] (
    [AccountMainId]  BIGINT         IDENTITY (1, 1) NOT NULL,
    [CompanyId]      BIGINT         NOT NULL,
    [AccountClassId] BIGINT         NOT NULL,
    [MainCode]       VARCHAR (2)    NOT NULL,
    [MainName]       NVARCHAR (150) NOT NULL,
    CONSTRAINT [PK_accounting_AccountMain] PRIMARY KEY CLUSTERED ([AccountMainId] ASC),
    CONSTRAINT [FK_accounting_AccountMain_AccountClass] FOREIGN KEY ([AccountClassId]) REFERENCES [accounting].[AccountClass] ([AccountClassId]),
    CONSTRAINT [FK_accounting_AccountMain_Company] FOREIGN KEY ([CompanyId]) REFERENCES [accounting].[Company] ([CompanyId]),
    CONSTRAINT [UQ_accounting_AccountMain_CompanyId_AccountClassId_MainCode] UNIQUE NONCLUSTERED ([CompanyId] ASC, [AccountClassId] ASC, [MainCode] ASC)
);

