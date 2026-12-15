/*
===============================================================================
  e-Campus Subject Table Safety, Primary Keys, Bulk-Overwrite Guard & Audit Log
  Target SQL Server: SQL Server 2016 SP1+ / SQL Server 2017 (tested on v14.00)
  Tables Protected:
    1. dbo.ADMISSION_ALL_SEMESTER_SUBJECTS
    2. dbo.PVT_ADMISSION_ALL_SEMESTER_SUBJECTS

  What this script does (NON-DESTRUCTIVE to existing student subject data):
    - Checks for duplicate or NULL REGISTRATION_SEMESTER_ID rows before adding PKs.
    - Adds Primary Key constraints on REGISTRATION_SEMESTER_ID (if missing).
    - Creates permanent audit tables (*_AUDIT) to record every UPDATE/DELETE.
    - Creates AFTER UPDATE, DELETE triggers that:
        (a) BLOCK and ROLLBACK any UPDATE or DELETE affecting more than 1 row
            unless the session explicitly sets:
              EXEC sys.sp_set_session_context @key = N'AllowBulkSubjectUpdate', @value = 1;
        (b) Log every single-row (or approved bulk) change with old values,
            new values, timestamp, SQL login, host machine, and application name.
===============================================================================
*/

SET NOCOUNT ON;
GO

/* ---------------------------------------------------------------------------
   STEP 1: Safety Pre-Check for NULL / Duplicate Keys
--------------------------------------------------------------------------- */
IF EXISTS (SELECT 1 FROM dbo.ADMISSION_ALL_SEMESTER_SUBJECTS WHERE REGISTRATION_SEMESTER_ID IS NULL)
BEGIN
    RAISERROR('Cannot add Primary Key: NULL REGISTRATION_SEMESTER_ID found in dbo.ADMISSION_ALL_SEMESTER_SUBJECTS.', 16, 1);
    RETURN;
END

IF EXISTS (
    SELECT REGISTRATION_SEMESTER_ID
    FROM dbo.ADMISSION_ALL_SEMESTER_SUBJECTS
    GROUP BY REGISTRATION_SEMESTER_ID
    HAVING COUNT(*) > 1
)
BEGIN
    RAISERROR('Cannot add Primary Key: Duplicate REGISTRATION_SEMESTER_ID found in dbo.ADMISSION_ALL_SEMESTER_SUBJECTS.', 16, 1);
    RETURN;
END

IF EXISTS (SELECT 1 FROM dbo.PVT_ADMISSION_ALL_SEMESTER_SUBJECTS WHERE REGISTRATION_SEMESTER_ID IS NULL)
BEGIN
    RAISERROR('Cannot add Primary Key: NULL REGISTRATION_SEMESTER_ID found in dbo.PVT_ADMISSION_ALL_SEMESTER_SUBJECTS.', 16, 1);
    RETURN;
END

IF EXISTS (
    SELECT REGISTRATION_SEMESTER_ID
    FROM dbo.PVT_ADMISSION_ALL_SEMESTER_SUBJECTS
    GROUP BY REGISTRATION_SEMESTER_ID
    HAVING COUNT(*) > 1
)
BEGIN
    RAISERROR('Cannot add Primary Key: Duplicate REGISTRATION_SEMESTER_ID found in dbo.PVT_ADMISSION_ALL_SEMESTER_SUBJECTS.', 16, 1);
    RETURN;
END
GO

/* ---------------------------------------------------------------------------
   STEP 2: Add Primary Key Constraints (Idempotent)
--------------------------------------------------------------------------- */
IF NOT EXISTS (
    SELECT 1
    FROM sys.key_constraints
    WHERE [type] = 'PK'
      AND parent_object_id = OBJECT_ID(N'dbo.ADMISSION_ALL_SEMESTER_SUBJECTS')
)
BEGIN
    ALTER TABLE dbo.ADMISSION_ALL_SEMESTER_SUBJECTS
        ALTER COLUMN REGISTRATION_SEMESTER_ID INT NOT NULL;

    ALTER TABLE dbo.ADMISSION_ALL_SEMESTER_SUBJECTS
        ADD CONSTRAINT PK_ADMISSION_ALL_SEMESTER_SUBJECTS
        PRIMARY KEY CLUSTERED (REGISTRATION_SEMESTER_ID);

    PRINT 'Added PK_ADMISSION_ALL_SEMESTER_SUBJECTS.';
END
ELSE
BEGIN
    PRINT 'Primary Key already exists on dbo.ADMISSION_ALL_SEMESTER_SUBJECTS.';
