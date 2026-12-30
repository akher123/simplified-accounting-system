CREATE TABLE [accounting].[AccountCategory] (
    [AccountCategoryId] BIGINT         IDENTITY (1, 1) NOT NULL,
    [CompanyId]         BIGINT         NOT NULL,
    [CategoryCode]      VARCHAR (2)    NOT NULL,
    [CategoryName]      NVARCHAR (150) NOT NULL,
    CONSTRAINT [PK_accounting_AccountCategory] PRIMARY KEY CLUSTERED ([AccountCategoryId] ASC),
    CONSTRAINT [FK_accounting_AccountCategory_Company] FOREIGN KEY ([CompanyId]) REFERENCES [accounting].[Company] ([CompanyId]),
    CONSTRAINT [UQ_accounting_AccountCategory_CompanyId_CategoryCode] UNIQUE NONCLUSTERED ([CompanyId] ASC, [CategoryCode] ASC)
);

