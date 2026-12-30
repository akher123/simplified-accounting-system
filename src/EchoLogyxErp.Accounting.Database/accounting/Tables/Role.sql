CREATE TABLE [accounting].[Role] (
    [RoleId]      BIGINT         IDENTITY (1, 1) NOT NULL,
    [RoleCode]    NVARCHAR (50)  NOT NULL,
    [RoleName]    NVARCHAR (200) NOT NULL,
    [Description] NVARCHAR (500) NULL,
    [IsActive]    BIT            CONSTRAINT [DF_Role_IsActive] DEFAULT ((1)) NOT NULL,
    CONSTRAINT [PK_Role] PRIMARY KEY CLUSTERED ([RoleId] ASC)
);


GO
CREATE UNIQUE NONCLUSTERED INDEX [UX_Role_RoleCode]
    ON [accounting].[Role]([RoleCode] ASC);