END
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.key_constraints
    WHERE [type] = 'PK'
      AND parent_object_id = OBJECT_ID(N'dbo.PVT_ADMISSION_ALL_SEMESTER_SUBJECTS')
)
BEGIN
    ALTER TABLE dbo.PVT_ADMISSION_ALL_SEMESTER_SUBJECTS
        ALTER COLUMN REGISTRATION_SEMESTER_ID INT NOT NULL;

    ALTER TABLE dbo.PVT_ADMISSION_ALL_SEMESTER_SUBJECTS
        ADD CONSTRAINT PK_PVT_ADMISSION_ALL_SEMESTER_SUBJECTS
        PRIMARY KEY CLUSTERED (REGISTRATION_SEMESTER_ID);

    PRINT 'Added PK_PVT_ADMISSION_ALL_SEMESTER_SUBJECTS.';
END
ELSE
BEGIN
    PRINT 'Primary Key already exists on dbo.PVT_ADMISSION_ALL_SEMESTER_SUBJECTS.';
END
GO

/* ---------------------------------------------------------------------------
   STEP 3: Create Audit Log Tables
--------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.ADMISSION_ALL_SEMESTER_SUBJECTS_AUDIT', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ADMISSION_ALL_SEMESTER_SUBJECTS_AUDIT
    (
        AUDIT_ID                 BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ADMISSION_ALL_SEMESTER_SUBJECTS_AUDIT PRIMARY KEY,
        ACTION_TYPE              VARCHAR(10)   NOT NULL,
        REGISTRATION_SEMESTER_ID INT           NOT NULL,
        COURSE_ID                INT           NULL,
        OLD_VAC_SEM_1            INT           NULL,
        OLD_GE_SEM_1             INT           NULL,
        OLD_SEC_SEM_2            INT           NULL,
        OLD_GE_SEM_2             INT           NULL,
        OLD_VAC_SEM_3            INT           NULL,
        OLD_GE_SEM_3             INT           NULL,
        OLD_DSE_SEM_3            INT           NULL,
        OLD_SEC_SEM_4            INT           NULL,
        OLD_GE_SEM_4             INT           NULL,
        OLD_DSE_SEM_4            INT           NULL,
        NEW_VAC_SEM_1            INT           NULL,
        NEW_GE_SEM_1             INT           NULL,
        NEW_SEC_SEM_2            INT           NULL,
        NEW_GE_SEM_2             INT           NULL,
        NEW_VAC_SEM_3            INT           NULL,
        NEW_GE_SEM_3             INT           NULL,
        NEW_DSE_SEM_3            INT           NULL,
        NEW_SEC_SEM_4            INT           NULL,
        NEW_GE_SEM_4             INT           NULL,
        NEW_DSE_SEM_4            INT           NULL,
        AFFECTED_ROW_COUNT       INT           NOT NULL,
        CHANGED_AT               DATETIME2(3)  NOT NULL CONSTRAINT DF_ADMISSION_SUB_AUDIT_CHANGED_AT DEFAULT (SYSDATETIME()),
        SQL_LOGIN                SYSNAME       NULL,
        ORIGINAL_LOGIN_NAME      SYSNAME       NULL,
        HOST_NAME_VAL            NVARCHAR(128) NULL,
        APP_NAME_VAL             NVARCHAR(128) NULL,
        SESSION_ID               SMALLINT      NOT NULL
    );

    CREATE INDEX IX_ADMISSION_SUB_AUDIT_REG_SEM_ID
        ON dbo.ADMISSION_ALL_SEMESTER_SUBJECTS_AUDIT (REGISTRATION_SEMESTER_ID, CHANGED_AT DESC);

    PRINT 'Created dbo.ADMISSION_ALL_SEMESTER_SUBJECTS_AUDIT.';
END
GO

IF OBJECT_ID(N'dbo.PVT_ADMISSION_ALL_SEMESTER_SUBJECTS_AUDIT', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PVT_ADMISSION_ALL_SEMESTER_SUBJECTS_AUDIT
    (
        AUDIT_ID                 BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_PVT_ADMISSION_ALL_SEMESTER_SUBJECTS_AUDIT PRIMARY KEY,
        ACTION_TYPE              VARCHAR(10)   NOT NULL,
        REGISTRATION_SEMESTER_ID INT           NOT NULL,
        COURSE_ID                INT           NULL,
        OLD_VAC_SEM_1            INT           NULL,
        OLD_GE_SEM_1             INT           NULL,
        OLD_SEC_SEM_2            INT           NULL,
        OLD_GE_SEM_2             INT           NULL,
        OLD_VAC_SEM_3            INT           NULL,
        OLD_GE_SEM_3             INT           NULL,
        OLD_DSE_SEM_3            INT           NULL,
        OLD_SEC_SEM_4            INT           NULL,
        OLD_GE_SEM_4             INT           NULL,
        OLD_DSE_SEM_4            INT           NULL,
        NEW_VAC_SEM_1            INT           NULL,
        NEW_GE_SEM_1             INT           NULL,
        NEW_SEC_SEM_2            INT           NULL,
        NEW_GE_SEM_2             INT           NULL,
        NEW_VAC_SEM_3            INT           NULL,
        NEW_GE_SEM_3             INT           NULL,
        NEW_DSE_SEM_3            INT           NULL,
        NEW_SEC_SEM_4            INT           NULL,
        NEW_GE_SEM_4             INT           NULL,
        NEW_DSE_SEM_4            INT           NULL,
        AFFECTED_ROW_COUNT       INT           NOT NULL,
        CHANGED_AT               DATETIME2(3)  NOT NULL CONSTRAINT DF_PVT_ADMISSION_SUB_AUDIT_CHANGED_AT DEFAULT (SYSDATETIME()),
        SQL_LOGIN                SYSNAME       NULL,
        ORIGINAL_LOGIN_NAME      SYSNAME       NULL,
        HOST_NAME_VAL            NVARCHAR(128) NULL,
        APP_NAME_VAL             NVARCHAR(128) NULL,
        SESSION_ID               SMALLINT      NOT NULL
    );

    CREATE INDEX IX_PVT_ADMISSION_SUB_AUDIT_REG_SEM_ID
        ON dbo.PVT_ADMISSION_ALL_SEMESTER_SUBJECTS_AUDIT (REGISTRATION_SEMESTER_ID, CHANGED_AT DESC);

    PRINT 'Created dbo.PVT_ADMISSION_ALL_SEMESTER_SUBJECTS_AUDIT.';
END
GO

/* ---------------------------------------------------------------------------
   STEP 4: Bulk-Overwrite Protection & Audit Triggers
--------------------------------------------------------------------------- */
CREATE OR ALTER TRIGGER dbo.TR_ADMISSION_ALL_SEMESTER_SUBJECTS_SAFETY_AUDIT
ON dbo.ADMISSION_ALL_SEMESTER_SUBJECTS
AFTER UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @RowCount INT = (SELECT COUNT(*) FROM deleted);
    IF @RowCount = 0
        RETURN;

    -- Prevent accidental missing-WHERE bulk UPDATE or DELETE
    IF @RowCount > 1
       AND ISNULL(TRY_CAST(SESSION_CONTEXT(N'AllowBulkSubjectUpdate') AS INT), 0) <> 1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(
            'Blocked bulk UPDATE/DELETE (%d rows) on dbo.ADMISSION_ALL_SEMESTER_SUBJECTS. Include an explicit single-row WHERE clause or set SESSION_CONTEXT(''AllowBulkSubjectUpdate'') = 1.',
            16, 1, @RowCount
        );
        RETURN;
    END

    DECLARE @ActionType VARCHAR(10) = CASE WHEN EXISTS (SELECT 1 FROM inserted) THEN 'UPDATE' ELSE 'DELETE' END;

    INSERT INTO dbo.ADMISSION_ALL_SEMESTER_SUBJECTS_AUDIT
    (
        ACTION_TYPE, REGISTRATION_SEMESTER_ID, COURSE_ID,
        OLD_VAC_SEM_1, OLD_GE_SEM_1, OLD_SEC_SEM_2, OLD_GE_SEM_2,
        OLD_VAC_SEM_3, OLD_GE_SEM_3, OLD_DSE_SEM_3, OLD_SEC_SEM_4, OLD_GE_SEM_4, OLD_DSE_SEM_4,
        NEW_VAC_SEM_1, NEW_GE_SEM_1, NEW_SEC_SEM_2, NEW_GE_SEM_2,
        NEW_VAC_SEM_3, NEW_GE_SEM_3, NEW_DSE_SEM_3, NEW_SEC_SEM_4, NEW_GE_SEM_4, NEW_DSE_SEM_4,
        AFFECTED_ROW_COUNT, SQL_LOGIN, ORIGINAL_LOGIN_NAME, HOST_NAME_VAL, APP_NAME_VAL, SESSION_ID
    )
    SELECT
        @ActionType,
        d.REGISTRATION_SEMESTER_ID,
        COALESCE(i.COURSE_ID, d.COURSE_ID),
        d.VAC_SEM_1, d.GE_SEM_1, d.SEC_SEM_2, d.GE_SEM_2,
        d.VAC_SEM_3, d.GE_SEM_3, d.DSE_SEM_3, d.SEC_SEM_4, d.GE_SEM_4, d.DSE_SEM_4,
        i.VAC_SEM_1, i.GE_SEM_1, i.SEC_SEM_2, i.GE_SEM_2,
        i.VAC_SEM_3, i.GE_SEM_3, i.DSE_SEM_3, i.SEC_SEM_4, i.GE_SEM_4, i.DSE_SEM_4,
        @RowCount, SUSER_SNAME(), ORIGINAL_LOGIN(), HOST_NAME(), APP_NAME(), @@SPID
    FROM deleted d
    LEFT JOIN inserted i ON d.REGISTRATION_SEMESTER_ID = i.REGISTRATION_SEMESTER_ID;
