CREATE TABLE [accounting].[CostCenterGroup] (
    [CostCenterGroupId] BIGINT         IDENTITY (1, 1) NOT NULL,
    [CompanyId]         BIGINT         NOT NULL,
    [GroupName]         NVARCHAR (150) NOT NULL,
    [Remarks]           NVARCHAR (250) NULL,
    CONSTRAINT [PK_accounting_CostCenterGroup] PRIMARY KEY CLUSTERED ([CostCenterGroupId] ASC),
    CONSTRAINT [FK_accounting_CostCenterGroup_Company] FOREIGN KEY ([CompanyId]) REFERENCES [accounting].[Company] ([CompanyId]),
    CONSTRAINT [UQ_accounting_CostCenterGroup_CompanyId_GroupName] UNIQUE NONCLUSTERED ([CompanyId] ASC, [GroupName] ASC)
);

