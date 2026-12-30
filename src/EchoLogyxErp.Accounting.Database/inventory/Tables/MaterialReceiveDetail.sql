CREATE TABLE [inventory].[MaterialReceiveDetail] (
    [MaterialReceiveDetailId] BIGINT          IDENTITY (1, 1) NOT NULL,
    [MaterialReceiveId]       BIGINT          NOT NULL,
    [ItemId]                  INT             NOT NULL,
    [Quantity]                DECIMAL (18, 3) NOT NULL,
    [Rate]                    DECIMAL (18, 3) NOT NULL,
    [Amount]                  DECIMAL (18, 3) NOT NULL,
    CONSTRAINT [PK_MaterialReceiveDetail] PRIMARY KEY CLUSTERED ([MaterialReceiveDetailId] ASC),
    CONSTRAINT [FK_MaterialReceiveDetail_Header] FOREIGN KEY ([MaterialReceiveId]) REFERENCES [inventory].[MaterialReceive] ([MaterialReceiveId]) ON DELETE CASCADE,
    CONSTRAINT [FK_MaterialReceiveDetail_Item] FOREIGN KEY ([ItemId]) REFERENCES [inventory].[Item] ([ItemId])
);


GO
CREATE NONCLUSTERED INDEX [IX_MaterialReceiveDetail_Header]
    ON [inventory].[MaterialReceiveDetail]([MaterialReceiveId] ASC);

