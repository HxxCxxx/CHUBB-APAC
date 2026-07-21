CREATE TABLE dbo.Policies (
    id                  UNIQUEIDENTIFIER      NOT NULL 
                            CONSTRAINT DF_Policies_id DEFAULT NEWID(),
    policyNumber        NVARCHAR(20)          NOT NULL,
    policyholderName    NVARCHAR(200)         NOT NULL,
    lineOfBusiness      NVARCHAR(20)          NOT NULL,
    status              NVARCHAR(20)          NOT NULL,
    premiumAmount       DECIMAL(9, 2)         NOT NULL,
    currency            NVARCHAR(3)           NOT NULL,
    effectiveDate        DATE                  NOT NULL,
    expiryDate          DATE                  NOT NULL,
    region              NVARCHAR(50)          NOT NULL,
    underwriter         NVARCHAR(200)         NULL,
    flaggedForReview    BIT                   NOT NULL 
                            CONSTRAINT DF_Policies_flaggedForReview DEFAULT (0),
    createdAt           DATETIME2(3)          NOT NULL 
                            CONSTRAINT DF_Policies_createdAt DEFAULT SYSUTCDATETIME(),
    updatedAt           DATETIME2(3)          NOT NULL 
                            CONSTRAINT DF_Policies_updatedAt DEFAULT SYSUTCDATETIME(),

    CONSTRAINT PK_Policies PRIMARY KEY CLUSTERED (id),

    CONSTRAINT UQ_Policies_policyNumber UNIQUE (policyNumber),

    CONSTRAINT CK_Policies_policyNumber_Format 
        CHECK (policyNumber LIKE 'POL-[0-9][0-9][0-9][0-9][0-9][0-9]'),

    CONSTRAINT CK_Policies_lineOfBusiness 
        CHECK (lineOfBusiness IN ('Property', 'Casualty', 'A&H', 'Marine')),

    CONSTRAINT CK_Policies_status 
        CHECK (status IN ('Active', 'Expired', 'Pending', 'Cancelled')),

    CONSTRAINT CK_Policies_premiumAmount_Range 
        CHECK (premiumAmount BETWEEN 1000 AND 5000000),

    CONSTRAINT CK_Policies_currency 
        CHECK (currency IN ('USD', 'SGD', 'HKD', 'AUD', 'JPY', 'THB')),

    CONSTRAINT CK_Policies_region 
        CHECK (region IN ('Singapore', 'Hong Kong', 'Australia', 'Japan', 
                           'Thailand', 'Indonesia', 'Malaysia', 'Philippines')),

    CONSTRAINT CK_Policies_expiryDate_After_effectiveDate 
        CHECK (expiryDate > effectiveDate)
);
GO