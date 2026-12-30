CREATE TABLE [inventory].[Item] (
    [ItemId]   INT            IDENTITY (1, 1) NOT NULL,
    [ItemCode] NVARCHAR (30)  NOT NULL,
    [ItemName] NVARCHAR (200) NOT NULL,
    [Uom]      NVARCHAR (10)  NULL,
    [IsActive] BIT            CONSTRAINT [DF_Item_IsActive] DEFAULT ((1)) NOT NULL,
    CONSTRAINT [PK_Item] PRIMARY KEY CLUSTERED ([ItemId] ASC),
    CONSTRAINT [UQ_Item_ItemCode] UNIQUE NONCLUSTERED ([ItemCode] ASC)
);

