CREATE TABLE [accounting].[CostCenter] (
    [CostCenterId]      BIGINT         IDENTITY (1, 1) NOT NULL,
    [CompanyId]         BIGINT         NOT NULL,
    [CostCenterGroupId] BIGINT         NOT NULL,
    [CostCenterCode]    VARCHAR (20)   NOT NULL,
    [CostCenterName]    NVARCHAR (150) NOT NULL,
    [Remarks]           NVARCHAR (250) NULL,
    CONSTRAINT [PK_accounting_CostCenter] PRIMARY KEY CLUSTERED ([CostCenterId] ASC),
    CONSTRAINT [FK_accounting_CostCenter_Company] FOREIGN KEY ([CompanyId]) REFERENCES [accounting].[Company] ([CompanyId]),
    CONSTRAINT [FK_accounting_CostCenter_CostCenterGroup] FOREIGN KEY ([CostCenterGroupId]) REFERENCES [accounting].[CostCenterGroup] ([CostCenterGroupId]),
    CONSTRAINT [UQ_accounting_CostCenter_CompanyId_CostCenterCode] UNIQUE NONCLUSTERED ([CompanyId] ASC, [CostCenterCode] ASC)
);