END
GO

CREATE OR ALTER TRIGGER dbo.TR_PVT_ADMISSION_ALL_SEMESTER_SUBJECTS_SAFETY_AUDIT
ON dbo.PVT_ADMISSION_ALL_SEMESTER_SUBJECTS
AFTER UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @RowCount INT = (SELECT COUNT(*) FROM deleted);
    IF @RowCount = 0
        RETURN;

    -- Prevent accidental missing-WHERE bulk UPDATE or DELETE
    IF @RowCount > 1
       AND ISNULL(TRY_CAST(SESSION_CONTEXT(N'AllowBulkSubjectUpdate') AS INT), 0) <> 1
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(
            'Blocked bulk UPDATE/DELETE (%d rows) on dbo.PVT_ADMISSION_ALL_SEMESTER_SUBJECTS. Include an explicit single-row WHERE clause or set SESSION_CONTEXT(''AllowBulkSubjectUpdate'') = 1.',
            16, 1, @RowCount
        );
        RETURN;
    END

    DECLARE @ActionType VARCHAR(10) = CASE WHEN EXISTS (SELECT 1 FROM inserted) THEN 'UPDATE' ELSE 'DELETE' END;

    INSERT INTO dbo.PVT_ADMISSION_ALL_SEMESTER_SUBJECTS_AUDIT
    (
        ACTION_TYPE, REGISTRATION_SEMESTER_ID, COURSE_ID,
        OLD_VAC_SEM_1, OLD_GE_SEM_1, OLD_SEC_SEM_2, OLD_GE_SEM_2,
        OLD_VAC_SEM_3, OLD_GE_SEM_3, OLD_DSE_SEM_3, OLD_SEC_SEM_4, OLD_GE_SEM_4, OLD_DSE_SEM_4,
        NEW_VAC_SEM_1, NEW_GE_SEM_1, NEW_SEC_SEM_2, NEW_GE_SEM_2,
        NEW_VAC_SEM_3, NEW_GE_SEM_3, NEW_DSE_SEM_3, NEW_SEC_SEM_4, NEW_GE_SEM_4, NEW_DSE_SEM_4,
        AFFECTED_ROW_COUNT, SQL_LOGIN, ORIGINAL_LOGIN_NAME, HOST_NAME_VAL, APP_NAME_VAL, SESSION_ID
    )
    SELECT
        @ActionType,
        d.REGISTRATION_SEMESTER_ID,
        COALESCE(i.COURSE_ID, d.COURSE_ID),
        d.VAC_SEM_1, d.GE_SEM_1, d.SEC_SEM_2, d.GE_SEM_2,
        d.VAC_SEM_3, d.GE_SEM_3, d.DSE_SEM_3, d.SEC_SEM_4, d.GE_SEM_4, d.DSE_SEM_4,
        i.VAC_SEM_1, i.GE_SEM_1, i.SEC_SEM_2, i.GE_SEM_2,
        i.VAC_SEM_3, i.GE_SEM_3, i.DSE_SEM_3, i.SEC_SEM_4, i.GE_SEM_4, i.DSE_SEM_4,
        @RowCount, SUSER_SNAME(), ORIGINAL_LOGIN(), HOST_NAME(), APP_NAME(), @@SPID
    FROM deleted d
    LEFT JOIN inserted i ON d.REGISTRATION_SEMESTER_ID = i.REGISTRATION_SEMESTER_ID;
END
GO
