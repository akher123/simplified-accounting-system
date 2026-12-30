CREATE TABLE [accounting].[Voucher] (
    [VoucherId]       BIGINT         IDENTITY (1, 1) NOT NULL,
    [CompanyId]       BIGINT         NOT NULL,
    [VoucherTypeId]   BIGINT         NOT NULL,
    [PaymentModeId]   BIGINT         NULL,
    [PostNo]          VARCHAR (10)   NOT NULL,
    [PostDate]        DATE           NOT NULL,
    [VoucherNo]       VARCHAR (20)   NOT NULL,
    [Description]     NVARCHAR (250) NULL,
    [ReferenceNo]     VARCHAR (50)   NULL,
    [DinNo]           VARCHAR (50)   NULL,
    [ChequeNo]        VARCHAR (50)   NULL,
    [ChequeDate]      DATE           NULL,
    [PayType]         VARCHAR (10)   NULL,
    [AccountName]     NVARCHAR (150) NULL,
    [VoucherStatus]   VARCHAR (20)   CONSTRAINT [DF_Voucher_Status] DEFAULT (N'Posted') NOT NULL,
    [CreatedBy]       BIGINT         NULL,
    [CreatedDate]     DATETIME2 (0)  CONSTRAINT [DF_Voucher_CreatedDate] DEFAULT (sysutcdatetime()) NOT NULL,
    [UpdatedBy]       BIGINT         NULL,
    [UpdatedDate]     DATETIME2 (0)  NULL,
    [ApprovedBy]      BIGINT         NULL,
    [ApprovedDate]    DATETIME2 (0)  NULL,
    [RejectionReason] NVARCHAR (500) NULL,
    CONSTRAINT [PK_Voucher] PRIMARY KEY CLUSTERED ([VoucherId] ASC),
    CONSTRAINT [FK_Voucher_ApprovedBy_User] FOREIGN KEY ([ApprovedBy]) REFERENCES [accounting].[AppUser] ([UserId]),
    CONSTRAINT [FK_Voucher_Company] FOREIGN KEY ([CompanyId]) REFERENCES [accounting].[Company] ([CompanyId]),
    CONSTRAINT [FK_Voucher_PaymentMode] FOREIGN KEY ([PaymentModeId]) REFERENCES [accounting].[PaymentMode] ([PaymentModeId]),
    CONSTRAINT [FK_Voucher_VoucherType] FOREIGN KEY ([VoucherTypeId]) REFERENCES [accounting].[VoucherType] ([VoucherTypeId])
);


GO
CREATE NONCLUSTERED INDEX [IX_Voucher_Company_Status_PostDate]
    ON [accounting].[Voucher]([CompanyId] ASC, [VoucherStatus] ASC, [PostDate] ASC)
    INCLUDE([VoucherId]);


GO
CREATE NONCLUSTERED INDEX [IX_Voucher_Company_Status]
    ON [accounting].[Voucher]([CompanyId] ASC, [VoucherStatus] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_Voucher_Company_PostDate]
    ON [accounting].[Voucher]([CompanyId] ASC, [PostDate] DESC);


GO
CREATE UNIQUE NONCLUSTERED INDEX [UX_Voucher_Company_Type_VoucherNo]
    ON [accounting].[Voucher]([CompanyId] ASC, [VoucherTypeId] ASC, [VoucherNo] ASC);


GO
CREATE UNIQUE NONCLUSTERED INDEX [UX_Voucher_Company_PostNo]
    ON [accounting].[Voucher]([CompanyId] ASC, [PostNo] ASC);

