CREATE TABLE [inventory].[MaterialReceive] (
    [MaterialReceiveId] BIGINT         IDENTITY (1, 1) NOT NULL,
    [MRRNo]             VARCHAR (8)    NOT NULL,
    [PoNo]              VARCHAR (50)   NOT NULL,
    [CompanyId]         BIGINT         NOT NULL,
    [SupplierId]        INT            NOT NULL,
    [ReceiveNo]         NVARCHAR (30)  NOT NULL,
    [ReceiveDate]       DATE           NOT NULL,
    [BillNo]            NVARCHAR (50)  NULL,
    [BillDate]          DATE           NULL,
    [AccountId]         BIGINT         NOT NULL,
    [Remarks]           NVARCHAR (250) NULL,
    [CreatedDate]       DATETIME2 (7)  CONSTRAINT [DF_MaterialReceive_CreatedDate] DEFAULT (sysutcdatetime()) NOT NULL,
    CONSTRAINT [PK_MaterialReceive] PRIMARY KEY CLUSTERED ([MaterialReceiveId] ASC),
    CONSTRAINT [FK_MaterialReceive_Account] FOREIGN KEY ([AccountId]) REFERENCES [accounting].[Account] ([AccountId]),
    CONSTRAINT [FK_MaterialReceive_Company] FOREIGN KEY ([CompanyId]) REFERENCES [accounting].[Company] ([CompanyId])
);


GO
CREATE NONCLUSTERED INDEX [IX_MaterialReceive_Company_ReceiveDate]
    ON [inventory].[MaterialReceive]([CompanyId] ASC, [ReceiveDate] ASC);


GO
CREATE UNIQUE NONCLUSTERED INDEX [UX_MaterialReceive_Company_MRRNo]
    ON [inventory].[MaterialReceive]([CompanyId] ASC, [MRRNo] ASC);

