CREATE TABLE [accounting].[SupplierBillDetail] (
    [SupplierBillDetailId] BIGINT          IDENTITY (1, 1) NOT NULL,
    [SupplierBillId]       BIGINT          NOT NULL,
    [MaterialReceiveId]    BIGINT          NOT NULL,
    [Amount]               DECIMAL (18, 3) NOT NULL,
    CONSTRAINT [PK_SupplierBillDetail] PRIMARY KEY CLUSTERED ([SupplierBillDetailId] ASC),
    CONSTRAINT [FK_SupplierBillDetail_MaterialReceive] FOREIGN KEY ([MaterialReceiveId]) REFERENCES [inventory].[MaterialReceive] ([MaterialReceiveId]),
    CONSTRAINT [FK_SupplierBillDetail_SupplierBill] FOREIGN KEY ([SupplierBillId]) REFERENCES [accounting].[SupplierBill] ([SupplierBillId]) ON DELETE CASCADE,
    CONSTRAINT [UQ_SupplierBillDetail_MaterialReceive] UNIQUE NONCLUSTERED ([MaterialReceiveId] ASC)
);


GO
CREATE NONCLUSTERED INDEX [IX_SupplierBillDetail_Bill]
    ON [accounting].[SupplierBillDetail]([SupplierBillId] ASC);

