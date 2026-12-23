-- ============================================================================
-- Hospital/Network Management Stored Procedures
-- ============================================================================
-- These procedures handle hospital provider searches and location lookups
-- for the Network Hospitals module
-- ============================================================================

-- Procedure: Usp_ProviderSearch
-- Purpose: Search hospital providers by various criteria for Insurer users
-- Parameters:
--   @SearchText (string) - Hospital name, code, or address search term
--   @CityCode (string) - Filter by city code
--   @StateCode (string) - Filter by state code
--   @SpecialityCode (string) - Filter by medical speciality (optional)
--   @NetworkCode (string) - Filter by network code (optional)
-- Returns: Matching hospital provider records
-- Columns: ProviderCode, ProviderName, Address, CityName, StateName, PhoneNo, Specialities, etc.
-- Usage: Called when users search for network hospitals
-- ============================================================================
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.ROUTINES WHERE ROUTINE_NAME = 'Usp_ProviderSearch')
BEGIN
    EXEC ('
    CREATE PROCEDURE Usp_ProviderSearch
        @SearchText NVARCHAR(100),
        @CityCode NVARCHAR(50),
        @StateCode NVARCHAR(50),
        @SpecialityCode NVARCHAR(50) = NULL,
        @NetworkCode NVARCHAR(50) = NULL
    AS
    BEGIN
        -- TODO: Add hospital provider search logic
        -- 1. Validate search text is not empty
        -- 2. Search Providers table by name, code, or address
        -- 3. Filter by city and state
        -- 4. Filter by speciality if provided
        -- 5. Filter by network if provided
        -- 6. Join with related tables (City, State, Specialities, Networks)
        -- 7. Return: ProviderCode, ProviderName, Address, City, State, Phone, Specialities
        -- 8. Order by ProviderName ASC
        -- 9. Limit to top 100 results for performance
    END
    ')
END
GO

-- Procedure: Usp_ProviderSearchMPPower
-- Purpose: Search hospital providers for MedSave PowerUser access level
-- Parameters:
--   @SearchText (string) - Hospital name, code, or address search term
--   @CityCode (string) - Filter by city code
--   @StateCode (string) - Filter by state code
--   @SpecialityCode (string) - Filter by medical speciality (optional)
--   @NetworkCode (string) - Filter by network code (optional)
-- Returns: Matching hospital provider records
-- Columns: Same as Usp_ProviderSearch
-- Usage: Called when MedSave PowerUsers search for network hospitals
-- Note: May have different access permissions than regular insurers
-- ============================================================================
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.ROUTINES WHERE ROUTINE_NAME = 'Usp_ProviderSearchMPPower')
BEGIN
    EXEC ('
    CREATE PROCEDURE Usp_ProviderSearchMPPower
        @SearchText NVARCHAR(100),
        @CityCode NVARCHAR(50),
        @StateCode NVARCHAR(50),
        @SpecialityCode NVARCHAR(50) = NULL,
        @NetworkCode NVARCHAR(50) = NULL
    AS
    BEGIN
        -- TODO: Add hospital provider search logic for MedSave PowerUsers
        -- Similar to Usp_ProviderSearch but potentially with broader access
        -- 1. Validate search text is not empty
        -- 2. Search Providers table with PowerUser-level permissions
        -- 3. Filter by city and state
        -- 4. Filter by speciality if provided
        -- 5. Filter by network if provided
        -- 6. May include additional details not shown to regular users
        -- 7. Return: ProviderCode, ProviderName, Address, City, State, Phone, Specialities
        -- 8. Order by ProviderName ASC
    END
    ')
END
GO

-- Procedure: Usp_StateCity
-- Purpose: Get state and city lookup data for location-based filtering
-- Parameters:
--   @StateCode (string) - If provided, return cities for this state; if NULL return all states
-- Returns: State/City combination data for cascading dropdown
-- Columns: StateCode, StateName, CityCode, CityName
-- Usage: Called to populate location dropdowns in hospital search
-- Note: Cascading dropdown - first call gets states, then call with StateCode gets cities
-- ============================================================================
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.ROUTINES WHERE ROUTINE_NAME = 'Usp_StateCity')
BEGIN
    EXEC ('
    CREATE PROCEDURE Usp_StateCity
        @StateCode NVARCHAR(50) = NULL
    AS
    BEGIN
        -- TODO: Add state/city lookup logic
        -- 1. If @StateCode is NULL:
        --    - Query all states from location master table
        --    - Return: StateCode, StateName
        -- 2. If @StateCode is provided:
        --    - Query all cities for that state
        --    - Return: CityCode, CityName
        -- 3. Order by name ASC
        -- This supports cascading dropdowns:
        -- - First call gets all states
        -- - After state selection, call with @StateCode to get cities for that state
        -- Example usage in UI:
        --   1. User selects State from dropdown (using results from first call)
        --   2. OnChange handler calls again with selected StateCode
        --   3. City dropdown populated with results from second call
    END
    ')
END
GO
