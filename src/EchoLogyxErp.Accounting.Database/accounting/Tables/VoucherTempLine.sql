CREATE TABLE [accounting].[VoucherTempLine] (
    [VoucherTempLineId] BIGINT          IDENTITY (1, 1) NOT NULL,
    [CompanyId]         BIGINT          NOT NULL,
    [UserId]            BIGINT          NOT NULL,
    [VoucherTypeId]     BIGINT          NOT NULL,
    [AccountId]         BIGINT          NOT NULL,
    [CostCenterId]      BIGINT          NOT NULL,
    [CurrencyId]        BIGINT          NULL,
    [DebitAmount]       DECIMAL (18, 2) CONSTRAINT [DF_VoucherTempLine_Debit] DEFAULT ((0)) NOT NULL,
    [CreditAmount]      DECIMAL (18, 2) CONSTRAINT [DF_VoucherTempLine_Credit] DEFAULT ((0)) NOT NULL,
    [Description]       NVARCHAR (250)  NULL,
    [ExchangeRate]      DECIMAL (18, 6) NULL,
    [BillNo]            VARCHAR (50)    NULL,
    [BillReferenceNo]   VARCHAR (50)    NULL,
    [BillDetailNo]      VARCHAR (50)    NULL,
    [BillKey]           VARCHAR (100)   NULL,
    [BillDate]          DATE            NULL,
    CONSTRAINT [PK_VoucherTempLine] PRIMARY KEY CLUSTERED ([VoucherTempLineId] ASC),
    CONSTRAINT [CK_VoucherTempLine_DebitCredit] CHECK (NOT ([DebitAmount]>(0) AND [CreditAmount]>(0))),
    CONSTRAINT [FK_VoucherTempLine_Account] FOREIGN KEY ([AccountId]) REFERENCES [accounting].[Account] ([AccountId]),
    CONSTRAINT [FK_VoucherTempLine_Company] FOREIGN KEY ([CompanyId]) REFERENCES [accounting].[Company] ([CompanyId]),
    CONSTRAINT [FK_VoucherTempLine_CostCenter] FOREIGN KEY ([CostCenterId]) REFERENCES [accounting].[CostCenter] ([CostCenterId]),
    CONSTRAINT [FK_VoucherTempLine_User] FOREIGN KEY ([UserId]) REFERENCES [accounting].[AppUser] ([UserId]),
    CONSTRAINT [FK_VoucherTempLine_VoucherType] FOREIGN KEY ([VoucherTypeId]) REFERENCES [accounting].[VoucherType] ([VoucherTypeId])
);


GO
CREATE NONCLUSTERED INDEX [IX_VoucherTempLine_Company_User]
    ON [accounting].[VoucherTempLine]([CompanyId] ASC, [UserId] ASC);

