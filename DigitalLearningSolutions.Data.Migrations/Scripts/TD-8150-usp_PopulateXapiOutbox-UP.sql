-- Events handled:
-- Event 1. Assessment enrolled
-- Event 2. Assessment removed
-- Event 3. Question result submitted
-- Event 4. Question result confirmation requested
-- Event 5. Question result confirmed
-- Event 6. Assessment sign off requested
-- Event 7. Assessment signed off
-- Event 8: Competency achievement

-- Task list:

-- Break each step into a separate transaction DONE
-- Handle/exclude test self assessments DONE
-- Include IsSupervised bit column DONE
-- Include learner self assessment removed event DONE
-- Build competency achieved mechanism DONE
-- Adjust lookback to appropriate period or parameterise DONE
-- Remove TOP(200) (or change to @batchsize?) DONE
-- Include optional or mandatory competency  DONE
-- Add question results confirmation requested event DONE
-- Add self-assessment sign off requested event DONE


CREATE OR ALTER   PROCEDURE [dbo].[usp_PopulateXapiOutbox]
@LookbackMonths AS int = 2,
@IncludeDevCentres AS bit = 0,
@BatchSize AS int = 1000
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @LockResult INT;
    DECLARE @Now DATETIME2(3) = SYSUTCDATETIME();

    DECLARE @AssessmentEnrolled INT = 0;
	DECLARE @AssessmentRemoved INT = 0;
    DECLARE @QuestionResultsSubmitted INT = 0;
	DECLARE @QuestionResultsConfirmationRequested INT = 0;
    DECLARE @QuestionResultsVerified INT = 0;
    DECLARE @CompetenciesAchieved INT = 0;
	 DECLARE @AssessmentsSignOffRequested INT = 0;
    DECLARE @AssessmentsSignedOff INT = 0;
	DECLARE @LastMaxDate datetime2(3); 
	
	SELECT @LastMaxDate = DATEADD(MONTH, -@LookbackMonths, @Now);
	
    -- Prevent concurrent execution
    EXEC @LockResult = sys.sp_getapplock
        @Resource = 'XapiOutboxPopulation',
        @LockMode = 'Exclusive',
        @LockOwner = 'Session',
        @LockTimeout = 0;

    IF @LockResult < 0
        RETURN;

    BEGIN TRY
	
        BEGIN TRANSACTION;
        
		-- Event 1. Assessment enrolled

        INSERT INTO dbo.XapiOutbox
        (
            EventKey,
            EventType,
            EventVersion,
            SourceTable,
            SourceRecordID,
            EventDate,
            StatementID,
            Status,
            CreatedDate,
            RetryCount,
            LearnerUserID,
            LearnerLearningHubAuthID,
            SelfAssessmentID,
            SelfAssessmentName,
			SelfAssessmentIsSupervised,
            CandidateAssessmentID,
            CentreID,
            CentreName
        )
        SELECT TOP(@BatchSize)
            NEWID(),
            'AssessmentEnrolled',
            1,
            'CandidateAssessments',
            ca.ID,
            ca.StartedDate,
            NEWID(),
            'Pending',
            @Now,
            0,
            ca.DelegateUserID,
            u.LearningHubAuthId,
            ca.SelfAssessmentID,
            sa.Name,
			CASE WHEN sa.SupervisorSelfAssessmentReview = 1 OR sa.SupervisorResultsReview = 1 THEN 1 ELSE 0 END,
            ca.ID,
            ca.CentreID,
            c.CentreName
        FROM dbo.CandidateAssessments ca
        INNER JOIN dbo.Users u
            ON u.ID = ca.DelegateUserID
        INNER JOIN dbo.SelfAssessments sa
            ON sa.ID = ca.SelfAssessmentID
        LEFT JOIN dbo.Centres c
            ON c.CentreID = ca.CentreID
       WHERE ca.StartedDate >= @LastMaxDate AND
		ca.NonReportable = 0 AND
		NOT EXISTS
        (
            SELECT 1
            FROM dbo.XapiOutbox xo
            WHERE xo.EventType = 'AssessmentEnrolled'
              AND xo.SourceTable = 'CandidateAssessments'
              AND xo.SourceRecordID = ca.ID
        )
		AND	(@IncludeDevCentres = 1 OR ca.CentreID NOT IN(374, 101))
		ORDER BY ca.StartedDate;

        SET @AssessmentEnrolled = @@ROWCOUNT;

        COMMIT TRANSACTION;

		-- Event 2. Assessment removed (learner unenrolled)

		BEGIN TRANSACTION;

		INSERT INTO dbo.XapiOutbox
		(
		    EventKey,
			EventType,
		    EventVersion,
			SourceTable,
			SourceRecordID,
			EventDate,
			StatementID,
			Status,
			CreatedDate,
			RetryCount,
			LearnerUserID,
			LearnerLearningHubAuthID,
			SelfAssessmentID,
			SelfAssessmentName,
			SelfAssessmentIsSupervised,
			CandidateAssessmentID,
			CentreID,
			CentreName
		)
		SELECT TOP(@BatchSize)
			NEWID(),
			'AssessmentRemoved',
			1,
			'CandidateAssessments',
			ca.ID,
			ca.RemovedDate,
			NEWID(),
			'Pending',
			@Now,
			0,
			ca.DelegateUserID,
			u.LearningHubAuthId,
			ca.SelfAssessmentID,
		    sa.Name,
			CASE
				WHEN sa.SupervisorSelfAssessmentReview = 1
				OR sa.SupervisorResultsReview = 1
				THEN 1
				ELSE 0
			END,
			ca.ID,
			ca.CentreID,
			c.CentreName
		FROM dbo.CandidateAssessments ca
		INNER JOIN dbo.Users u
			ON u.ID = ca.DelegateUserID
		INNER JOIN dbo.SelfAssessments sa
			ON sa.ID = ca.SelfAssessmentID
		LEFT JOIN dbo.Centres c
			ON c.CentreID = ca.CentreID
		WHERE ca.RemovedDate IS NOT NULL
		AND ca.RemovedDate >= @LastMaxDate
		AND ca.NonReportable = 0
		AND NOT EXISTS
		(
			SELECT 1
			FROM dbo.XapiOutbox xo
			WHERE xo.EventType = 'AssessmentRemoved'
				AND xo.SourceTable = 'CandidateAssessments'
				AND xo.SourceRecordID = ca.ID
		)
		AND (@IncludeDevCentres = 1 OR ca.CentreID NOT IN (374, 101))
		ORDER BY ca.RemovedDate;
	
		SET @AssessmentRemoved = @@ROWCOUNT;

		COMMIT TRANSACTION;

        -- Event 3. Question result submitted

		BEGIN TRANSACTION;

        INSERT INTO dbo.XapiOutbox
        (
            EventKey,
            EventType,
            EventVersion,
            SourceTable,
            SourceRecordID,
            EventDate,
            StatementID,
            Status,
            CreatedDate,
            RetryCount,
			AssessmentQuestionID,
			AssessmentQuestionText,
			ResultID,
			ResultValue,
			ResultText,
			QuestionMinValue,
			QuestionMaxValue,
			ResultDate,
			IsRequiredQuestion,
			RequirementsMet,
            LearnerUserID,
            LearnerLearningHubAuthID,
            SelfAssessmentID,
            SelfAssessmentName,
			SelfAssessmentIsSupervised,
            CandidateAssessmentID,
            CentreID,
            CentreName,
			CompetencyID,
			CompetencyName,
			IsOptionalCompetency,
			CompetencyFrameworkID,
			CompetencyFrameworkName,
			CompetencyGroupID,
			CompetencyGroupName
        )
        SELECT TOP(@BatchSize)
            NEWID(),
            'QuestionResultSubmitted',
            1,
            'SelfAssessmentResults',
            r.ID,
            r.DateTime,
            NEWID(),
            'Pending',
            @Now,
            0,
			aq.ID,
			aq.Question,
            r.ID,
            r.Result,
			l.LevelLabel,
			aq.MinValue,
			aq.MaxValue,
            r.DateTime,
			caq.Required,
			CASE WHEN rr.LevelRAG IS NULL THEN NULL WHEN rr.LevelRAG = 3 THEN 1 ELSE 0 END,
            r.DelegateUserID,
            u.LearningHubAuthId,
            r.SelfAssessmentID,
            sa.Name,
			CASE WHEN sa.SupervisorSelfAssessmentReview = 1 OR sa.SupervisorResultsReview = 1 THEN 1 ELSE 0 END,
            ca.ID,
            ca.CentreID,
            c.CentreName,
			r.CompetencyID,
			co.Name,
			sas.Optional,
			f.ID,
			f.FrameworkName,
			cg.ID,
			cg.Name

        FROM dbo.SelfAssessmentResults r
		INNER JOIN AssessmentQuestions AS aq ON r.AssessmentQuestionID = aq.ID
		INNER JOIN CompetencyAssessmentQuestions AS caq ON r.AssessmentQuestionID = caq.AssessmentQuestionID AND r.CompetencyID = caq.CompetencyID
		INNER JOIN AssessmentQuestionLevels AS l ON aq.ID = l.AssessmentQuestionID AND r.Result = l.LevelValue
		INNER JOIN SelfAssessments AS sa ON r.SelfAssessmentID = sa.ID
		INNER JOIN SelfAssessmentStructure AS sas ON r.SelfAssessmentID = sas.SelfAssessmentID AND r.CompetencyID = sas.CompetencyID
		INNER JOIN Users AS u ON r.DelegateUserID = u.ID
		INNER JOIN CandidateAssessments AS ca ON r.SelfAssessmentID = ca.SelfAssessmentID AND r.DelegateUserID = ca.DelegateUserID AND ca.RemovedDate IS NULL
		INNER JOIN Centres AS c ON ca.CentreID = c.CentreID
		INNER JOIN Competencies AS co ON co.ID = r.CompetencyID
		INNER JOIN FrameworkCompetencies AS fc ON co.ID = fc.CompetencyID
		LEFT JOIN FrameworkCompetencyGroups AS fcg ON fc.FrameworkCompetencyGroupID = fcg.ID
		LEFT JOIN CompetencyGroups AS cg ON fcg.CompetencyGroupID = cg.ID
		INNER JOIN Frameworks AS f ON fc.FrameworkID = f.ID
		LEFT JOIN CompetencyAssessmentQuestionRoleRequirements AS rr ON r.AssessmentQuestionID = rr.AssessmentQuestionID AND r.CompetencyID = rr.CompetencyID AND r.SelfAssessmentID = rr.SelfAssessmentID AND rr.LevelValue = r.Result
        WHERE r.DateTime >= @LastMaxDate AND
		ca.NonReportable = 0 AND
		NOT EXISTS
        (
            SELECT 1
            FROM dbo.XapiOutbox xo
            WHERE xo.EventType = 'QuestionResultSubmitted'
              AND xo.SourceTable = 'SelfAssessmentResults'
              AND xo.SourceRecordID = r.ID
        )
		AND (@IncludeDevCentres = 1 OR ca.CentreID NOT IN(374, 101))
		ORDER BY r.DateTime;

        SET @QuestionResultsSubmitted = @@ROWCOUNT;

		COMMIT TRANSACTION;

		-- Event 4. Question result confirmation requested

		BEGIN TRANSACTION;

        INSERT INTO dbo.XapiOutbox
        (
            EventKey,
            EventType,
            EventVersion,
            SourceTable,
            SourceRecordID,
            EventDate,
            StatementID,
            Status,
            CreatedDate,
            RetryCount,
            ResultSupervisorVerificationID,
            ResultVerificationSignedOff,
            ResultVerificationVerifiedDate,
            ResultVerificationSuperceded,
			SupervisorUserID,
			SupervisorLearningHubAuthID,
			AssessmentQuestionID,
			AssessmentQuestionText,
			ResultID,
			ResultValue,
			ResultText,
			QuestionMinValue,
			QuestionMaxValue,
			ResultDate,
			IsRequiredQuestion,
			RequirementsMet,
            LearnerUserID,
            LearnerLearningHubAuthID,
            SelfAssessmentID,
            SelfAssessmentName,
			SelfAssessmentIsSupervised,
            CandidateAssessmentID,
            CentreID,
            CentreName,
			CompetencyID,
			CompetencyName,
			IsOptionalCompetency,
			CompetencyFrameworkID,
			CompetencyFrameworkName,
			CompetencyGroupID,
			CompetencyGroupName
        )
        SELECT TOP(@BatchSize)
            NEWID(),
            'QuestionResultConfirmationRequested',
            1,
            'SelfAssessmentResultSupervisorVerifications',
            v.ID,
            v.Verified,
            NEWID(),
            'Pending',
            @Now,
            0,
            v.ID,
            v.SignedOff,
            v.Verified,
            v.Superceded,
			aa.UserID,
			u2.LearningHubAuthId,
			aq.ID,
			aq.Question,
            r.ID,
            r.Result,
			l.LevelLabel,
			aq.MinValue,
			aq.MaxValue,
            r.DateTime,
			caq.Required,
			CASE WHEN rr.LevelRAG IS NULL THEN NULL WHEN rr.LevelRAG = 3 THEN 1 ELSE 0 END,
            r.DelegateUserID,
            u.LearningHubAuthId,
            r.SelfAssessmentID,
            sa.Name,
			CASE WHEN sa.SupervisorSelfAssessmentReview = 1 OR sa.SupervisorResultsReview = 1 THEN 1 ELSE 0 END,
            ca.ID,
            c.CentreID,
            c.CentreName,
			r.CompetencyID,
			co.Name,
			sas.Optional,
			f.ID,
			f.FrameworkName,
			cg.ID,
			cg.Name
        FROM dbo.SelfAssessmentResultSupervisorVerifications v
		INNER JOIN CandidateAssessmentSupervisors AS cas ON v.CandidateAssessmentSupervisorID = cas.ID
		INNER JOIN SupervisorDelegates AS sd ON cas.SupervisorDelegateId = sd.ID
		INNER JOIN AdminAccounts AS aa ON sd.SupervisorAdminID = aa.ID
		INNER JOIN Users AS u2 ON aa.UserID = u2.ID
		INNER JOIN SelfAssessmentResults AS r ON v.SelfAssessmentResultId = r.ID
		INNER JOIN SelfAssessmentStructure AS sas ON r.SelfAssessmentID = sas.SelfAssessmentID AND r.CompetencyID = sas.CompetencyID
		INNER JOIN AssessmentQuestions AS aq ON r.AssessmentQuestionID = aq.ID
		INNER JOIN CompetencyAssessmentQuestions AS caq ON r.AssessmentQuestionID = caq.AssessmentQuestionID AND r.CompetencyID = caq.CompetencyID
		INNER JOIN AssessmentQuestionLevels AS l ON aq.ID = l.AssessmentQuestionID AND r.Result = l.LevelValue
		INNER JOIN SelfAssessments AS sa ON r.SelfAssessmentID = sa.ID
		INNER JOIN Users AS u ON r.DelegateUserID = u.ID
		INNER JOIN CandidateAssessments AS ca ON r.SelfAssessmentID = ca.SelfAssessmentID AND r.DelegateUserID = ca.DelegateUserID AND ca.RemovedDate IS NULL
		INNER JOIN Centres AS c ON aa.CentreID = c.CentreID
		INNER JOIN Competencies AS co ON co.ID = r.CompetencyID
		INNER JOIN FrameworkCompetencies AS fc ON co.ID = fc.CompetencyID
		LEFT JOIN FrameworkCompetencyGroups AS fcg ON fc.FrameworkCompetencyGroupID = fcg.ID
		LEFT JOIN CompetencyGroups AS cg ON fcg.CompetencyGroupID = cg.ID
		INNER JOIN Frameworks AS f ON fc.FrameworkID = f.ID
		LEFT JOIN CompetencyAssessmentQuestionRoleRequirements AS rr ON r.AssessmentQuestionID = rr.AssessmentQuestionID AND r.CompetencyID = rr.CompetencyID AND r.SelfAssessmentID = rr.SelfAssessmentID AND rr.LevelValue = r.Result
        WHERE v.Superceded = 0 AND
		  ca.NonReportable = 0 AND
          v.Verified = NULL AND
          v.Requested >= @LastMaxDate
		  AND NOT EXISTS
          (
              SELECT 1
              FROM dbo.XapiOutbox xo
              WHERE xo.EventType = 'QuestionResultConfirmationRequested'
                AND xo.SourceTable =
                    'SelfAssessmentResultSupervisorVerifications'
                AND xo.SourceRecordID = v.ID
          )
		AND (@IncludeDevCentres = 1 OR ca.CentreID NOT IN(374, 101))
		  ORDER BY v.Verified;

        SET @QuestionResultsConfirmationRequested = @@ROWCOUNT;

		COMMIT TRANSACTION;

        -- Event 5. Question result verified

		BEGIN TRANSACTION;

        INSERT INTO dbo.XapiOutbox
        (
            EventKey,
            EventType,
            EventVersion,
            SourceTable,
            SourceRecordID,
            EventDate,
            StatementID,
            Status,
            CreatedDate,
            RetryCount,
            ResultSupervisorVerificationID,
            ResultVerificationSignedOff,
            ResultVerificationVerifiedDate,
            ResultVerificationSuperceded,
			SupervisorUserID,
			SupervisorLearningHubAuthID,
			AssessmentQuestionID,
			AssessmentQuestionText,
			ResultID,
			ResultValue,
			ResultText,
			QuestionMinValue,
			QuestionMaxValue,
			ResultDate,
			IsRequiredQuestion,
			RequirementsMet,
            LearnerUserID,
            LearnerLearningHubAuthID,
            SelfAssessmentID,
            SelfAssessmentName,
			SelfAssessmentIsSupervised,
            CandidateAssessmentID,
            CentreID,
            CentreName,
			CompetencyID,
			CompetencyName,
			IsOptionalCompetency,
			CompetencyFrameworkID,
			CompetencyFrameworkName,
			CompetencyGroupID,
			CompetencyGroupName
        )
        SELECT TOP(@BatchSize)
            NEWID(),
            'QuestionResultConfirmed',
            1,
            'SelfAssessmentResultSupervisorVerifications',
            v.ID,
            v.Verified,
            NEWID(),
            'Pending',
            @Now,
            0,
            v.ID,
            v.SignedOff,
            v.Verified,
            v.Superceded,
			aa.UserID,
			u2.LearningHubAuthId,
			aq.ID,
			aq.Question,
            r.ID,
            r.Result,
			l.LevelLabel,
			aq.MinValue,
			aq.MaxValue,
            r.DateTime,
			caq.Required,
			CASE WHEN rr.LevelRAG IS NULL THEN NULL WHEN rr.LevelRAG = 3 THEN 1 ELSE 0 END,
            r.DelegateUserID,
            u.LearningHubAuthId,
            r.SelfAssessmentID,
            sa.Name,
			CASE WHEN sa.SupervisorSelfAssessmentReview = 1 OR sa.SupervisorResultsReview = 1 THEN 1 ELSE 0 END,
            ca.ID,
            c.CentreID,
            c.CentreName,
			r.CompetencyID,
			co.Name,
			sas.Optional,
			f.ID,
			f.FrameworkName,
			cg.ID,
			cg.Name
        FROM dbo.SelfAssessmentResultSupervisorVerifications v
		INNER JOIN CandidateAssessmentSupervisors AS cas ON v.CandidateAssessmentSupervisorID = cas.ID
		INNER JOIN SupervisorDelegates AS sd ON cas.SupervisorDelegateId = sd.ID
		INNER JOIN AdminAccounts AS aa ON sd.SupervisorAdminID = aa.ID
		INNER JOIN Users AS u2 ON aa.UserID = u2.ID
		INNER JOIN SelfAssessmentResults AS r ON v.SelfAssessmentResultId = r.ID
		INNER JOIN SelfAssessmentStructure AS sas ON r.SelfAssessmentID = sas.SelfAssessmentID AND r.CompetencyID = sas.CompetencyID
		INNER JOIN AssessmentQuestions AS aq ON r.AssessmentQuestionID = aq.ID
		INNER JOIN CompetencyAssessmentQuestions AS caq ON r.AssessmentQuestionID = caq.AssessmentQuestionID AND r.CompetencyID = caq.CompetencyID
		INNER JOIN AssessmentQuestionLevels AS l ON aq.ID = l.AssessmentQuestionID AND r.Result = l.LevelValue
		INNER JOIN SelfAssessments AS sa ON r.SelfAssessmentID = sa.ID
		INNER JOIN Users AS u ON r.DelegateUserID = u.ID
		INNER JOIN CandidateAssessments AS ca ON r.SelfAssessmentID = ca.SelfAssessmentID AND r.DelegateUserID = ca.DelegateUserID AND ca.RemovedDate IS NULL
		INNER JOIN Centres AS c ON aa.CentreID = c.CentreID
		INNER JOIN Competencies AS co ON co.ID = r.CompetencyID
		INNER JOIN FrameworkCompetencies AS fc ON co.ID = fc.CompetencyID
		LEFT JOIN FrameworkCompetencyGroups AS fcg ON fc.FrameworkCompetencyGroupID = fcg.ID
		LEFT JOIN CompetencyGroups AS cg ON fcg.CompetencyGroupID = cg.ID
		INNER JOIN Frameworks AS f ON fc.FrameworkID = f.ID
		LEFT JOIN CompetencyAssessmentQuestionRoleRequirements AS rr ON r.AssessmentQuestionID = rr.AssessmentQuestionID AND r.CompetencyID = rr.CompetencyID AND r.SelfAssessmentID = rr.SelfAssessmentID AND rr.LevelValue = r.Result
        WHERE v.SignedOff = 1
          AND v.Superceded = 0 AND
		  ca.NonReportable = 0 AND
          v.Verified >= @LastMaxDate
		  AND NOT EXISTS
          (
              SELECT 1
              FROM dbo.XapiOutbox xo
              WHERE xo.EventType = 'QuestionResultVerified'
                AND xo.SourceTable =
                    'SelfAssessmentResultSupervisorVerifications'
                AND xo.SourceRecordID = v.ID
          )
		AND (@IncludeDevCentres = 1 OR ca.CentreID NOT IN(374, 101))
		  ORDER BY v.Verified;

        SET @QuestionResultsVerified = @@ROWCOUNT;

		COMMIT TRANSACTION;

		-- Event 6. Assessment sign off requested

		BEGIN TRANSACTION;

        INSERT INTO dbo.XapiOutbox
        (
            EventKey,
            EventType,
            EventVersion,
            SourceTable,
            SourceRecordID,
            EventDate,
            StatementID,
            Status,
            CreatedDate,
            RetryCount,
            AssessmentSupervisorVerificationID,
            AssessmentSignOffSignedOff,
            AssessmentSignOffVerifiedDate,
            LearnerUserID,
            LearnerLearningHubAuthID,
            SelfAssessmentID,
            SelfAssessmentName,
			SelfAssessmentIsSupervised,
            CandidateAssessmentID,
            CentreID,
            CentreName
        )
        SELECT TOP(@BatchSize)
            NEWID(),
            'AssessmentSignOffRequested',
            1,
            'CandidateAssessmentSupervisorVerifications',
            v.ID,
            v.Verified,
            NEWID(),
            'Pending',
            @Now,
            0,
            v.ID,
            v.SignedOff,
            v.Verified,
			u.ID,
			u.LearningHubAuthId,
			sa.ID,
			sa.Name,
			CASE WHEN sa.SupervisorSelfAssessmentReview = 1 OR sa.SupervisorResultsReview = 1 THEN 1 ELSE 0 END,
			ca.ID,
			c.CentreID,
			c.CentreName
        FROM dbo.CandidateAssessmentSupervisorVerifications v
		INNER JOIN CandidateAssessmentSupervisors AS cas ON v.CandidateAssessmentSupervisorID = cas.ID
		INNER JOIN SupervisorDelegates AS sd ON cas.SupervisorDelegateId = sd.ID
		INNER JOIN AdminAccounts AS aa ON sd.SupervisorAdminID = aa.ID
		INNER JOIN Users AS u2 ON aa.UserID = u2.ID
		INNER JOIN Users AS u ON sd.DelegateUserID = u.ID
		INNER JOIN CandidateAssessments AS ca ON cas.CandidateAssessmentID = ca.ID
		INNER JOIN SelfAssessments AS sa ON ca.SelfAssessmentID = sa.ID
		INNER JOIN Centres AS c ON aa.CentreID = c.CentreID
        WHERE v.Verified = NULL
          AND v.Requested >= @LastMaxDate AND
		  ca.NonReportable = 0
		  AND NOT EXISTS
          (
              SELECT 1
              FROM dbo.XapiOutbox xo
              WHERE xo.EventType = 'AssessmentSignOffRequested'
                AND xo.SourceTable =
                    'CandidateAssessmentSupervisorVerifications'
                AND xo.SourceRecordID = v.ID
          )
		AND (@IncludeDevCentres = 1 OR ca.CentreID NOT IN(374, 101))
		  ORDER BY v.Verified;

        SET @AssessmentsSignedOff = @@ROWCOUNT;

        COMMIT TRANSACTION;

        -- Event 7. Assessment signed off

		BEGIN TRANSACTION;

        INSERT INTO dbo.XapiOutbox
        (
            EventKey,
            EventType,
            EventVersion,
            SourceTable,
            SourceRecordID,
            EventDate,
            StatementID,
            Status,
            CreatedDate,
            RetryCount,
            AssessmentSupervisorVerificationID,
            AssessmentSignOffSignedOff,
            AssessmentSignOffVerifiedDate,
            LearnerUserID,
            LearnerLearningHubAuthID,
            SelfAssessmentID,
            SelfAssessmentName,
			SelfAssessmentIsSupervised,
            CandidateAssessmentID,
            CentreID,
            CentreName
        )
        SELECT TOP(@BatchSize)
            NEWID(),
            'AssessmentSignedOff',
            1,
            'CandidateAssessmentSupervisorVerifications',
            v.ID,
            v.Verified,
            NEWID(),
            'Pending',
            @Now,
            0,
            v.ID,
            v.SignedOff,
            v.Verified,
			u.ID,
			u.LearningHubAuthId,
			sa.ID,
			sa.Name,
			CASE WHEN sa.SupervisorSelfAssessmentReview = 1 OR sa.SupervisorResultsReview = 1 THEN 1 ELSE 0 END,
			ca.ID,
			c.CentreID,
			c.CentreName
        FROM dbo.CandidateAssessmentSupervisorVerifications v
		INNER JOIN CandidateAssessmentSupervisors AS cas ON v.CandidateAssessmentSupervisorID = cas.ID
		INNER JOIN SupervisorDelegates AS sd ON cas.SupervisorDelegateId = sd.ID
		INNER JOIN AdminAccounts AS aa ON sd.SupervisorAdminID = aa.ID
		INNER JOIN Users AS u2 ON aa.UserID = u2.ID
		INNER JOIN Users AS u ON sd.DelegateUserID = u.ID
		INNER JOIN CandidateAssessments AS ca ON cas.CandidateAssessmentID = ca.ID
		INNER JOIN SelfAssessments AS sa ON ca.SelfAssessmentID = sa.ID
		INNER JOIN Centres AS c ON aa.CentreID = c.CentreID
        WHERE v.SignedOff = 1
          AND v.Verified >= @LastMaxDate AND
		  ca.NonReportable = 0
		  AND NOT EXISTS
          (
              SELECT 1
              FROM dbo.XapiOutbox xo
              WHERE xo.EventType = 'AssessmentSignedOff'
                AND xo.SourceTable =
                    'CandidateAssessmentSupervisorVerifications'
                AND xo.SourceRecordID = v.ID
          )
		AND (@IncludeDevCentres = 1 OR ca.CentreID NOT IN(374, 101))
		  ORDER BY v.Verified;

        SET @AssessmentsSignedOff = @@ROWCOUNT;

        COMMIT TRANSACTION;

		-- Event 8: Competency achievements:

		BEGIN TRANSACTION;

        DROP TABLE IF EXISTS #NewCompetencyAchievements;

        CREATE TABLE #NewCompetencyAchievements
        (
            EventKey UNIQUEIDENTIFIER NOT NULL,
            LearnerUserID INT NOT NULL,
            LearnerLearningHubAuthID INT NULL,
            SelfAssessmentID INT NOT NULL,
            SelfAssessmentName NVARCHAR(255) NOT NULL,
            SelfAssessmentIsSupervised BIT NOT NULL,
            CandidateAssessmentID INT NULL,
            CentreID INT NULL,
            CentreName NVARCHAR(255) NULL,
            CompetencyID INT NOT NULL,
            CompetencyName NVARCHAR(500) NOT NULL,
			IsOptionalCompetency bit NULL,
            CompetencyFrameworkID INT NULL,
            CompetencyFrameworkName NVARCHAR(500) NULL,
            CompetencyGroupID INT NULL,
            CompetencyGroupName NVARCHAR(500) NULL,
            RequiredQuestionsCount SMALLINT NOT NULL,
            RequirementsMetCount SMALLINT NOT NULL,
            AchievedDate DATETIME2(3) NOT NULL
        );

        ;WITH SelfAssessmentCompetencies AS
        (
            -- Identify competencies included in each self-assessment.
            -- The role requirements table provides the self-assessment
            -- relationship for each competency.

            SELECT DISTINCT
		        sas.SelfAssessmentID,
		        sas.CompetencyID,
		        sas.Optional AS IsOptionalCompetency
		    FROM dbo.SelfAssessmentStructure sas
        ),

        RequiredQuestions AS
        (
            -- Start with the complete set of required questions.
            -- Do not start with results, as unanswered questions must still be included in the aggregation.

		    SELECT DISTINCT
				sc.SelfAssessmentID,
				sc.CompetencyID,
		        caq.AssessmentQuestionID

			FROM SelfAssessmentCompetencies sc

			INNER JOIN dbo.CompetencyAssessmentQuestions caq
				ON caq.CompetencyID = sc.CompetencyID

		    INNER JOIN dbo.CompetencyAssessmentQuestionRoleRequirements rr
				ON rr.SelfAssessmentID = sc.SelfAssessmentID
			AND rr.CompetencyID = sc.CompetencyID
			AND rr.AssessmentQuestionID = caq.AssessmentQuestionID

		    WHERE caq.Required = 1
        ),

        RecentActivity AS
        (
            -- Recently submitted results.

            SELECT
                r.DelegateUserID AS LearnerUserID,
                r.SelfAssessmentID,
                r.CompetencyID
            FROM dbo.SelfAssessmentResults r
            WHERE r.DateTime >= @LastMaxDate

            UNION

            -- Recently verified results.
            -- Include these because verification may happen long after the original result was submitted.

            SELECT
                r.DelegateUserID,
                r.SelfAssessmentID,
                r.CompetencyID
            FROM dbo.SelfAssessmentResultSupervisorVerifications v
            INNER JOIN dbo.SelfAssessmentResults r
                ON r.ID = v.SelfAssessmentResultId
            WHERE v.Verified >= @LastMaxDate
              AND v.SignedOff = 1
              AND v.Superceded = 0

            UNION

            -- Recently signed-off assessments.
            -- This allows an achievement to be generated when the final assessment-level approval is received.

            SELECT
                r.DelegateUserID,
                r.SelfAssessmentID,
                r.CompetencyID
            FROM dbo.CandidateAssessmentSupervisorVerifications v
            INNER JOIN dbo.CandidateAssessmentSupervisors cas
                ON v.CandidateAssessmentSupervisorID = cas.ID
            INNER JOIN dbo.CandidateAssessments ca
                ON cas.CandidateAssessmentID = ca.ID
            INNER JOIN dbo.SelfAssessmentResults r
                ON r.DelegateUserID = ca.DelegateUserID
               AND r.SelfAssessmentID = ca.SelfAssessmentID
            WHERE v.Verified >= @LastMaxDate
              AND v.SignedOff = 1
              AND ca.RemovedDate IS NULL
              AND ca.NonReportable = 0
        ),

        CandidateCompetencies AS
        (
            -- Find learner/assessment/competency combinations affected by recent activity.

            SELECT DISTINCT
                ra.LearnerUserID,
                ra.SelfAssessmentID,
                ra.CompetencyID
            FROM RecentActivity ra
            INNER JOIN SelfAssessmentCompetencies sc
                ON sc.SelfAssessmentID = ra.SelfAssessmentID
               AND sc.CompetencyID = ra.CompetencyID
        ),

        QuestionEvaluation AS
        (
            -- Evaluate every required question for each candidate.
            -- OUTER APPLY ensures that a missing or unmet results remains represented in the aggregation.

            SELECT
                cc.LearnerUserID,
                cc.SelfAssessmentID,
                cc.CompetencyID,
                rq.AssessmentQuestionID,
                qualifying.ResultID,
                qualifying.ResultDate,
                qualifying.VerificationDate,
                COALESCE(
                    qualifying.VerificationDate,
                    qualifying.ResultDate
                ) AS EvidenceDate

            FROM CandidateCompetencies cc

            INNER JOIN RequiredQuestions rq
                ON rq.SelfAssessmentID = cc.SelfAssessmentID
               AND rq.CompetencyID = cc.CompetencyID

            INNER JOIN dbo.SelfAssessments sa
                ON sa.ID = cc.SelfAssessmentID

            OUTER APPLY
            (
                -- Find an eligible result which meets the competency requirement for this question.

                SELECT TOP (1)
                    r.ID AS ResultID,
                    r.DateTime AS ResultDate,
                    rv.Verified AS VerificationDate

                FROM dbo.SelfAssessmentResults r

                OUTER APPLY
                (
                    -- Find a valid supervisor verification for this particular result, if one exists.

                    SELECT TOP (1)
                        v.Verified
                    FROM dbo.SelfAssessmentResultSupervisorVerifications v
                    WHERE v.SelfAssessmentResultId = r.ID
                      AND v.SignedOff = 1
                      AND v.Superceded = 0
                    ORDER BY
                        v.Verified DESC,
                        v.ID DESC
                ) rv

                WHERE r.DelegateUserID = cc.LearnerUserID
                  AND r.SelfAssessmentID = cc.SelfAssessmentID
                  AND r.CompetencyID = cc.CompetencyID
                  AND r.AssessmentQuestionID = rq.AssessmentQuestionID

                  -- The result must satisfy the requirement.
                  AND EXISTS
                  (
                      SELECT 1
                      FROM dbo.CompetencyAssessmentQuestionRoleRequirements rr
                      WHERE rr.SelfAssessmentID = r.SelfAssessmentID
                        AND rr.CompetencyID = r.CompetencyID
                        AND rr.AssessmentQuestionID = r.AssessmentQuestionID
                        AND rr.LevelValue = r.Result
                        AND rr.LevelRAG = 3
                  )

                  -- If individual results require supervisor review, a valid signed-off verification must exist.
                  AND
                  (
                      sa.SupervisorResultsReview = 0
                      OR rv.Verified IS NOT NULL
                  )

                ORDER BY
                    r.DateTime DESC,
                    r.ID DESC

            ) qualifying
        ),

        CompetencyTotals AS
        (
            -- Aggregate the question outcomes. 
			-- A competency is achieved only when every required question has a qualifying result.

            SELECT
                qe.LearnerUserID,
                qe.SelfAssessmentID,
                qe.CompetencyID,

                COUNT(*) AS RequiredQuestionsCount,

                SUM
                (
                    CASE
                        WHEN qe.ResultID IS NOT NULL THEN 1
                        ELSE 0
                    END
                ) AS RequirementsMetCount,

                MAX(qe.EvidenceDate) AS EvidenceAchievedDate

            FROM QuestionEvaluation qe

            GROUP BY
                qe.LearnerUserID,
                qe.SelfAssessmentID,
                qe.CompetencyID
        ),

        CompetencyMetadata AS
        (
            -- Retrieve the competency hierarchy snapshot.
            -- This assumes each competency has one canonical framework mapping for this event.

            SELECT
                co.ID AS CompetencyID,
                co.Name AS CompetencyName,
                f.ID AS CompetencyFrameworkID,
                f.FrameworkName AS CompetencyFrameworkName,
                cg.ID AS CompetencyGroupID,
                cg.Name AS CompetencyGroupName,

                ROW_NUMBER() OVER
                (
                    PARTITION BY co.ID
                    ORDER BY fc.FrameworkID, fc.ID
                ) AS FrameworkRow

            FROM dbo.Competencies co
            INNER JOIN dbo.FrameworkCompetencies fc
                ON fc.CompetencyID = co.ID
            INNER JOIN dbo.Frameworks f
                ON f.ID = fc.FrameworkID
            LEFT JOIN dbo.FrameworkCompetencyGroups fcg
                ON fc.FrameworkCompetencyGroupID = fcg.ID
            LEFT JOIN dbo.CompetencyGroups cg
                ON fcg.CompetencyGroupID = cg.ID
        ),

        AchievementCandidates AS
        (
            -- Keep only fully achieved competencies.
            -- Also resolve an appropriate candidate assessment and centre context for the parent outbox record.

            SELECT
                ct.LearnerUserID,
                u.LearningHubAuthId AS LearnerLearningHubAuthID,
                ct.SelfAssessmentID,
                sa.Name AS SelfAssessmentName,

                CASE
                    WHEN sa.SupervisorSelfAssessmentReview = 1
                      OR sa.SupervisorResultsReview = 1
                    THEN 1
                    ELSE 0
                END AS SelfAssessmentIsSupervised,

                assessment.CandidateAssessmentID,
                assessment.CentreID,
                assessment.CentreName,
                ct.CompetencyID,
                cm.CompetencyName,
				sas.Optional AS IsOptionalCompetency,
                cm.CompetencyFrameworkID,
                cm.CompetencyFrameworkName,
                cm.CompetencyGroupID,
                cm.CompetencyGroupName,

                ct.RequiredQuestionsCount,
                ct.RequirementsMetCount,

                CASE
                    WHEN sa.SupervisorSelfAssessmentReview = 1
                     AND assessment.AssessmentSignOffDate >
                         ct.EvidenceAchievedDate
                    THEN assessment.AssessmentSignOffDate
                    ELSE ct.EvidenceAchievedDate
                END AS AchievedDate

            FROM CompetencyTotals ct

            INNER JOIN dbo.SelfAssessments sa
                ON sa.ID = ct.SelfAssessmentID

            INNER JOIN dbo.Users u
                ON u.ID = ct.LearnerUserID

            INNER JOIN CompetencyMetadata cm
                ON cm.CompetencyID = ct.CompetencyID
               AND cm.FrameworkRow = 1
			INNER JOIN SelfAssessmentStructure AS sas ON ct.SelfAssessmentID = sas.SelfAssessmentID AND ct.CompetencyID = sas.CompetencyID
            OUTER APPLY
            (
                -- Select the most recent active candidate assessment.
                -- Where assessment-level supervisor review is required, it must have a signed-off verification.

                SELECT TOP (1)
                    ca.ID AS CandidateAssessmentID,
                    ca.CentreID,
                    c.CentreName,
                    signoff.Verified AS AssessmentSignOffDate

                FROM dbo.CandidateAssessments ca

                LEFT JOIN dbo.Centres c
                    ON c.CentreID = ca.CentreID

                OUTER APPLY
                (
                    SELECT TOP (1)
                        v.Verified
                    FROM dbo.CandidateAssessmentSupervisors cas
                    INNER JOIN dbo.CandidateAssessmentSupervisorVerifications v
                        ON v.CandidateAssessmentSupervisorID = cas.ID
                    WHERE cas.CandidateAssessmentID = ca.ID
                      AND v.SignedOff = 1
                    ORDER BY
                        v.Verified DESC,
                        v.ID DESC
                ) signoff

                WHERE ca.DelegateUserID = ct.LearnerUserID
                  AND ca.SelfAssessmentID = ct.SelfAssessmentID
                  AND ca.RemovedDate IS NULL
                  AND ca.NonReportable = 0

                  AND
                  (
                      sa.SupervisorSelfAssessmentReview = 0
                      OR signoff.Verified IS NOT NULL
                  )
				AND (@IncludeDevCentres = 1 OR ca.CentreID NOT IN(374, 101))

                ORDER BY
                    ca.StartedDate DESC,
                    ca.ID DESC

            ) assessment

            WHERE ct.RequiredQuestionsCount > 0
              AND ct.RequirementsMetCount = ct.RequiredQuestionsCount
              AND ct.EvidenceAchievedDate IS NOT NULL
              AND assessment.CandidateAssessmentID IS NOT NULL
        )

        INSERT INTO #NewCompetencyAchievements
        (
            EventKey,
            LearnerUserID,
            LearnerLearningHubAuthID,
            SelfAssessmentID,
            SelfAssessmentName,
            SelfAssessmentIsSupervised,
            CandidateAssessmentID,
            CentreID,
            CentreName,
            CompetencyID,
            CompetencyName,
			IsOptionalCompetency,
            CompetencyFrameworkID,
            CompetencyFrameworkName,
            CompetencyGroupID,
            CompetencyGroupName,
            RequiredQuestionsCount,
            RequirementsMetCount,
            AchievedDate
        )
        SELECT TOP(@BatchSize)
            NEWID(),
            ac.LearnerUserID,
            ac.LearnerLearningHubAuthID,
            ac.SelfAssessmentID,
            ac.SelfAssessmentName,
            ac.SelfAssessmentIsSupervised,
            ac.CandidateAssessmentID,
            ac.CentreID,
            ac.CentreName,
            ac.CompetencyID,
            ac.CompetencyName,
			ac.IsOptionalCompetency,
            ac.CompetencyFrameworkID,
            ac.CompetencyFrameworkName,
            ac.CompetencyGroupID,
            ac.CompetencyGroupName,
            ac.RequiredQuestionsCount,
            ac.RequirementsMetCount,
            ac.AchievedDate

        FROM AchievementCandidates ac

        -- Only create an achievement event once for the same learner, self-assessment, and competency.

        WHERE NOT EXISTS
        (
            SELECT 1
            FROM dbo.XapiOutbox xo
            INNER JOIN dbo.XapiOutboxCompetencyAchievements xca
                ON xca.XapiOutboxID = xo.ID
            WHERE xo.EventType = 'CompetencyAchieved'
              AND xo.LearnerUserID = ac.LearnerUserID
              AND xo.SelfAssessmentID = ac.SelfAssessmentID
              AND xca.CompetencyID = ac.CompetencyID
        );

        -- Insert the parent outbox event.

        INSERT INTO dbo.XapiOutbox
        (
            EventKey,
            EventType,
            EventVersion,
            SourceTable,
            SourceRecordID,
            EventDate,
            StatementID,
            Status,
            CreatedDate,
            RetryCount,
            LearnerUserID,
            LearnerLearningHubAuthID,
            SelfAssessmentID,
            SelfAssessmentName,
            SelfAssessmentIsSupervised,
            CandidateAssessmentID,
            CentreID,
            CentreName,
            CompetencyID,
            CompetencyName,
			IsOptionalCompetency,
            CompetencyFrameworkID,
            CompetencyFrameworkName,
            CompetencyGroupID,
            CompetencyGroupName
        )
        SELECT
            n.EventKey,
            'CompetencyAchieved',
            1,
            NULL,
            NULL,
            n.AchievedDate,
            NEWID(),
            'Pending',
            @Now,
            0,
            n.LearnerUserID,
            n.LearnerLearningHubAuthID,
            n.SelfAssessmentID,
            n.SelfAssessmentName,
            n.SelfAssessmentIsSupervised,
            n.CandidateAssessmentID,
            n.CentreID,
            n.CentreName,
            n.CompetencyID,
            n.CompetencyName,
			n.IsOptionalCompetency,
            n.CompetencyFrameworkID,
            n.CompetencyFrameworkName,
            n.CompetencyGroupID,
            n.CompetencyGroupName

        FROM #NewCompetencyAchievements n;

        SET @CompetenciesAchieved = @@ROWCOUNT;

        -- Insert the associated competency achievement detail.
        -- This is in the same transaction as the parent insert.

        INSERT INTO dbo.XapiOutboxCompetencyAchievements
        (
            XapiOutboxID,
            CompetencyID,
            IsAchieved,
            RequiredQuestionsCount,
            RequirementsMetCount,
            AchievedDate
        )
        SELECT
            xo.ID,
            n.CompetencyID,
            1,
            n.RequiredQuestionsCount,
            n.RequirementsMetCount,
            n.AchievedDate

        FROM #NewCompetencyAchievements n
        INNER JOIN dbo.XapiOutbox xo
            ON xo.EventKey = n.EventKey;

        DROP TABLE #NewCompetencyAchievements;

        COMMIT TRANSACTION;


        -- Return processing statistics

        SELECT
            @AssessmentEnrolled AS AssessmentEnrolled,
            @QuestionResultsSubmitted AS QuestionResultsSubmitted,
            @QuestionResultsVerified AS QuestionResultsVerified,
            @CompetenciesAchieved AS CompetenciesAchieved,
            @AssessmentsSignedOff AS AssessmentsSignedOff;

    END TRY
    BEGIN CATCH

        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        EXEC sys.sp_releaseapplock
            @Resource = 'XapiOutboxPopulation',
            @LockOwner = 'Session';

        THROW;

    END CATCH;

    EXEC sys.sp_releaseapplock
        @Resource = 'XapiOutboxPopulation',
        @LockOwner = 'Session';
END;
GO
