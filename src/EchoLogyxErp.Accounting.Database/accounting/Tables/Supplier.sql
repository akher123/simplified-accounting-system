CREATE TABLE [accounting].[Supplier] (
    [SupplierID]       INT           IDENTITY (1, 1) NOT NULL,
    [SupplierName]     VARCHAR (100) NOT NULL,
    [ContactPerson]    VARCHAR (100) NULL,
    [Phone]            VARCHAR (20)  NULL,
    [Email]            VARCHAR (100) NULL,
    [Address]          VARCHAR (255) NULL,
    [City]             VARCHAR (50)  NULL,
    [Country]          VARCHAR (50)  NULL,
    [CreatedDate]      DATETIME      DEFAULT (getdate()) NULL,
    [IsActive]         BIT           DEFAULT ((1)) NULL,
    [PayableAccountId] BIGINT        NULL,
    PRIMARY KEY CLUSTERED ([SupplierID] ASC)
);

