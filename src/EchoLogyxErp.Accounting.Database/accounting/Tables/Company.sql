CREATE TABLE [accounting].[Company] (
    [CompanyId]   BIGINT         IDENTITY (1, 1) NOT NULL,
    [CompanyCode] VARCHAR (3)    NOT NULL,
    [CompanyName] NVARCHAR (150) NOT NULL,
    [Description] NVARCHAR (250) NULL,
    [Prefix]      VARCHAR (10)   NULL,
    [Address]     NVARCHAR (250) NULL,
    [CreatedBy]   BIGINT         NULL,
    [CreatedDate] DATETIME2 (0)  CONSTRAINT [DF_accounting_Company_CreatedDate] DEFAULT (sysutcdatetime()) NOT NULL,
    [UpdatedBy]   BIGINT         NULL,
    [UpdatedDate] DATETIME2 (0)  NULL,
    CONSTRAINT [PK_accounting_Company] PRIMARY KEY CLUSTERED ([CompanyId] ASC),
    CONSTRAINT [UQ_accounting_Company_CompanyCode] UNIQUE NONCLUSTERED ([CompanyCode] ASC)
);

