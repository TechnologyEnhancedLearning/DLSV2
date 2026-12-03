namespace DigitalLearningSolutions.Data.DataServices
{
    using System;
    using System.Data;
    using System.Linq;
    using Dapper;
    using DigitalLearningSolutions.Data.Models.DiagnosticAssessment;
    using Microsoft.Extensions.Logging;

    public interface IDiagnosticAssessmentDataService
    {
        DiagnosticAssessment? GetDiagnosticAssessment(int customisationId, int candidateId, int sectionId);
        DiagnosticContent? GetDiagnosticContent(int customisationId, int sectionId);
    }

    public class DiagnosticAssessmentDataService : IDiagnosticAssessmentDataService
    {
        private readonly IDbConnection connection;
        private readonly ILogger<DiagnosticAssessmentDataService> logger;

        public DiagnosticAssessmentDataService(IDbConnection connection, ILogger<DiagnosticAssessmentDataService> logger)
        {
            this.connection = connection;
            this.logger = logger;
        }

        public DiagnosticAssessment? GetDiagnosticAssessment(int customisationId, int candidateId, int sectionId)
        {
            // NextTutorialID is the ID of the first tutorial in the section, according to Tutorials.OrderBy
            // or null if the last in the section. Similar for NextSectionID, using SectionID and SectionNumber

            // Find the next tutorial and section using separate lists of eligible tutorials and eligible sections.

            // CourseTutorials contains viewable tutorials and tutorials with a valid diagnostic assessment.
            // CourseSections also includes sections with a post learning assessment, which is section-level
            // content and should not make an otherwise unavailable tutorial a NextTutorial.

            DiagnosticAssessment? diagnosticAssessment = null;
            return connection.Query<DiagnosticAssessment, DiagnosticTutorial, DiagnosticAssessment>(
                @"  WITH CourseTutorials AS (
                    SELECT Tutorials.TutorialID,
                           Tutorials.OrderByNumber,
                           CustomisationTutorials.Status,
                           Sections.SectionID,
                           Sections.SectionNumber
                      FROM Tutorials
                           INNER JOIN Customisations
                               ON Customisations.CustomisationID = @customisationId
                           INNER JOIN Sections
                               ON Tutorials.SectionID = Sections.SectionID
                               AND Sections.ArchivedDate IS NULL
                           INNER JOIN CustomisationTutorials
                               ON CustomisationTutorials.CustomisationID = @customisationId
                               AND CustomisationTutorials.TutorialID = Tutorials.TutorialID
                               AND Tutorials.ArchivedDate IS NULL
                               AND (
                                    CustomisationTutorials.Status = 1
                                    OR (CustomisationTutorials.DiagStatus = 1 AND Sections.DiagAssessPath IS NOT NULL AND Tutorials.DiagAssessOutOf > 0)
                               )
                    ),
                    CourseSections AS (
                    SELECT DISTINCT
                           Sections.SectionID,
                           Sections.SectionNumber
                      FROM Sections
                           INNER JOIN Customisations
                               ON Customisations.CustomisationID = @customisationId
                     WHERE Sections.ArchivedDate IS NULL
                           AND Sections.ApplicationID = Customisations.ApplicationID
                           AND (
                                EXISTS (SELECT 1
                                          FROM CourseTutorials
                                         WHERE CourseTutorials.SectionID = Sections.SectionID)
                                OR (Customisations.IsAssessed = 1 AND Sections.PLAssessPath IS NOT NULL)
                           )
                    ),
                    NextSection AS (
                    SELECT TOP 1
                           CurrentSection.SectionID AS CurrentSectionID,
                           CourseSections.SectionID AS NextSectionID
                      FROM Sections AS CurrentSection
                           INNER JOIN CourseSections
                               ON CourseSections.SectionID <> CurrentSection.SectionID
                     WHERE CurrentSection.SectionID = @sectionId
                           AND CurrentSection.SectionNumber <= CourseSections.SectionNumber
                           AND (
                                CurrentSection.SectionNumber < CourseSections.SectionNumber
                                OR CurrentSection.SectionID < CourseSections.SectionID
                           )
                     ORDER BY CourseSections.SectionNumber, CourseSections.SectionID
                    ),
                    NextTutorial AS (
                    SELECT TOP 1
                           CourseTutorials.SectionID AS CurrentSectionID,
                           CourseTutorials.TutorialID AS NextTutorialID
                      FROM CourseTutorials
                     WHERE CourseTutorials.SectionID = @sectionId
                           AND CourseTutorials.Status = 1
                     ORDER BY CourseTutorials.OrderByNumber, CourseTutorials.TutorialID
                    )
                    SELECT
                        Applications.ApplicationName,
                        Applications.ApplicationInfo,
                        Customisations.CustomisationName,
                        Sections.SectionName,
                        COALESCE (aspProgress.DiagAttempts, 0) AS DiagAttempts,
                        COALESCE (aspProgress.DiagLast, 0) AS DiagLast,
                        Tutorials.DiagAssessOutOf,
                        Sections.DiagAssessPath,
                        Customisations.DiagObjSelect,
                        Sections.PLAssessPath,
                        Customisations.IsAssessed,
                        Applications.IncludeCertification,
                        Progress.Completed,
                        Applications.AssessAttempts AS MaxPostLearningAssessmentAttempts,
                        Applications.PLAPassThreshold AS PostLearningAssessmentPassThreshold,
                        Customisations.DiagCompletionThreshold AS DiagnosticAssessmentCompletionThreshold,
                        Customisations.TutCompletionThreshold AS TutorialsCompletionThreshold,
                        NextTutorial.NextTutorialId,
                        NextSection.NextSectionId,
                        CAST (CASE WHEN EXISTS(SELECT 1
                                                 FROM CourseSections
                                                WHERE SectionID <> @sectionId)
                                        THEN 1
                                   ELSE 0
                              END AS BIT) AS OtherSectionsExist,
                        CAST (CASE WHEN (Customisations.IsAssessed = 1 AND Sections.PLAssessPath IS NOT NULL)
                                        OR Sections.ConsolidationPath IS NOT NULL
                                        THEN 1
                                   WHEN EXISTS(SELECT 1
                                                 FROM CourseTutorials
                                                WHERE SectionID = @sectionId
                                                      AND Status = 1
                                              )
                                        THEN 1
                                   ELSE 0
                              END AS BIT) AS OtherItemsInSectionExist,
                         Customisations.Password,
                         Progress.PasswordSubmitted,
                        Tutorials.TutorialName,
                        CASE WHEN Tutorials.OriginalTutorialID > 0
                             THEN Tutorials.OriginalTutorialID
                             ELSE Tutorials.TutorialID
                        END AS id
                    FROM Sections
                        INNER JOIN Customisations
                            ON Customisations.ApplicationID = Sections.ApplicationID
                            AND Customisations.Active = 1
                        INNER JOIN Applications
                            ON Applications.ApplicationID = Sections.ApplicationID
                        INNER JOIN CustomisationTutorials
                            ON CustomisationTutorials.CustomisationID = Customisations.CustomisationID
                        INNER JOIN Tutorials
                            ON CustomisationTutorials.TutorialID = Tutorials.TutorialID
                            AND Tutorials.SectionID = Sections.SectionID
                        LEFT JOIN Progress
                            ON Progress.CustomisationID = Customisations.CustomisationID
                            AND Progress.CandidateID = @candidateId
                            AND Progress.RemovedDate IS NULL
                            AND Progress.SystemRefreshed = 0
                        LEFT JOIN aspProgress
                            ON aspProgress.TutorialID = CustomisationTutorials.TutorialID
                            AND aspProgress.ProgressID = Progress.ProgressID
                        LEFT JOIN NextSection
                            ON Sections.SectionID = NextSection.CurrentSectionID
                        LEFT JOIN NextTutorial
                            ON Sections.SectionID = NextTutorial.CurrentSectionID
                    WHERE
                        Customisations.CustomisationID = @customisationId
                        AND Sections.SectionID = @sectionId
                        AND Sections.ArchivedDate IS NULL
                        AND Sections.DiagAssessPath IS NOT NULL
                        AND CustomisationTutorials.DiagStatus = 1
                        AND Tutorials.DiagAssessOutOf > 0
                        AND Tutorials.ArchivedDate IS NULL
                        AND Applications.DefaultContentTypeID <> 4
                    ORDER BY
                        Tutorials.OrderByNumber,
                        id;",
                (diagnostic, tutorial) =>
                {
                    if (diagnosticAssessment == null)
                    {
                        diagnosticAssessment = diagnostic;
                    }
                    else
                    {
                        diagnosticAssessment.DiagnosticAttempts = Math.Max(
                            diagnosticAssessment.DiagnosticAttempts,
                            (int)diagnostic.DiagnosticAttempts
                        );
                        diagnosticAssessment.SectionScore += diagnostic.SectionScore;
                        diagnosticAssessment.MaxSectionScore += diagnostic.MaxSectionScore;
                    }

                    diagnosticAssessment.Tutorials.Add(tutorial);

                    return diagnosticAssessment;
                },
                new { customisationId, candidateId, sectionId },
                splitOn: "TutorialName"
            ).FirstOrDefault();
        }

        public DiagnosticContent? GetDiagnosticContent(int customisationId, int sectionId)
        {
            DiagnosticContent? diagnosticContent = null;
            return connection.Query<DiagnosticContent, int, DiagnosticContent>(
                @"
                    SELECT
                        Applications.ApplicationName,
                        Customisations.CustomisationName,
                        Sections.SectionName,
                        Sections.DiagAssessPath,
                        Customisations.DiagObjSelect,
                        Applications.PLAPassThreshold,
                        Customisations.CurrentVersion,
                        CASE WHEN Tutorials.OriginalTutorialID > 0
                            THEN Tutorials.OriginalTutorialID
                            ELSE Tutorials.TutorialID
                        END AS id
                    FROM Sections
                        INNER JOIN Customisations
                            ON Customisations.ApplicationID = Sections.ApplicationID
                            AND Customisations.Active = 1
                        INNER JOIN Applications
                            ON Applications.ApplicationID = Sections.ApplicationID
                        INNER JOIN CustomisationTutorials
                            ON CustomisationTutorials.CustomisationID = Customisations.CustomisationID
                            AND CustomisationTutorials.DiagStatus = 1
                        INNER JOIN Tutorials
                            ON Tutorials.TutorialID = CustomisationTutorials.TutorialID
                            AND Tutorials.SectionID = Sections.SectionID
                            AND Tutorials.DiagAssessOutOf > 0
                            AND Tutorials.ArchivedDate IS NULL
                    WHERE
                        Customisations.CustomisationID = @customisationId
                        AND Sections.SectionID = @sectionId
                        AND Sections.ArchivedDate IS NULL
                        AND Sections.DiagAssessPath IS NOT NULL
                        AND Applications.DefaultContentTypeID <> 4
                    ORDER BY
                        Tutorials.OrderByNumber,
                        Tutorials.TutorialID",
                (diagnostic, tutorialId) =>
                {
                    diagnosticContent ??= diagnostic;

                    diagnosticContent.Tutorials.Add(tutorialId);

                    return diagnosticContent;
                },
                new { customisationId, sectionId },
                splitOn: "id"
            ).FirstOrDefault();
        }
    }
}
