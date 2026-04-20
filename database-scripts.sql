-- Database scripts for Chit Intelligence App
-- Execute these in Azure SQL Database

CREATE TABLE Chit (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    Name NVARCHAR(255) NOT NULL,
    ChitValue DECIMAL(18,2) NOT NULL,
    TotalMembers INT NOT NULL,
    InstallmentAmount DECIMAL(18,2) NOT NULL,
    OrganizerPayoutTerm INT NOT NULL,
    DividendDistributionType INT NOT NULL,
    StartDate DATETIME2 NULL
);

CREATE TABLE ChitTerm (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    ChitId UNIQUEIDENTIFIER NOT NULL,
    TermNumber INT NOT NULL,
    WinningAmount DECIMAL(18,2) NOT NULL,
    DiscountAmount DECIMAL(18,2) NOT NULL,
    IsSelfPrized BIT NOT NULL,
    FOREIGN KEY (ChitId) REFERENCES Chit(Id) ON DELETE CASCADE
);