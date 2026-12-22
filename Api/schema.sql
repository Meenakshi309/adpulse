IF OBJECT_ID('Campaigns') IS NULL
BEGIN
    CREATE TABLE Campaigns (
        Id       INT IDENTITY PRIMARY KEY,
        TenantId INT NOT NULL,
        Name     NVARCHAR(100) NOT NULL,
        Budget   DECIMAL(12,2) NOT NULL CHECK (Budget > 0),
        Spent    DECIMAL(12,2) NOT NULL DEFAULT 0
    );
    CREATE INDEX IX_Campaigns_Tenant ON Campaigns (TenantId);
END
