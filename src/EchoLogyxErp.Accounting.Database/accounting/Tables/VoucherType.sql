CREATE TABLE [accounting].[VoucherType] (
    [VoucherTypeId] BIGINT         IDENTITY (1, 1) NOT NULL,
    [TypeName]      NVARCHAR (100) NOT NULL,
    [TypeCode]      VARCHAR (10)   NOT NULL,
    [Remarks]       NVARCHAR (50)  NULL,
    CONSTRAINT [PK_accounting_VoucherType] PRIMARY KEY CLUSTERED ([VoucherTypeId] ASC),
    CONSTRAINT [UQ_accounting_VoucherType_TypeCode] UNIQUE NONCLUSTERED ([TypeCode] ASC)
);

