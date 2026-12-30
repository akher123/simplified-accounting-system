CREATE TABLE [accounting].[VoucherTypePaymentMode] (
    [VoucherTypePaymentModeId] BIGINT IDENTITY (1, 1) NOT NULL,
    [CompanyId]                BIGINT NOT NULL,
    [VoucherTypeId]            BIGINT NOT NULL,
    [PaymentModeId]            BIGINT NOT NULL,
    CONSTRAINT [PK_accounting_VoucherTypePaymentMode] PRIMARY KEY CLUSTERED ([VoucherTypePaymentModeId] ASC),
    CONSTRAINT [FK_accounting_VoucherTypePaymentMode_Company] FOREIGN KEY ([CompanyId]) REFERENCES [accounting].[Company] ([CompanyId]),
    CONSTRAINT [FK_accounting_VoucherTypePaymentMode_PaymentMode] FOREIGN KEY ([PaymentModeId]) REFERENCES [accounting].[PaymentMode] ([PaymentModeId]),
    CONSTRAINT [FK_accounting_VoucherTypePaymentMode_VoucherType] FOREIGN KEY ([VoucherTypeId]) REFERENCES [accounting].[VoucherType] ([VoucherTypeId]),
    CONSTRAINT [UQ_accounting_VoucherTypePaymentMode_CompanyId_VoucherTypeId_PaymentModeId] UNIQUE NONCLUSTERED ([CompanyId] ASC, [VoucherTypeId] ASC, [PaymentModeId] ASC)
);

