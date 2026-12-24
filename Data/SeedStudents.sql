SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRAN;

DECLARE @SchoolId INT = (SELECT TOP (1) SchoolId FROM dbo.Schools ORDER BY SchoolId);
IF @SchoolId IS NULL
BEGIN
    INSERT INTO dbo.Schools (SchoolName, SchoolCode, Address, Phone, Email, Website, IsActive)
    VALUES (N'Crescent International School', N'CIS', N'12-A Main Boulevard, Lahore', N'042-111000111', N'info@crescent.edu.pk', N'https://crescent.edu.pk', 1);
    SET @SchoolId = SCOPE_IDENTITY();
END

IF NOT EXISTS (SELECT 1 FROM dbo.Branches WHERE SchoolId = @SchoolId AND BranchCode = N'MAIN')
    INSERT INTO dbo.Branches (SchoolId, BranchName, BranchCode, Address, Phone, IsActive)
    VALUES (@SchoolId, N'Main Campus', N'MAIN', N'12-A Main Boulevard, Lahore', N'042-111000111', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.Branches WHERE SchoolId = @SchoolId AND BranchCode = N'JUNIOR')
    INSERT INTO dbo.Branches (SchoolId, BranchName, BranchCode, Address, Phone, IsActive)
    VALUES (@SchoolId, N'Junior Campus', N'JUNIOR', N'45 Garden Town, Lahore', N'042-111000222', 1);

DECLARE @MainBranchId INT = (SELECT BranchId FROM dbo.Branches WHERE SchoolId = @SchoolId AND BranchCode = N'MAIN');
DECLARE @JuniorBranchId INT = (SELECT BranchId FROM dbo.Branches WHERE SchoolId = @SchoolId AND BranchCode = N'JUNIOR');

IF NOT EXISTS (SELECT 1 FROM dbo.AcademicSessions WHERE SchoolId = @SchoolId AND SessionName = N'2026-2027')
    INSERT INTO dbo.AcademicSessions (SchoolId, SessionName, StartDate, EndDate, IsCurrent, IsActive)
    VALUES (@SchoolId, N'2026-2027', '2026-04-01', '2027-03-31', 1, 1);

DECLARE @SessionId INT = (SELECT AcademicSessionId FROM dbo.AcademicSessions WHERE SchoolId = @SchoolId AND SessionName = N'2026-2027');

IF NOT EXISTS (SELECT 1 FROM dbo.Classes WHERE SchoolId = @SchoolId AND ClassCode = N'G6')
    INSERT INTO dbo.Classes (SchoolId, ClassName, ClassCode, DisplayOrder, IsActive) VALUES
    (@SchoolId, N'Grade 6', N'G6', 6, 1),
    (@SchoolId, N'Grade 7', N'G7', 7, 1),
    (@SchoolId, N'Grade 8', N'G8', 8, 1),
    (@SchoolId, N'Grade 9', N'G9', 9, 1),
    (@SchoolId, N'Grade 10', N'G10', 10, 1);

INSERT INTO dbo.Sections (ClassId, SectionName, Capacity, IsActive)
SELECT c.ClassId, s.SectionName, 30, 1
FROM dbo.Classes c
CROSS JOIN (VALUES (N'A'), (N'B')) s(SectionName)
WHERE c.SchoolId = @SchoolId
  AND c.ClassCode IN (N'G6', N'G7', N'G8', N'G9', N'G10')
  AND NOT EXISTS (
        SELECT 1 FROM dbo.Sections x
        WHERE x.ClassId = c.ClassId AND x.SectionName = s.SectionName
  );

IF OBJECT_ID('tempdb..#SeedStudents') IS NOT NULL DROP TABLE #SeedStudents;
CREATE TABLE #SeedStudents
(
    Seq INT NOT NULL PRIMARY KEY,
    FullName NVARCHAR(150) NOT NULL,
    Gender NVARCHAR(20) NOT NULL
);

