
-- ============================================
-- GYM MANAGEMENT SYSTEM
-- DATABASE SCHEMA
-- MySQL 8.0
-- ============================================

-- 1. CREATE DATABASE
CREATE DATABASE IF NOT EXISTS GymManagementDB;

USE GymManagementDB;


-- ============================================
-- 2. CREATE MEMBERS TABLE
-- ============================================

CREATE TABLE IF NOT EXISTS members
(
    MemberId INT PRIMARY KEY AUTO_INCREMENT,

    MemberCode VARCHAR(50) NOT NULL UNIQUE,

    FirstName VARCHAR(100) NOT NULL,

    LastName VARCHAR(100) NOT NULL,

    Gender VARCHAR(20) NOT NULL,

    DateOfBirth DATE NOT NULL,

    Phone VARCHAR(30) NOT NULL,

    Email VARCHAR(150) NOT NULL,

    Address VARCHAR(255) NOT NULL,

    JoinDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

    MembershipType VARCHAR(30) NOT NULL,

    AnnualFee DECIMAL(10,2) NOT NULL,

    IsActive BOOLEAN NOT NULL DEFAULT TRUE
);


-- ============================================
-- 3. CREATE INDEXES
-- ============================================

CREATE INDEX idx_member_name
ON members(FirstName, LastName);

CREATE INDEX idx_member_phone
ON members(Phone);

CREATE INDEX idx_member_membership
ON members(MembershipType);


-- ============================================
-- 4. CREATE VIEW: MEMBER INFORMATION
-- ============================================

CREATE OR REPLACE VIEW member_details AS
SELECT
    MemberId,
    MemberCode,
    CONCAT(FirstName, ' ', LastName) AS FullName,
    Gender,
    DateOfBirth,
    Phone,
    Email,
    Address,
    JoinDate,
    MembershipType,
    AnnualFee,
    IsActive
FROM members;


-- ============================================
-- 5. CREATE VIEW: MEMBERSHIP STATISTICS
-- ============================================

CREATE OR REPLACE VIEW membership_statistics AS
SELECT
    MembershipType,
    COUNT(*) AS TotalMembers,
    SUM(AnnualFee) AS TotalAnnualRevenue
FROM members
GROUP BY MembershipType;


-- ============================================
-- 6. CREATE VIEW: ACTIVE MEMBERS
-- ============================================

CREATE OR REPLACE VIEW active_members AS
SELECT *
FROM members
WHERE IsActive = TRUE;


-- ============================================
-- 7. CREATE VIEW: INACTIVE MEMBERS
-- ============================================

CREATE OR REPLACE VIEW inactive_members AS
SELECT *
FROM members
WHERE IsActive = FALSE;


-- ============================================
-- 8. DATABASE INFORMATION
-- ============================================

SELECT DATABASE() AS CurrentDatabase;

SHOW TABLES;


-- ============================================
-- END OF DATABASE SCHEMA
-- ============================================