CREATE TABLE [inventory].[MaterialReceiveTempDetail] (
    [MaterialReceiveTempDetailId] BIGINT          IDENTITY (1, 1) NOT NULL,
    [CompanyId]                   BIGINT          NOT NULL,
    [UserId]                      BIGINT          NOT NULL,
    [ItemId]                      INT             NOT NULL,
    [Quantity]                    DECIMAL (18, 3) NOT NULL,
    [Rate]                        DECIMAL (18, 3) NOT NULL,
    [Amount]                      DECIMAL (18, 3) NOT NULL,
    CONSTRAINT [PK_MaterialReceiveTempDetail] PRIMARY KEY CLUSTERED ([MaterialReceiveTempDetailId] ASC),
    CONSTRAINT [FK_MaterialReceiveTempDetail_Company] FOREIGN KEY ([CompanyId]) REFERENCES [accounting].[Company] ([CompanyId]),
    CONSTRAINT [FK_MaterialReceiveTempDetail_User] FOREIGN KEY ([UserId]) REFERENCES [accounting].[AppUser] ([UserId])
);


GO
CREATE NONCLUSTERED INDEX [IX_MaterialReceiveTempDetail_Company_User]
    ON [inventory].[MaterialReceiveTempDetail]([CompanyId] ASC, [UserId] ASC);

