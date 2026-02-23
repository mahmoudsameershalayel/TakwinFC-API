-- Migration: Add Profile Completion Fields
-- Date: 2025-12-26
-- Description: Adds profile completion tracking fields to Users table and extends Academy table with all profile step fields

-- ============================================
-- Step 1: Add profile completion fields to AspNetUsers table
-- ============================================
ALTER TABLE AspNetUsers
ADD NeedsProfileCompletion BIT NOT NULL DEFAULT 1,
    ProfileCompletionStep INT NOT NULL DEFAULT 0;

-- ============================================
-- Step 2: Extend Academies table with profile fields
-- ============================================

-- Step 1 fields (Basic Information)
ALTER TABLE Academies
ADD FoundedYear INT NULL,
    CommercialRegistration NVARCHAR(100) NULL,
    TaxNumber NVARCHAR(100) NULL;

-- Step 2 fields (Contact Information)
ALTER TABLE Academies
ADD Website NVARCHAR(255) NULL,
    PhoneNumbers NVARCHAR(MAX) NULL,  -- JSON array
    SocialMedia NVARCHAR(MAX) NULL;   -- JSON array of {platform, url}

-- Step 3 fields (Location)
ALTER TABLE Academies
ADD Country NVARCHAR(100) NULL,
    City NVARCHAR(100) NULL,
    District NVARCHAR(100) NULL,
    Latitude DECIMAL(10, 8) NULL,
    Longitude DECIMAL(11, 8) NULL;

-- Step 4 fields (Visual Identity)
ALTER TABLE Academies
ADD CoverImageUrl NVARCHAR(500) NULL,
    PrimaryColor NVARCHAR(7) NULL;

-- Step 5 fields (Description)
ALTER TABLE Academies
ADD About NVARCHAR(MAX) NULL,
    Facilities NVARCHAR(MAX) NULL,
    TrainingPhilosophy NVARCHAR(MAX) NULL,
    Achievements NVARCHAR(MAX) NULL;

-- ============================================
-- Step 3: Update existing users
-- ============================================
-- Set NeedsProfileCompletion to false for users without academies
UPDATE AspNetUsers
SET NeedsProfileCompletion = 0,
    ProfileCompletionStep = 0
WHERE AcademyId IS NULL;

-- Set NeedsProfileCompletion to true for users with academies (they need to complete profile)
UPDATE AspNetUsers
SET NeedsProfileCompletion = 1,
    ProfileCompletionStep = 0
WHERE AcademyId IS NOT NULL;

-- ============================================
-- Step 4: Create indexes for better performance
-- ============================================
CREATE INDEX IX_AspNetUsers_NeedsProfileCompletion
ON AspNetUsers(NeedsProfileCompletion)
WHERE NeedsProfileCompletion = 1;

CREATE INDEX IX_AspNetUsers_ProfileCompletionStep
ON AspNetUsers(ProfileCompletionStep);

-- ============================================
-- Rollback Script (if needed)
-- ============================================
/*
-- Remove indexes
DROP INDEX IX_AspNetUsers_NeedsProfileCompletion ON AspNetUsers;
DROP INDEX IX_AspNetUsers_ProfileCompletionStep ON AspNetUsers;

-- Remove fields from AspNetUsers
ALTER TABLE AspNetUsers
DROP COLUMN NeedsProfileCompletion,
     COLUMN ProfileCompletionStep;

-- Remove fields from Academies
ALTER TABLE Academies
DROP COLUMN FoundedYear,
     COLUMN CommercialRegistration,
     COLUMN TaxNumber,
     COLUMN Website,
     COLUMN PhoneNumbers,
     COLUMN SocialMedia,
     COLUMN Country,
     COLUMN City,
     COLUMN District,
     COLUMN Latitude,
     COLUMN Longitude,
     COLUMN CoverImageUrl,
     COLUMN PrimaryColor,
     COLUMN About,
     COLUMN Facilities,
     COLUMN TrainingPhilosophy,
     COLUMN Achievements;
*/
