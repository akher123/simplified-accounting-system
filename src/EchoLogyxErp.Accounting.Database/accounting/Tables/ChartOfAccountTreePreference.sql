CREATE TABLE [accounting].[ChartOfAccountTreePreference] (
    [ChartOfAccountTreePreferenceId] BIGINT IDENTITY (1, 1) NOT NULL,
    [CompanyId]                      BIGINT NOT NULL,
    [AccountMapId]                   BIGINT NOT NULL,
    CONSTRAINT [PK_accounting_ChartOfAccountTreePreference] PRIMARY KEY CLUSTERED ([ChartOfAccountTreePreferenceId] ASC),
    CONSTRAINT [FK_accounting_ChartOfAccountTreePreference_AccountMap] FOREIGN KEY ([AccountMapId]) REFERENCES [accounting].[AccountMap] ([AccountMapId]),
    CONSTRAINT [FK_accounting_ChartOfAccountTreePreference_Company] FOREIGN KEY ([CompanyId]) REFERENCES [accounting].[Company] ([CompanyId]),
    CONSTRAINT [UQ_accounting_ChartOfAccountTreePreference_CompanyId] UNIQUE NONCLUSTERED ([CompanyId] ASC)
);

