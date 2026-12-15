-- Idempotent Production Migration Deliverable for [crm].[CRM_Customers] (Zero DROP TABLE)
IF SCHEMA_ID(N'crm') IS NULL
    EXEC(N'CREATE SCHEMA [crm] AUTHORIZATION [dbo];');
GO

IF OBJECT_ID(N'[crm].[CRM_Customers]', N'U') IS NULL
BEGIN
    CREATE TABLE [crm].[CRM_Customers]
    (
        [Id]             int IDENTITY(1,1) NOT NULL,
        [CompanyId]      int               NOT NULL,
        [DepartmentId]   int               NULL,
        [Code]           nvarchar(32)      NOT NULL,
        [FullName]       nvarchar(200)     NOT NULL,
        [Organization]   nvarchar(250)     NULL,
        [Phone]          nvarchar(32)      NULL,
        [Email]          nvarchar(150)     NULL,
        [Stage]          nvarchar(32)      NOT NULL CONSTRAINT [DF_CRM_Customers_Stage] DEFAULT (N'LEAD'),
        [OwnerUserId]    int               NULL,
        [Notes]          nvarchar(1000)    NULL,
        [IsActive]       bit               NOT NULL CONSTRAINT [DF_CRM_Customers_IsActive] DEFAULT ((1)),
        [IsDeleted]      bit               NOT NULL CONSTRAINT [DF_CRM_Customers_IsDeleted] DEFAULT ((0)),
        [CreatedAt]      datetime2(7)      NOT NULL CONSTRAINT [DF_CRM_Customers_CreatedAt] DEFAULT (SYSUTCDATETIME()),
        [CreatedBy]      int               NULL,
        [UpdatedAt]      datetime2(7)      NULL,
        [UpdatedBy]      int               NULL,
        CONSTRAINT [PK_CRM_Customers] PRIMARY KEY CLUSTERED ([Id] ASC)
    );

    CREATE UNIQUE NONCLUSTERED INDEX [UX_CRM_Customers_Company_Code_Active]
        ON [crm].[CRM_Customers] ([CompanyId], [Code])
        WHERE [IsDeleted] = 0;

    CREATE NONCLUSTERED INDEX [IX_CRM_Customers_Company_Stage_CreatedAt]
        ON [crm].[CRM_Customers] ([CompanyId], [Stage], [IsActive], [CreatedAt] DESC)
        WHERE [IsDeleted] = 0;

    CREATE NONCLUSTERED INDEX [IX_CRM_Customers_OwnerUserId]
        ON [crm].[CRM_Customers] ([OwnerUserId])
        WHERE [IsDeleted] = 0;
END
GO
