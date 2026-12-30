CREATE TABLE [accounting].[AppUser] (
    [UserId]        BIGINT         IDENTITY (1, 1) NOT NULL,
    [CompanyId]     BIGINT         NULL,
    [UserName]      NVARCHAR (100) NOT NULL,
    [DisplayName]   NVARCHAR (200) NOT NULL,
    [Email]         NVARCHAR (256) NULL,
    [PasswordHash]  NVARCHAR (500) NOT NULL,
    [RoleId]        BIGINT         NOT NULL,
    [IsActive]      BIT            CONSTRAINT [DF_AppUser_IsActive] DEFAULT ((1)) NOT NULL,
    [LastLoginDate] DATETIME2 (7)  NULL,
    [CreatedBy]     BIGINT         NOT NULL,
    [CreatedDate]   DATETIME2 (7)  CONSTRAINT [DF_AppUser_CreatedDate] DEFAULT (sysutcdatetime()) NOT NULL,
    [UpdatedBy]     BIGINT         NOT NULL,
    [UpdatedDate]   DATETIME2 (7)  NULL,
    CONSTRAINT [PK_AppUser] PRIMARY KEY CLUSTERED ([UserId] ASC),
    CONSTRAINT [FK_AppUser_Role] FOREIGN KEY ([RoleId]) REFERENCES [accounting].[Role] ([RoleId])
);


GO
CREATE UNIQUE NONCLUSTERED INDEX [UX_AppUser_UserName]
    ON [accounting].[AppUser]([UserName] ASC);

