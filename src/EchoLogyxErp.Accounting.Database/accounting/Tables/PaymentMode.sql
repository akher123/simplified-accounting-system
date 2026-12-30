CREATE TABLE [accounting].[PaymentMode] (
    [PaymentModeId] BIGINT         IDENTITY (1, 1) NOT NULL,
    [CompanyId]     BIGINT         NOT NULL,
    [ModeName]      NVARCHAR (100) NOT NULL,
    [ModeCode]      VARCHAR (10)   NOT NULL,
    [ShortName]     NVARCHAR (50)  NULL,
    [Remarks]       NVARCHAR (250) NULL,
    CONSTRAINT [PK_accounting_PaymentMode] PRIMARY KEY CLUSTERED ([PaymentModeId] ASC),
    CONSTRAINT [FK_accounting_PaymentMode_Company] FOREIGN KEY ([CompanyId]) REFERENCES [accounting].[Company] ([CompanyId]),
    CONSTRAINT [UQ_accounting_PaymentMode_CompanyId_ModeCode] UNIQUE NONCLUSTERED ([CompanyId] ASC, [ModeCode] ASC)
);

