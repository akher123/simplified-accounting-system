CREATE TABLE [accounting].[VoucherLine] (
    [VoucherLineId]   BIGINT          IDENTITY (1, 1) NOT NULL,
    [VoucherId]       BIGINT          NOT NULL,
    [AccountId]       BIGINT          NOT NULL,
    [CostCenterId]    BIGINT          NOT NULL,
    [CurrencyId]      BIGINT          NULL,
    [DebitAmount]     DECIMAL (18, 2) CONSTRAINT [DF_VoucherLine_Debit] DEFAULT ((0)) NOT NULL,
    [CreditAmount]    DECIMAL (18, 2) CONSTRAINT [DF_VoucherLine_Credit] DEFAULT ((0)) NOT NULL,
    [Description]     NVARCHAR (250)  NULL,
    [ExchangeRate]    DECIMAL (18, 6) NULL,
    [BillNo]          VARCHAR (50)    NULL,
    [BillReferenceNo] VARCHAR (50)    NULL,
    [BillDetailNo]    VARCHAR (50)    NULL,
    [BillKey]         VARCHAR (100)   NULL,
    [BillDate]        DATE            NULL,
    CONSTRAINT [PK_VoucherLine] PRIMARY KEY CLUSTERED ([VoucherLineId] ASC),
    CONSTRAINT [CK_VoucherLine_DebitCredit] CHECK (NOT ([DebitAmount]>(0) AND [CreditAmount]>(0))),
    CONSTRAINT [FK_VoucherLine_Account] FOREIGN KEY ([AccountId]) REFERENCES [accounting].[Account] ([AccountId]),
    CONSTRAINT [FK_VoucherLine_CostCenter] FOREIGN KEY ([CostCenterId]) REFERENCES [accounting].[CostCenter] ([CostCenterId]),
    CONSTRAINT [FK_VoucherLine_Currency] FOREIGN KEY ([CurrencyId]) REFERENCES [accounting].[Currency] ([CurrencyId]),
    CONSTRAINT [FK_VoucherLine_Voucher] FOREIGN KEY ([VoucherId]) REFERENCES [accounting].[Voucher] ([VoucherId]) ON DELETE CASCADE
);


GO
CREATE NONCLUSTERED INDEX [IX_VoucherLine_AccountId]
    ON [accounting].[VoucherLine]([AccountId] ASC)
    INCLUDE([VoucherId], [DebitAmount], [CreditAmount]);


GO
CREATE NONCLUSTERED INDEX [IX_VoucherLine_BillRef]
    ON [accounting].[VoucherLine]([BillReferenceNo] ASC, [AccountId] ASC) WHERE ([BillReferenceNo] IS NOT NULL);


GO
CREATE NONCLUSTERED INDEX [IX_VoucherLine_Voucher]
    ON [accounting].[VoucherLine]([VoucherId] ASC);