INSERT INTO #SeedStudents (Seq, FullName, Gender) VALUES
(1,  N'Ahmed Raza', N'Male'),
(2,  N'Fatima Noor', N'Female'),
(3,  N'Hassan Ali', N'Male'),
(4,  N'Ayesha Khan', N'Female'),
(5,  N'Usman Tariq', N'Male'),
(6,  N'Maryam Iqbal', N'Female'),
(7,  N'Bilal Ahmed', N'Male'),
(8,  N'Hira Shah', N'Female'),
(9,  N'Hamza Sheikh', N'Male'),
(10, N'Zainab Ali', N'Female'),
(11, N'Omar Farooq', N'Male'),
(12, N'Amina Tariq', N'Female'),
(13, N'Zain Ali', N'Male'),
(14, N'Iqra Hassan', N'Female'),
(15, N'Ali Raza', N'Male'),
(16, N'Laiba Ahmed', N'Female'),
(17, N'Saad Malik', N'Male'),
(18, N'Maham Riaz', N'Female'),
(19, N'Fahad Iqbal', N'Male'),
(20, N'Sana Javed', N'Female'),
(21, N'Danish Khan', N'Male'),
(22, N'Dua Fatima', N'Female'),
(23, N'Imran Shah', N'Male'),
(24, N'Alina Sheikh', N'Female'),
(25, N'Taha Mehmood', N'Male'),
(26, N'Mehwish Khan', N'Female'),
(27, N'Rayan Siddiqui', N'Male'),
(28, N'Hania Malik', N'Female'),
(29, N'Shahzaib Anwar', N'Male'),
(30, N'Emaan Zahid', N'Female'),
(31, N'Huzaifa Qureshi', N'Male'),
(32, N'Rida Aslam', N'Female'),
(33, N'Musa Javed', N'Male'),
(34, N'Kinza Noor', N'Female'),
(35, N'Ibrahim Aslam', N'Male'),
(36, N'Areeba Shah', N'Female'),
(37, N'Arham Nadeem', N'Male'),
(38, N'Mahnoor Ali', N'Female'),
(39, N'Sameer Yousaf', N'Male'),
(40, N'Anaya Rehman', N'Female'),
(41, N'Abdullah Haider', N'Male'),
(42, N'Zoya Hussain', N'Female'),
(43, N'Mustafa Kamal', N'Male'),
(44, N'Hareem Tariq', N'Female'),
(45, N'Rehan Butt', N'Male'),
(46, N'Nimra Qureshi', N'Female'),
(47, N'Hadi Nawaz', N'Male'),
(48, N'Aleena Farooq', N'Female'),
(49, N'Zayan Akhtar', N'Male'),
(50, N'Sara Ahmed', N'Female');

INSERT INTO dbo.Students
(
    SchoolId, BranchId, StudentCode, FullName, Gender, DateOfBirth, BloodGroup,
    AdmissionDate, Phone, Email, Address, PhotoPath, IsActive
)
SELECT
    @SchoolId,
    CASE WHEN s.Seq <= 35 THEN @MainBranchId ELSE @JuniorBranchId END,
    N'CIS-2026-' + RIGHT(N'000' + CAST(s.Seq AS NVARCHAR(3)), 3),
    s.FullName,
    s.Gender,
    DATEADD(DAY, (s.Seq * 7) % 300, DATEFROMPARTS(2015 - ((s.Seq - 1) / 10), 1, 10)),
    CASE s.Seq % 8
        WHEN 0 THEN N'A+'
        WHEN 1 THEN N'A-'
        WHEN 2 THEN N'B+'
        WHEN 3 THEN N'B-'
        WHEN 4 THEN N'O+'
        WHEN 5 THEN N'O-'
        WHEN 6 THEN N'AB+'
        ELSE N'AB-'
    END,
    DATEADD(DAY, s.Seq, '2026-04-01'),
    N'03' + CAST(10 + (s.Seq % 40) AS NVARCHAR(2)) + N'-' + RIGHT(N'0000000' + CAST(1000000 + s.Seq * 137 AS NVARCHAR(7)), 7),
    LOWER(REPLACE(s.FullName, N' ', N'.')) + N'@crescent.edu.pk',
    N'House ' + CAST(10 + s.Seq AS NVARCHAR(3)) + N', Street ' + CAST(((s.Seq - 1) % 12) + 1 AS NVARCHAR(2)) + N', Lahore',
    NULL,
    CASE WHEN s.Seq IN (18, 29, 44, 50) THEN 0 ELSE 1 END
