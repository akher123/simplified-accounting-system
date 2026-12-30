CREATE TABLE [accounting].[StockClosing] (
    [StockClosingId] BIGINT          IDENTITY (1, 1) NOT NULL,
    [CompanyId]      BIGINT          NOT NULL,
    [AccountId]      BIGINT          NOT NULL,
    [ClosingAmount]  DECIMAL (18, 2) CONSTRAINT [DF_accounting_StockClosing_ClosingAmount] DEFAULT ((0)) NOT NULL,
    [YearNo]         INT             NOT NULL,
    [MonthNo]        INT             NOT NULL,
    CONSTRAINT [PK_accounting_StockClosing] PRIMARY KEY CLUSTERED ([StockClosingId] ASC),
    CONSTRAINT [CK_accounting_StockClosing_MonthNo] CHECK ([MonthNo]>=(1) AND [MonthNo]<=(12)),
    CONSTRAINT [FK_accounting_StockClosing_Account] FOREIGN KEY ([AccountId]) REFERENCES [accounting].[Account] ([AccountId]),
    CONSTRAINT [FK_accounting_StockClosing_Company] FOREIGN KEY ([CompanyId]) REFERENCES [accounting].[Company] ([CompanyId]),
    CONSTRAINT [UQ_accounting_StockClosing_CompanyId_AccountId_YearNo_MonthNo] UNIQUE NONCLUSTERED ([CompanyId] ASC, [AccountId] ASC, [YearNo] ASC, [MonthNo] ASC)
);

