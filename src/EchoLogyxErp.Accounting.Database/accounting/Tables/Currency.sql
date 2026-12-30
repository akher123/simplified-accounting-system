CREATE TABLE [accounting].[Currency] (
    [CurrencyId]   BIGINT          IDENTITY (1, 1) NOT NULL,
    [CompanyId]    BIGINT          NOT NULL,
    [CurrencyCode] NVARCHAR (20)   NOT NULL,
    [CurrencyName] NVARCHAR (100)  NOT NULL,
    [ExchangeRate] DECIMAL (18, 6) CONSTRAINT [DF_accounting_Currency_ExchangeRate] DEFAULT ((1)) NOT NULL,
    [Remarks]      NVARCHAR (250)  NULL,
    CONSTRAINT [PK_accounting_Currency] PRIMARY KEY CLUSTERED ([CurrencyId] ASC),
    CONSTRAINT [CK_accounting_Currency_ExchangeRate] CHECK ([ExchangeRate]>(0)),
    CONSTRAINT [FK_accounting_Currency_Company] FOREIGN KEY ([CompanyId]) REFERENCES [accounting].[Company] ([CompanyId]),
    CONSTRAINT [UQ_accounting_Currency_CompanyId_CurrencyCode] UNIQUE NONCLUSTERED ([CompanyId] ASC, [CurrencyCode] ASC)
);