FROM #SeedStudents s
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Students st
    WHERE st.SchoolId = @SchoolId
      AND st.StudentCode = N'CIS-2026-' + RIGHT(N'000' + CAST(s.Seq AS NVARCHAR(3)), 3)
);

INSERT INTO dbo.Guardians (SchoolId, FullName, Relationship, Phone, Email, Occupation, Address)
SELECT
    @SchoolId,
    CASE WHEN s.Seq % 3 = 0 THEN N'Mrs. ' ELSE N'Mr. ' END +
        CASE WHEN s.Seq % 3 = 0
            THEN CASE (s.Seq % 4) WHEN 0 THEN N'Saima ' WHEN 1 THEN N'Nadia ' WHEN 2 THEN N'Farah ' ELSE N'Hina ' END
            ELSE CASE (s.Seq % 4) WHEN 0 THEN N'Kamran ' WHEN 1 THEN N'Naveed ' WHEN 2 THEN N'Shahid ' ELSE N'Asif ' END
        END + PARSENAME(REPLACE(s.FullName, N' ', N'.'), 1),
    CASE WHEN s.Seq % 3 = 0 THEN N'Mother' ELSE N'Father' END,
    N'03' + CAST(20 + (s.Seq % 30) AS NVARCHAR(2)) + N'-' + RIGHT(N'0000000' + CAST(2000000 + s.Seq * 91 AS NVARCHAR(7)), 7),
    LOWER(
        CASE WHEN s.Seq % 3 = 0
            THEN CASE (s.Seq % 4) WHEN 0 THEN N'saima.' WHEN 1 THEN N'nadia.' WHEN 2 THEN N'farah.' ELSE N'hina.' END
            ELSE CASE (s.Seq % 4) WHEN 0 THEN N'kamran.' WHEN 1 THEN N'naveed.' WHEN 2 THEN N'shahid.' ELSE N'asif.' END
        END + PARSENAME(REPLACE(s.FullName, N' ', N'.'), 1) + N'@mail.com'),
    CASE s.Seq % 5
        WHEN 0 THEN N'Business'
        WHEN 1 THEN N'Teacher'
        WHEN 2 THEN N'Doctor'
        WHEN 3 THEN N'Engineer'
        ELSE N'Government Officer'
    END,
    st.Address
FROM #SeedStudents s
INNER JOIN dbo.Students st
    ON st.SchoolId = @SchoolId
   AND st.StudentCode = N'CIS-2026-' + RIGHT(N'000' + CAST(s.Seq AS NVARCHAR(3)), 3)
WHERE s.Seq <= 40
  AND NOT EXISTS (
        SELECT 1
        FROM dbo.StudentGuardians sg
        INNER JOIN dbo.Students sx ON sx.StudentId = sg.StudentId
        WHERE sx.StudentCode = st.StudentCode
  );

INSERT INTO dbo.StudentGuardians (StudentId, GuardianId, IsPrimary)
SELECT st.StudentId, g.GuardianId, 1
FROM #SeedStudents s
INNER JOIN dbo.Students st
    ON st.SchoolId = @SchoolId
   AND st.StudentCode = N'CIS-2026-' + RIGHT(N'000' + CAST(s.Seq AS NVARCHAR(3)), 3)
INNER JOIN dbo.Guardians g
    ON g.SchoolId = @SchoolId
   AND g.Phone = N'03' + CAST(20 + (s.Seq % 30) AS NVARCHAR(2)) + N'-' + RIGHT(N'0000000' + CAST(2000000 + s.Seq * 91 AS NVARCHAR(7)), 7)
WHERE s.Seq <= 40
  AND NOT EXISTS (
        SELECT 1 FROM dbo.StudentGuardians sg
        WHERE sg.StudentId = st.StudentId AND sg.GuardianId = g.GuardianId
  );

