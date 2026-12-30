CREATE TABLE [accounting].[AccountClass] (
    [AccountClassId]    BIGINT         IDENTITY (1, 1) NOT NULL,
    [CompanyId]         BIGINT         NOT NULL,
    [AccountCategoryId] BIGINT         NOT NULL,
    [ClassCode]         VARCHAR (2)    NOT NULL,
    [ClassName]         NVARCHAR (150) NOT NULL,
    CONSTRAINT [PK_accounting_AccountClass] PRIMARY KEY CLUSTERED ([AccountClassId] ASC),
    CONSTRAINT [FK_accounting_AccountClass_AccountCategory] FOREIGN KEY ([AccountCategoryId]) REFERENCES [accounting].[AccountCategory] ([AccountCategoryId]),
    CONSTRAINT [FK_accounting_AccountClass_Company] FOREIGN KEY ([CompanyId]) REFERENCES [accounting].[Company] ([CompanyId]),
    CONSTRAINT [UQ_accounting_AccountClass_CompanyId_ClassCode] UNIQUE NONCLUSTERED ([CompanyId] ASC, [ClassCode] ASC)
);

