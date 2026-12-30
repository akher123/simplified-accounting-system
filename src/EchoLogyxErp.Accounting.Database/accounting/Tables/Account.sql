CREATE TABLE [accounting].[Account] (
    [AccountId]     BIGINT         IDENTITY (1, 1) NOT NULL,
    [CompanyId]     BIGINT         NOT NULL,
    [AccountMainId] BIGINT         NOT NULL,
    [AccountMapId]  BIGINT         NOT NULL,
    [AccountCode]   VARCHAR (20)   NOT NULL,
    [AccountName]   NVARCHAR (150) NOT NULL,
    [LegacyCode]    VARCHAR (20)   NULL,
    [SerialNo]      VARCHAR (10)   NULL,
    CONSTRAINT [PK_accounting_Account] PRIMARY KEY CLUSTERED ([AccountId] ASC),
    CONSTRAINT [FK_accounting_Account_AccountMain] FOREIGN KEY ([AccountMainId]) REFERENCES [accounting].[AccountMain] ([AccountMainId]),
    CONSTRAINT [FK_accounting_Account_AccountMap] FOREIGN KEY ([AccountMapId]) REFERENCES [accounting].[AccountMap] ([AccountMapId]),
    CONSTRAINT [FK_accounting_Account_Company] FOREIGN KEY ([CompanyId]) REFERENCES [accounting].[Company] ([CompanyId]),
    CONSTRAINT [UQ_accounting_Account_CompanyId_AccountMainId_AccountCode] UNIQUE NONCLUSTERED ([CompanyId] ASC, [AccountMainId] ASC, [AccountCode] ASC)
);


GO
CREATE NONCLUSTERED INDEX [IX_accounting_Account_AccountMapId]
    ON [accounting].[Account]([AccountMapId] ASC);