INSERT INTO dbo.StudentGuardians (StudentId, GuardianId, IsPrimary)
SELECT younger.StudentId, sg.GuardianId, 1
FROM #SeedStudents s
INNER JOIN dbo.Students older
    ON older.SchoolId = @SchoolId
   AND older.StudentCode = N'CIS-2026-' + RIGHT(N'000' + CAST(s.Seq - 40 AS NVARCHAR(3)), 3)
INNER JOIN dbo.Students younger
    ON younger.SchoolId = @SchoolId
   AND younger.StudentCode = N'CIS-2026-' + RIGHT(N'000' + CAST(s.Seq AS NVARCHAR(3)), 3)
INNER JOIN dbo.StudentGuardians sg ON sg.StudentId = older.StudentId AND sg.IsPrimary = 1
WHERE s.Seq > 40
  AND NOT EXISTS (
        SELECT 1 FROM dbo.StudentGuardians x
        WHERE x.StudentId = younger.StudentId AND x.GuardianId = sg.GuardianId
  );

INSERT INTO dbo.Admissions
(
    StudentId, AcademicSessionId, ClassId, SectionId, AdmissionNumber, AdmissionDate, PreviousSchool, Status
)
SELECT
    st.StudentId,
    @SessionId,
    c.ClassId,
    sec.SectionId,
    N'ADM-2026-' + RIGHT(N'000' + CAST(s.Seq AS NVARCHAR(3)), 3),
    st.AdmissionDate,
    CASE WHEN s.Seq % 4 = 0 THEN N'Beaconhouse School System' WHEN s.Seq % 4 = 1 THEN N'The City School' ELSE NULL END,
    N'Admitted'
FROM #SeedStudents s
INNER JOIN dbo.Students st
    ON st.SchoolId = @SchoolId
   AND st.StudentCode = N'CIS-2026-' + RIGHT(N'000' + CAST(s.Seq AS NVARCHAR(3)), 3)
INNER JOIN dbo.Classes c
    ON c.SchoolId = @SchoolId
   AND c.ClassCode = N'G' + CAST(6 + ((s.Seq - 1) / 10) AS NVARCHAR(2))
INNER JOIN dbo.Sections sec
    ON sec.ClassId = c.ClassId
   AND sec.SectionName = CASE WHEN ((s.Seq - 1) % 10) < 5 THEN N'A' ELSE N'B' END
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Admissions a WHERE a.AdmissionNumber = N'ADM-2026-' + RIGHT(N'000' + CAST(s.Seq AS NVARCHAR(3)), 3)
);

INSERT INTO dbo.StudentEnrollments
(
    StudentId, AcademicSessionId, ClassId, SectionId, EnrollmentDate, Status
)
SELECT
    a.StudentId,
    a.AcademicSessionId,
    a.ClassId,
    a.SectionId,
    a.AdmissionDate,
    CASE WHEN st.IsActive = 1 THEN N'Active' ELSE N'Inactive' END
FROM dbo.Admissions a
INNER JOIN dbo.Students st ON st.StudentId = a.StudentId
WHERE a.AcademicSessionId = @SessionId
  AND NOT EXISTS (
        SELECT 1 FROM dbo.StudentEnrollments e
        WHERE e.StudentId = a.StudentId AND e.AcademicSessionId = a.AcademicSessionId
  );

COMMIT;

SELECT
    (SELECT COUNT(*) FROM dbo.Students) AS Students,
    (SELECT COUNT(*) FROM dbo.Guardians) AS Guardians,
    (SELECT COUNT(*) FROM dbo.StudentGuardians) AS StudentGuardians,
    (SELECT COUNT(*) FROM dbo.Admissions) AS Admissions,
    (SELECT COUNT(*) FROM dbo.StudentEnrollments) AS Enrollments,
    (SELECT COUNT(*) FROM dbo.Classes) AS Classes,
    (SELECT COUNT(*) FROM dbo.Sections) AS Sections,
    (SELECT COUNT(*) FROM dbo.Branches) AS Branches,
    (SELECT COUNT(*) FROM dbo.AcademicSessions) AS Sessions;
