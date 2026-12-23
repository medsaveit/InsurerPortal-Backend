-- ============================================================================
-- Claims Management Stored Procedures
-- ============================================================================
-- These procedures handle claim status searches, filtering, and audit trails
-- for different user types (Insurers, Agents, etc.)
-- ============================================================================

-- Procedure: usp_InsurerClaimStatus
-- Purpose: Retrieve claim status records for Insurer portal users
-- Parameters:
--   @FromDate (date) - Start date for search
--   @ToDate (date) - End date for search
--   @RegionalOfficeCode (string) - Filter by regional office
--   @BranchOfficeCode (string) - Filter by branch office (optional)
--   @CompanyCode (string) - Filter by company/insurer
-- Returns: Claim status records matching criteria
-- Columns: FileNo, IntimationDate, PolicyNo, Status, ApprovedAmount, etc. (15 columns)
-- Usage: Called by PreAuthStatusPage and ClaimStatusPage for search
-- ============================================================================
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.ROUTINES WHERE ROUTINE_NAME = 'usp_InsurerClaimStatus')
BEGIN
    EXEC ('
    CREATE PROCEDURE usp_InsurerClaimStatus
        @FromDate DATETIME,
        @ToDate DATETIME,
        @RegionalOfficeCode NVARCHAR(50),
        @BranchOfficeCode NVARCHAR(50) = NULL,
        @CompanyCode NVARCHAR(50)
    AS
    BEGIN
        -- TODO: Add claim search logic for Insurer users
        -- 1. Validate date range
        -- 2. Verify user has access to specified RO/BODO
        -- 3. Query Claims table with filters
        -- 4. Join with related tables (Policies, Hospitals, etc.)
        -- 5. Return 15-column result set:
        --    FileNo, IntimationDate, PolicyNo, Status, EmpCode, CardNo,
        --    PatientName, ProposerName, ApprovedAmount, ApprovedDate,
        --    AdmissionDate, HospitalName, HospitalAddress, Disease, CodeNo
        -- 6. Order by IntimationDate DESC
    END
    ')
END
GO

-- Procedure: usp_AgentClaimStatus
-- Purpose: Retrieve claim status records for Agent portal users
-- Parameters:
--   @FromDate (date) - Start date for search
--   @ToDate (date) - End date for search
--   @RegionalOfficeCode (string) - Filter by regional office
--   @BranchOfficeCode (string) - Filter by branch office (optional)
--   @CompanyCode (string) - Filter by company/insurer
-- Returns: Claim status records matching criteria
-- Columns: Same as usp_InsurerClaimStatus (15 columns)
-- Usage: Called when agents search their claims
-- Note: May have different permission/access rules than insurers
-- ============================================================================
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.ROUTINES WHERE ROUTINE_NAME = 'usp_AgentClaimStatus')
BEGIN
    EXEC ('
    CREATE PROCEDURE usp_AgentClaimStatus
        @FromDate DATETIME,
        @ToDate DATETIME,
        @RegionalOfficeCode NVARCHAR(50),
        @BranchOfficeCode NVARCHAR(50) = NULL,
        @CompanyCode NVARCHAR(50)
    AS
    BEGIN
        -- TODO: Add claim search logic for Agent users
        -- Similar to usp_InsurerClaimStatus but with agent-specific filters
        -- 1. Validate date range
        -- 2. Verify agent has access to specified RO/BODO
        -- 3. Filter to show only claims associated with agent
        -- 4. Query Claims table with agent-specific access control
        -- 5. Return same 15-column result set as insurer version
        -- 6. Order by IntimationDate DESC
    END
    ')
END
GO

-- Procedure: usp_InsurerClaimAudit
-- Purpose: Retrieve claim audit/history records for detailed tracking
-- Parameters:
--   @FromDate (date) - Start date for audit search
--   @ToDate (date) - End date for audit search
--   @RegionalOfficeCode (string) - Filter by regional office
--   @BranchOfficeCode (string) - Filter by branch office (optional)
--   @CompanyCode (string) - Filter by company/insurer
-- Returns: Claim audit trail records with change history
-- Columns: AuditId, FileNo, ChangeDate, ChangedBy, FieldChanged, OldValue, NewValue, etc.
-- Usage: Called when viewing detailed claim history/audit trail
-- Note: Shows all modifications made to claims over time
-- ============================================================================
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.ROUTINES WHERE ROUTINE_NAME = 'usp_InsurerClaimAudit')
BEGIN
    EXEC ('
    CREATE PROCEDURE usp_InsurerClaimAudit
        @FromDate DATETIME,
        @ToDate DATETIME,
        @RegionalOfficeCode NVARCHAR(50),
        @BranchOfficeCode NVARCHAR(50) = NULL,
        @CompanyCode NVARCHAR(50)
    AS
    BEGIN
        -- TODO: Add claim audit trail logic
        -- 1. Validate date range
        -- 2. Query ClaimAudit/ClaimHistory table
        -- 3. Join with Claims to validate RO/BODO access
        -- 4. Show all changes made to claims (status changes, approvals, etc.)
        -- 5. Include: who made the change, when, what changed, old/new values
        -- 6. Return detailed audit trail for compliance/tracking
        -- 7. Order by ChangeDate DESC
    END
    ')
END
GO
