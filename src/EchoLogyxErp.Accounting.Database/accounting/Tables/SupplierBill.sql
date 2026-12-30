CREATE TABLE [accounting].[SupplierBill] (
    [SupplierBillId]  BIGINT          IDENTITY (1, 1) NOT NULL,
    [SupplierBillNo]  VARCHAR (20)    NOT NULL,
    [CompanyId]       BIGINT          NOT NULL,
    [SupplierId]      INT             NOT NULL,
    [BillDate]        DATE            NOT NULL,
    [TotalAmount]     DECIMAL (18, 3) CONSTRAINT [DF_SupplierBill_TotalAmount] DEFAULT ((0)) NOT NULL,
    [Status]          VARCHAR (20)    CONSTRAINT [DF_SupplierBill_Status] DEFAULT (N'Draft') NOT NULL,
    [Remarks]         NVARCHAR (250)  NULL,
    [CreatedBy]       BIGINT          NULL,
    [CreatedDate]     DATETIME2 (7)   CONSTRAINT [DF_SupplierBill_CreatedDate] DEFAULT (sysutcdatetime()) NOT NULL,
    [SubmittedBy]     BIGINT          NULL,
    [SubmittedDate]   DATETIME2 (7)   NULL,
    [VerifiedBy]      BIGINT          NULL,
    [VerifiedDate]    DATETIME2 (7)   NULL,
    [RejectionReason] NVARCHAR (500)  NULL,
    [PostedDate]      DATETIME2 (7)   NULL,
    [VoucherId]       BIGINT          NULL,
    CONSTRAINT [PK_SupplierBill] PRIMARY KEY CLUSTERED ([SupplierBillId] ASC),
    CONSTRAINT [FK_SupplierBill_Company] FOREIGN KEY ([CompanyId]) REFERENCES [accounting].[Company] ([CompanyId]),
    CONSTRAINT [FK_SupplierBill_Supplier] FOREIGN KEY ([SupplierId]) REFERENCES [accounting].[Supplier] ([SupplierID]),
    CONSTRAINT [FK_SupplierBill_Voucher] FOREIGN KEY ([VoucherId]) REFERENCES [accounting].[Voucher] ([VoucherId]),
    CONSTRAINT [UQ_SupplierBill_Company_BillNo] UNIQUE NONCLUSTERED ([CompanyId] ASC, [SupplierBillNo] ASC)
);


GO
CREATE NONCLUSTERED INDEX [IX_SupplierBill_VoucherId]
    ON [accounting].[SupplierBill]([VoucherId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_SupplierBill_Company_Supplier_Date]
    ON [accounting].[SupplierBill]([CompanyId] ASC, [SupplierId] ASC, [BillDate] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_SupplierBill_Company_Status]
    ON [accounting].[SupplierBill]([CompanyId] ASC, [Status] ASC);

