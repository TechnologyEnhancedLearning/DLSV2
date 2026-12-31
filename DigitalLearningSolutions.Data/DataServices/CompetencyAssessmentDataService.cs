namespace DigitalLearningSolutions.Data.DataServices
{
    using Dapper;
    using DigitalLearningSolutions.Data.Constants;
    using DigitalLearningSolutions.Data.Extensions;
    using DigitalLearningSolutions.Data.Helpers;
    using DigitalLearningSolutions.Data.Models.CompetencyAssessments;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    public interface ICompetencyAssessmentDataService
    {
        //GET DATA
        IEnumerable<CompetencyAssessment> GetAllCompetencyAssessments(int adminId);

        IEnumerable<CompetencyAssessment> GetCompetencyAssessmentsForAdminId(int adminId);

        CompetencyAssessmentBase? GetCompetencyAssessmentBaseById(int competencyAssessmentId, int adminId);

        CompetencyAssessmentBase? GetCompetencyAssessmentBaseByName(string competencyAssessmentName, int adminId);
        CompetencyAssessment? GetCompetencyAssessmentById(int competencyAssessmentId, int adminId);
        IEnumerable<NRPProfessionalGroups> GetNRPProfessionalGroups();
        IEnumerable<NRPSubGroups> GetNRPSubGroups(int? nRPProfessionalGroupID);
        IEnumerable<NRPRoles> GetNRPRoles(int? nRPSubGroupID);

        CompetencyAssessmentTaskStatus GetOrInsertAndReturnAssessmentTaskStatus(int assessmentId, bool frameworkBased);

        int[] GetLinkedFrameworkIds(int assessmentId);

        int? GetPrimaryLinkedFrameworkId(int assessmentId);

        int GetCompetencyCountByFrameworkId(int assessmentId, int frameworkId);

        IEnumerable<Competency> GetCompetenciesForCompetencyAssessment(int competencyAssessmentId);
        IEnumerable<LinkedFramework> GetLinkedFrameworksForCompetencyAssessment(int competencyAssessmentId);
        int[] GetLinkedFrameworkCompetencyIds(int competencyAssessmentId, int frameworkId);
        CompetencyAssessmentFeatures? GetCompetencyAssessmentFeaturesTaskStatus(int competencyAssessmentId);
        int? GetSelfAssessmentStructure(int competencyAssessmentId);
        IEnumerable<CompetencyWithAssessmentQuestionRoleRequirements> GetCompetencyWithAssessmentQuestionRoleRequirements(int competencyAssessmentId, int? competencyId, int? assessmentQuestionId);
        IEnumerable<SelfAssessmentReview> GetCompetencySelfAssessmentReviews(int competencyAssessmentId);
        SelfAssessmentReview? GetCompetencySelfAssessmentReviewById(int competencyAssessmentId, int selfAssessmentReviewId);
        SelfAssessmentReviewOutcomeNotification? GetSelfAssessmentReviewNotification(int reviewId);
        bool CheckIfSelfAssessmenthaveRequiredCompetency(int competencyAssessmentId);
        //UPDATE DATA
        bool UpdateCompetencyAssessmentName(int competencyAssessmentId, int adminId, string competencyAssessmentName);

        bool UpdateCompetencyRoleProfileLinks(int competencyAssessmentId, int adminId, int? professionalGroupId, int? subGroupId, int? roleId);
        bool UpdateCompetencyAssessmentBranding(
            int competencyAssessmentId,
            int adminId,
            int brandId,
            int categoryId
        );
        bool UpdateCompetencyAssessmentVocabulary(int competencyAssessmentId, int adminId, string vocabulary);
        bool UpdateCompetencyAssessmentDescription(int competencyAssessmentId, int adminId, string competencyAssessmentDescription);
        bool UpdateIntroductoryTextTaskStatus(int assessmentId, bool taskStatus);
        bool UpdateBrandingTaskStatus(int assessmentId, bool taskStatus);
        bool UpdateVocabularyTaskStatus(int assessmentId, bool taskStatus);
        bool UpdateRoleProfileLinksTaskStatus(int assessmentId, bool taskStatus);
        bool UpdateFrameworkLinksTaskStatus(int assessmentId, bool taskStatus, bool? previousStatus);
        bool RemoveSelfAssessmentFramework(int assessmentId, int frameworkId, int adminId);
        bool UpdateSelectCompetenciesTaskStatus(int assessmentId, bool taskStatus, bool? previousStatus);
        bool UpdateOptionalCompetenciesTaskStatus(int assessmentId, bool taskStatus, bool? previousStatus);
        bool UpdateRoleRequirementsTaskStatus(int assessmentId, bool taskStatus, bool? previousStatus);
        bool UpdateWorkingGroupTaskStatus(int assessmentId, bool taskStatus, bool? previousStatus);
        bool UpdateCompetencyAssessmentOptions(
           bool includeLearnerDeclarationPrompt,
           bool includesSignposting,
           bool linearNavigation,
           bool useDescriptionExpanders,
           string? questionLabelText,
           string? reviewerCommentsLabelText,
           int competencyAssessmentId, int adminId);
        bool UpdateCompetencyAssessmentOptionsTaskStatus(int assessmentId, bool taskStatus);
        void MoveCompetencyInSelfAssessment(int competencyAssessmentId,
            int competencyId,
            string direction
        );
        void MoveCompetencyGroupInSelfAssessment(int competencyAssessmentId,
            int groupId,
            string direction
        );
        bool UpdateCompetencyAssessmentFeaturesTaskStatus(int id, bool descriptionStatus, bool providerandCategoryStatus, bool vocabularyStatus,
           bool workingGroupStatus, bool AllframeworkCompetenciesStatus);
        bool UpdateCompetencyAssessmentRoleRequirementsTaskStatus(int assessmentId, bool taskStatus);
        void UpdateSelfAssessmentFromFramework(int selfAssessmentId, int? frameworkId);
        bool UpdateOptionalCompetenciesInAssessment(int selfAssessmentId, int[] groupIds, int[] selectedStructureIds);
        void UpdateMinimumOptionalCompetencies(int selfAssessmentId, int minimumOptionalCompetecies);
        void UpdateManageOptionalCompetenciesPrompt(int selfAssessmentId, string manageOptionalCompetenciesPrompt);
        bool UpdatePrimaryFrameworkCompetencies(int assessmentId, int frameworkId);
        void UpdateRoleRequirementsFlags(int assessmentId, bool enforceRoleRequirementsForSignOff, bool includeRequirementsFilters);
        int GetCountOfAsssessmentQuestionInCompetencyAssessment(int competencyAssessmentId, int assessmentQuestionId);
        bool UpdateSupervisorRolesTaskStatus(int competencyAssessmentId, bool taskCompleteChecked);
        bool UpdateSelfAssessments(int competencyAssessmentId,
                     int? signoff,
                     int? confirm,
                    int? supervisorDeclarationValue,
                    string? supervisorCustomText,
                    int? leanerDeclarationValue,
                    string? leanerCustomText
                   );
        void UpdateCompetencyAssessmentPublishStatus(int competencyAssessmentId, int status, int adminId);
        void UpdateCompetencyAssessmentPublish(int competencyAssessmentId, int status, int adminId, bool national, bool pub);
        void ArchiveSelfAssessmentReviewRequest(int reviewId);
        void UpdateSelfAssessmentReview(int selfAssessmentID, int reviewId, bool signedOff, int? commentId);
        void UpdateReviewRequestedDate(int reviewId);
        bool UpdateCompetencyAssessmentReviewTaskStatus(int assessmentId, bool taskStatus);
        //INSERT DATA
        int InsertCompetencyAssessment(int adminId, int centreId, string competencyAssessmentName);
        bool InsertSelfAssessmentFramework(int adminId, int selfAssessmentId, int frameworkId);
        bool InsertCompetenciesIntoAssessmentFromFramework(int[] selectedFrameworkCompetencyIds, int frameworkId, int competencyAssessmentId);
        bool InsertSelfAssessmentGroupedCompetencies(int selfAssessmentId, int? frameworkId);
        bool InsertSelfAssessmentUngroupedCompetencies(int selfAssessmentId, int? frameworkId);
        int InsertAssessmentQuestionRoleRequirementForSelfAssessment(int assessmentId, int assessmentQuestionId, int levelValue, int? levelRAG);
        int InsertCompetencyAssessmentQuestionRoleRequirement(int assessmentId, int competencyId, int assessmentQuestionId, int levelValue, int? levelRAG);
        void InsertIntoSelfAssessmentCollaboratorsFromFrameworkCollaborators(int selfAssessmentId, int? frameworkId);
        void InsertSelfAssessmentReview(int competencyAssessmentId, int selfAssessmentCollaboratorID, bool required);
        int InsertComment(int selfAssessmentID, int adminId, string comment, int? replyToCommentId);
        int InsertCompetencySelfAssessmentReview(int reviewId);
        void RetireCompetencyAssessment(int competencyAssessmentId, DateTime? retirementDate, string retirementReason);


        //DELETE DATA
        bool RemoveFrameworkCompetenciesFromAssessment(int competencyAssessmentId, int frameworkId);
        bool RemoveCompetencyFromAssessment(int competencyAssessmentId, int competencyId);
        bool RemoveCompetencyGroupFromAssessment(int competencyAssessmentId, int competencyGroupId);
        IEnumerable<CompetencyAssessmentCollaboratorDetail> GetCollaboratorsForCompetencyAssessmentId(int competencyAssessmentId);
        int AddCollaboratorToCompetencyAssessment(int competencyAssessmentId, string? userEmail, bool canModify, int? selectedAdminId = null);
        void RemoveCollaboratorFromCompetencyAssessment(int competencyAssessmentId, int id);
        CompetencyAssessmentCollaboratorNotification? GetCollaboratorNotification(int id, int invitedByAdminId);
        bool HasCompetencyWithSignpostedLearning(int competencyAssessmentId);
        bool DeleteCompetencyAssessmentQuestionRoleRequirement(int assessmentId, int? competencyId, int assessmentQuestionId, int levelValue);
        bool CancelCompetencyAssessment(int selfAssessmentId, int frameworkId);
    }

    public class CompetencyAssessmentDataService : ICompetencyAssessmentDataService
    {
        private const string SelfAssessmentBaseFields = @"sa.ID, sa.Name AS CompetencyAssessmentName, sa.Description, sa.BrandID,
                sa.ParentSelfAssessmentID,
                sa.[National], sa.[Public], sa.CreatedByAdminID AS OwnerAdminID,
                sa.NRPProfessionalGroupID,
                sa.NRPSubGroupID,
                sa.NRPRoleID,
                sa.PublishStatusID, sa.Vocabulary, CASE WHEN sa.CreatedByAdminID = @adminId THEN 3 WHEN sac.CanModify = 1 THEN 2 WHEN sac.CanModify = 0 THEN 1 ELSE 0 END AS UserRole,
                sa.EnforceRoleRequirementsForSignOff, sa.IncludeRequirementsFilters,
                sa.MinimumOptionalCompetencies,
                sa.ManageOptionalCompetenciesPrompt,
                sa.IncludeLearnerDeclarationPrompt, sa.IncludesSignposting, sa.LinearNavigation, sa.UseDescriptionExpanders, sa.QuestionLabel, sa.ReviewerCommentsLabel,
                sa.SupervisorSelfAssessmentReview, sa.SupervisorResultsReview, sar.ID AS SelfAssessmentReviewID, sa.SignOffSupervisorStatement, sa.SignOffRequestorStatement,
                sa.RetirementReason,
                sa.RetirementDate,
                sar.SelfAssessmentCommentID";

        private const string SelfAssessmentFields =
            @", sa.CategoryID, sa.CreatedDate,
                 b.BrandName AS Brand,
                 cc.CategoryName AS Category,
                 sa2.[Name] AS ParentSelfAssessment,
                 auOwner.Forename + ' ' + auOwner.Surname + (CASE WHEN auOwner.Active = 1 THEN '' ELSE ' (Inactive)' END) AS Owner,
                 auOwner.CentreName as CentreName,
                 sa.Archived,
                 sa.LastEdit,
                STUFF((
                    SELECT 
                        ', ' + f.FrameworkName
                    FROM 
                        SelfAssessmentFrameworks saf2
                        INNER JOIN Frameworks f ON f.ID = saf2.FrameworkId
                    WHERE 
                        saf2.SelfAssessmentId = sa.ID AND saf2.RemovedDate IS NULL
                    FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, ''
                ) AS LinkedFrameworks,
                 npg.ProfessionalGroup AS NRPProfessionalGroup,
                 nsg.SubGroup AS NRPSubGroup,
                 nr.RoleProfile AS NRPRole, sar.ID AS SelfAssessmentReviewID";

        private const string SelfAssessmentBaseTables =
            @"SelfAssessments AS sa LEFT OUTER JOIN
             SelfAssessmentCollaborators AS sac ON sac.SelfAssessmentID = sa.ID AND sac.AdminID = @adminId AND sac.IsDeleted = 0
             LEFT OUTER JOIN Brands AS b ON b.BrandID = sa.BrandID
             LEFT OUTER JOIN CourseCategories AS cc ON cc.CourseCategoryID = sa.CategoryID
             LEFT OUTER JOIN SelfAssessments AS sa2 ON sa2.ID = sa.ParentSelfAssessmentID
             LEFT OUTER JOIN AdminUsers AS auOwner ON auOwner.AdminID = sa.CreatedByAdminID
             LEFT OUTER JOIN NRPProfessionalGroups AS npg ON npg.ID = sa.NRPProfessionalGroupID
             LEFT OUTER JOIN NRPSubGroups AS nsg ON nsg.ID = sa.NRPSubGroupID
             LEFT OUTER JOIN NRPRoles AS nr ON nr.ID = sa.NRPRoleID";

        private const string SelfAssessmentTables =
            @" LEFT OUTER JOIN
             SelfAssessmentReviews AS sar ON sac.ID = sar.SelfAssessmentCollaboratorID AND sar.Archived IS NULL AND sar.ReviewComplete IS NULL";

        private readonly IDbConnection connection;
        private readonly ILogger<CompetencyAssessmentDataService> logger;

        public CompetencyAssessmentDataService(IDbConnection connection, ILogger<CompetencyAssessmentDataService> logger)
        {
            this.connection = connection;
            this.logger = logger;
        }

        public IEnumerable<CompetencyAssessment> GetAllCompetencyAssessments(int adminId)
        {
            return connection.Query<CompetencyAssessment>(
                $@"SELECT {SelfAssessmentBaseFields} {SelfAssessmentFields}
                      FROM {SelfAssessmentBaseTables} {SelfAssessmentTables}",
                new { adminId }
            );
        }

        public IEnumerable<CompetencyAssessment> GetCompetencyAssessmentsForAdminId(int adminId)
        {
            return connection.Query<CompetencyAssessment>(
                $@"SELECT {SelfAssessmentBaseFields} {SelfAssessmentFields}
                      FROM {SelfAssessmentBaseTables} {SelfAssessmentTables}
                      WHERE (sa.CreatedByAdminID = @adminId) OR
             (@adminId IN
                 (SELECT AdminID
                 FROM    SelfAssessmentCollaborators
                 WHERE (SelfAssessmentID = sa.ID) AND IsDeleted = 0))",
                new { adminId }
            );
        }

        public CompetencyAssessmentBase? GetCompetencyAssessmentBaseById(int competencyAssessmentId, int adminId)
        {
            return connection.Query<CompetencyAssessmentBase>(
                $@"SELECT {SelfAssessmentBaseFields}
                      FROM {SelfAssessmentBaseTables} {SelfAssessmentTables}
                      WHERE (sa.ID = @competencyAssessmentId)",
                new { competencyAssessmentId, adminId }
            ).FirstOrDefault();
        }

        public int InsertCompetencyAssessment(int adminId, int centreId, string competencyAssessmentName)
        {
            if ((competencyAssessmentName.Length == 0) | (adminId < 1))
            {
                logger.LogWarning(
                    $"Not inserting competency assessmente as it failed server side validation. AdminId: {adminId}, competencyAssessmentName: {competencyAssessmentName}"
                );
                return -1;
            }
            var result = connection.ExecuteScalar(
                    @"SELECT COUNT(*) FROM SelfAssessments WHERE [Name] = @competencyAssessmentName",
                    new { competencyAssessmentName }
             );
            int existingSelfAssessments = Convert.ToInt32(result);
            if (existingSelfAssessments > 0)
            {
                return -1;
            }
            var assessmentId = connection.QuerySingle<int>(
               @"INSERT INTO SelfAssessments ([Name], CreatedByCentreID, CreatedByAdminID)
                    OUTPUT INSERTED.Id
                    VALUES (@competencyAssessmentName, @centreId, @adminId)"
            ,
               new { competencyAssessmentName, centreId, adminId }
           );
            return assessmentId;
        }
        public bool UpdateCompetencyAssessmentName(int competencyAssessmentId, int adminId, string competencyAssessmentName)
        {
            if ((competencyAssessmentName.Length == 0) | (adminId < 1) | (competencyAssessmentId < 1))
            {
                logger.LogWarning(
                    $"Not updating role profile name as it failed server side validation. AdminId: {adminId}, competencyAssessmentName: {competencyAssessmentName}, competencyAssessmentId: {competencyAssessmentId}"
                );
                return false;
            }
            var result = connection.ExecuteScalar(
                @"SELECT COUNT(*) FROM SelfAssessments WHERE [Name] = @competencyAssessmentName AND ID <> @competencyAssessmentId",
                new { competencyAssessmentName, competencyAssessmentId }
            );
            int existingSelfAssessments = Convert.ToInt32(result);
            if (existingSelfAssessments > 0)
            {
                return false;
            }

            var numberOfAffectedRows = connection.Execute(
                @"UPDATE SelfAssessments SET [Name] = @competencyAssessmentName, UpdatedByAdminID = @adminId
                    WHERE ID = @competencyAssessmentId",
                new { competencyAssessmentName, adminId, competencyAssessmentId }
            );
            if (numberOfAffectedRows < 1)
            {
                logger.LogWarning(
                    "Not updating role profile name as db update failed. " +
                    $"SelfAssessmentName: {competencyAssessmentName}, admin id: {adminId}, competencyAssessmentId: {competencyAssessmentId}"
                );
                return false;
            }

            return true;
        }

        public IEnumerable<NRPProfessionalGroups> GetNRPProfessionalGroups()
        {
            return connection.Query<NRPProfessionalGroups>(
                @"SELECT ID, ProfessionalGroup, Active
                    FROM   NRPProfessionalGroups
                    WHERE (Active = 1)
                    ORDER BY ProfessionalGroup"
            );
        }

        public CompetencyAssessmentBase? GetCompetencyAssessmentBaseByName(string competencyAssessmentName, int adminId)
        {
            return connection.Query<CompetencyAssessmentBase>(
                $@"SELECT {SelfAssessmentBaseFields}
                      FROM {SelfAssessmentBaseTables} {SelfAssessmentTables}
                      WHERE (sa.Name = @competencyAssessmentName)",
                new { competencyAssessmentName, adminId }
            ).FirstOrDefault();
        }

        public bool UpdateCompetencyRoleProfileLinks(int competencyAssessmentId, int adminId, int? professionalGroupId, int? subGroupId, int? roleId)
        {
            var numberOfAffectedRows = connection.Execute(
                @"UPDATE SelfAssessments
                    SET
                        NRPProfessionalGroupID = @professionalGroupId,
                        NRPSubGroupID = @subGroupId,
                        NRPRoleID = @roleId,
                        UpdatedByAdminID = @adminId
                    WHERE ID = @competencyAssessmentId
                      AND (
                          ISNULL(NRPProfessionalGroupID, -1) <> ISNULL(@professionalGroupId, -1)
                          OR ISNULL(NRPSubGroupID, -1) <> ISNULL(@subGroupId, -1)
                          OR ISNULL(NRPRoleID, -1) <> ISNULL(@roleId, -1)
                      );",
                new { adminId, competencyAssessmentId, professionalGroupId, subGroupId, roleId }
            );
            return numberOfAffectedRows > 0;
        }
        public bool UpdateCompetencyAssessmentBranding(
            int competencyAssessmentId,
            int adminId,
            int brandId,
            int categoryId
        )
        {
            if ((competencyAssessmentId < 1) | (brandId < 1) | (categoryId < 1) | (adminId < 1))
            {
                logger.LogWarning(
                    $"Not updating competency assessment as it failed server side validation. competencyAssessmentId: {competencyAssessmentId}, brandId: {brandId}, categoryId: {categoryId},  AdminId: {adminId}"
                );
                return false;
            }

            var numberOfAffectedRows = connection.Execute(
                @"UPDATE SelfAssessments SET BrandID = @brandId, CategoryID = @categoryId, UpdatedByAdminID = @adminId
                    WHERE ID = @competencyAssessmentId",
                new { brandId, categoryId, adminId, competencyAssessmentId }
            );
            if (numberOfAffectedRows < 1)
            {
                logger.LogWarning(
                    "Not updating competency assessment branding as db update failed. " +
                    $"frameworkId: {competencyAssessmentId}, brandId: {brandId}, categoryId: {categoryId},  AdminId: {adminId}"
                );
                return false;
            }

            return true;
        }

        public bool UpdateCompetencyAssessmentDescription(int competencyAssessmentId, int adminId, string competencyAssessmentDescription)
        {
            var numberOfAffectedRows = connection.Execute(
                @"UPDATE SelfAssessments SET Description = @competencyAssessmentDescription, UpdatedByAdminID = @adminId
                    WHERE ID = @competencyAssessmentId",
                new { adminId, competencyAssessmentId, competencyAssessmentDescription }
            );
            if (numberOfAffectedRows < 1)
            {
                logger.LogWarning(
                    "Not updating competency assessment Description as db update failed. " +
                    $"frameworkId: {competencyAssessmentId}, competencyAssessmentDescription: {competencyAssessmentDescription}, AdminId: {adminId}"
                );
                return false;
            }
            return true;
        }

        public bool UpdateCompetencyAssessmentVocabulary(int competencyAssessmentId, int adminId, string vocabulary)
        {
            var numberOfAffectedRows = connection.Execute(
                @"UPDATE SelfAssessments SET Vocabulary = @vocabulary, UpdatedByAdminID = @adminId
                    WHERE ID = @competencyAssessmentId",
                new { adminId, competencyAssessmentId, vocabulary }
            );
            if (numberOfAffectedRows < 1)
            {
                logger.LogWarning(
                    "Not updating competency assessment vocabulary as db update failed. " +
                    $"frameworkId: {competencyAssessmentId}, vocabulary: {vocabulary}, AdminId: {adminId}"
                );
                return false;
            }
            return true;
        }

        public bool InsertSelfAssessmentFramework(int adminId, int selfAssessmentId, int frameworkId)
        {
            bool isPrimary = Convert.ToInt32(connection.ExecuteScalar(
                @"SELECT Count(1) FROM SelfAssessmentFrameworks
                    WHERE SelfAssessmentId = @selfAssessmentId AND IsPrimary = 1", new { selfAssessmentId })) == 0;

            var numberOfAffectedRows = connection.Execute(
                @"INSERT INTO SelfAssessmentFrameworks (SelfAssessmentId, FrameworkId, CreatedByAdminId, IsPrimary)
                    SELECT @selfAssessmentId, @frameworkId, @adminId, @isPrimary
                    WHERE NOT EXISTS (SELECT 1 FROM SelfAssessmentFrameworks WHERE SelfAssessmentId = @selfAssessmentId AND FrameworkId = @frameworkId)"
            ,
                new { adminId, selfAssessmentId, frameworkId, isPrimary }
            );
            if (numberOfAffectedRows < 1)
            {
                numberOfAffectedRows = connection.Execute(
                @"UPDATE SelfAssessmentFrameworks
                    SET RemovedDate = NULL, RemovedByAdminId = NULL, AmendedByAdminId = @adminId, IsPrimary = 0
                    WHERE SelfAssessmentId = @selfAssessmentId AND FrameworkId = @frameworkId"
            ,
                new { adminId, selfAssessmentId, frameworkId }
            );
            }
            if (numberOfAffectedRows < 1)
            {
                logger.LogWarning(
                "Not inserting SelfAssessmentFrameworks record as db insert failed. " +
                    $"selfAssessmentId: {selfAssessmentId}, frameworkId: {frameworkId}, AdminId: {adminId}"
                );
                return false;
            }

            return true;
        }

        public CompetencyAssessmentTaskStatus GetOrInsertAndReturnAssessmentTaskStatus(int assessmentId, bool frameworkBased)
        {
            bool? frameworkItemBool = frameworkBased ? false : null;
            connection.Execute(
           @"INSERT INTO SelfAssessmentTaskStatus (SelfAssessmentId, IntroductoryTextTaskStatus, BrandingTaskStatus, VocabularyTaskStatus, FrameworkLinksTaskStatus)
                    SELECT @assessmentId, @frameworkItemBool, @frameworkItemBool, @frameworkItemBool, @frameworkItemBool
                    WHERE NOT EXISTS (SELECT 1 FROM SelfAssessmentTaskStatus WHERE SelfAssessmentId = @assessmentId)", new { assessmentId, frameworkItemBool });
            return connection.Query<CompetencyAssessmentTaskStatus>(
                $@"SELECT *
                      FROM SelfAssessmentTaskStatus
                      WHERE (SelfAssessmentId = @assessmentId)",
                new { assessmentId }
            ).Single();

        }
        public bool UpdateIntroductoryTextTaskStatus(int assessmentId, bool taskStatus)
        {
            var numberOfAffectedRows = connection.Execute(
                @"UPDATE SelfAssessmentTaskStatus SET IntroductoryTextTaskStatus = @taskStatus
                    WHERE SelfAssessmentId = @assessmentId",
                new { assessmentId, taskStatus }
            );
            if (numberOfAffectedRows < 1)
            {
                logger.LogWarning(
                    "Not updating IntroductoryTextTaskStatus as db update failed. " +
                    $"assessmentId: {assessmentId}, taskStatus: {taskStatus}"
                );
                return false;
            }
            return true;
        }

        public CompetencyAssessment? GetCompetencyAssessmentById(int competencyAssessmentId, int adminId)
        {
            return connection.Query<CompetencyAssessment>(
                $@"SELECT {SelfAssessmentBaseFields} {SelfAssessmentFields}
                      FROM {SelfAssessmentBaseTables} {SelfAssessmentTables}
                      WHERE (sa.ID = @competencyAssessmentId)",
                new { competencyAssessmentId, adminId }
            ).FirstOrDefault();
        }

        public bool UpdateBrandingTaskStatus(int assessmentId, bool taskStatus)
        {
            var numberOfAffectedRows = connection.Execute(
                @"UPDATE SelfAssessmentTaskStatus SET BrandingTaskStatus = @taskStatus
                    WHERE SelfAssessmentId = @assessmentId",
                new { assessmentId, taskStatus }
            );
            if (numberOfAffectedRows < 1)
            {
                logger.LogWarning(
                    "Not updating BrandingTaskStatus as db update failed. " +
                    $"assessmentId: {assessmentId}, taskStatus: {taskStatus}"
                );
                return false;
            }
            return true;
        }

        public bool UpdateVocabularyTaskStatus(int assessmentId, bool taskStatus)
        {
            var numberOfAffectedRows = connection.Execute(
                @"UPDATE SelfAssessmentTaskStatus SET VocabularyTaskStatus = @taskStatus
                    WHERE SelfAssessmentId = @assessmentId",
                new { assessmentId, taskStatus }
            );
            if (numberOfAffectedRows < 1)
            {
                logger.LogWarning(
                    "Not updating VocabularyTaskStatus as db update failed. " +
                    $"assessmentId: {assessmentId}, taskStatus: {taskStatus}"
                );
                return false;
            }
            return true;
        }

        public IEnumerable<NRPSubGroups> GetNRPSubGroups(int? nRPProfessionalGroupID)
        {
            return connection.Query<NRPSubGroups>(
                @"SELECT ID, SubGroup, Active
                    FROM   NRPSubGroups
                    WHERE (Active = 1) AND (NRPProfessionalGroupID = @nRPProfessionalGroupID)
                    ORDER BY SubGroup", new { nRPProfessionalGroupID }
            );
        }

        public IEnumerable<NRPRoles> GetNRPRoles(int? nRPSubGroupID)
        {
            return connection.Query<NRPRoles>(
                @"SELECT ID, RoleProfile AS ProfileName, Active
                    FROM   NRPRoles
                    WHERE (Active = 1) AND (NRPSubGroupID = @nRPSubGroupID)
                    ORDER BY RoleProfile", new { nRPSubGroupID }
            );
        }

        public bool UpdateRoleProfileLinksTaskStatus(int assessmentId, bool taskStatus)
        {
            var numberOfAffectedRows = connection.Execute(
               @"UPDATE SelfAssessmentTaskStatus SET NationalRoleProfileTaskStatus = @taskStatus
                    WHERE SelfAssessmentId = @assessmentId",
               new { assessmentId, taskStatus }
           );
            if (numberOfAffectedRows < 1)
            {
                logger.LogWarning(
                    "Not updating NationalRoleProfileTaskStatus as db update failed. " +
                    $"assessmentId: {assessmentId}, taskStatus: {taskStatus}"
                );
                return false;
            }
            return true;
        }

        public int[] GetLinkedFrameworkIds(int assessmentId)
        {
            return [.. connection.Query<int>(
              @"SELECT FrameworkId
                    FROM   SelfAssessmentFrameworks
                    WHERE (SelfAssessmentId = @assessmentId) AND (RemovedDate IS NULL) AND (IsPrimary = 0)
                    ORDER BY ID",
              new { assessmentId }
          )];
        }

        public bool RemoveSelfAssessmentFramework(int assessmentId, int frameworkId, int adminId)
        {
            var numberOfAffectedRows = connection.Execute(
                @"UPDATE SelfAssessmentFrameworks SET RemovedDate = @removedDate, RemovedByAdminId = @adminId
                    WHERE SelfAssessmentId = @assessmentId AND FrameworkId = @frameworkId",
                new { removedDate = DateTime.Now, assessmentId, frameworkId, adminId }
            );
            if (numberOfAffectedRows < 1)
            {
                logger.LogWarning(
                    "Not updating SelfAssessmentFrameworks as db update failed. " +
                    $"assessmentId: {assessmentId}, frameworkId: {frameworkId}, adminId: {adminId}"
                );
                return false;
            }
            return true;
        }

        public int? GetPrimaryLinkedFrameworkId(int assessmentId)
        {
            return connection.QuerySingleOrDefault<int?>(
              @"SELECT TOP(1) FrameworkId
                    FROM   SelfAssessmentFrameworks
                    WHERE (SelfAssessmentId = @assessmentId) AND (RemovedDate IS NULL) AND (IsPrimary = 1)
                    ORDER BY ID DESC",
              new { assessmentId }
          );
        }

        public bool UpdateFrameworkLinksTaskStatus(int assessmentId, bool taskStatus, bool? previousStatus)
        {
            var numberOfAffectedRows = connection.Execute(
               @"IF EXISTS (SELECT 1 FROM SelfAssessmentTaskStatus WHERE SelfAssessmentId = @assessmentId)
                    BEGIN
                        UPDATE SelfAssessmentTaskStatus SET FrameworkLinksTaskStatus = @taskStatus
                            WHERE SelfAssessmentId = @assessmentId
                                AND (@previousStatus IS NULL OR FrameworkLinksTaskStatus = @previousStatus);
                    END
                ELSE
                    BEGIN
                        INSERT INTO SelfAssessmentTaskStatus
                            (SelfAssessmentId, FrameworkLinksTaskStatus)
                        VALUES (@assessmentId, @taskStatus);
                    END",
               new { assessmentId, taskStatus, previousStatus }
           );
            if (numberOfAffectedRows < 1)
            {
                logger.LogWarning(
                    "Not updating FrameworkLinksTaskStatus as db update failed. " +
                    $"assessmentId: {assessmentId}, taskStatus: {taskStatus}"
                );
                return false;
            }
            return true;
        }

        public int GetCompetencyCountByFrameworkId(int assessmentId, int frameworkId)
        {
            return connection.ExecuteScalar<int>(
              @"SELECT COUNT(sas.CompetencyID) AS Competencies
                   FROM   SelfAssessmentStructure AS sas INNER JOIN
                             FrameworkCompetencies AS fc ON sas.CompetencyID = fc.CompetencyID INNER JOIN
                             SelfAssessmentFrameworks AS saf ON fc.FrameworkID = saf.FrameworkId AND sas.SelfAssessmentID = saf.SelfAssessmentId
                    WHERE (saf.SelfAssessmentId = @assessmentId) AND (saf.FrameworkId = @frameworkId)",
              new { assessmentId, frameworkId }
          );
        }

        public bool RemoveFrameworkCompetenciesFromAssessment(int competencyAssessmentId, int frameworkId)
        {
            var numberOfAffectedRows = connection.Execute(
               @"DELETE FROM SelfAssessmentStructure
                    FROM   SelfAssessmentStructure INNER JOIN
                                 FrameworkCompetencies AS fc ON SelfAssessmentStructure.CompetencyID = fc.CompetencyID INNER JOIN
                                 SelfAssessmentFrameworks AS saf ON fc.FrameworkID = saf.FrameworkId AND SelfAssessmentStructure.SelfAssessmentID = saf.SelfAssessmentId
                    WHERE (saf.SelfAssessmentId = @competencyAssessmentId) AND (saf.FrameworkId = @frameworkId)",
               new { competencyAssessmentId, frameworkId }
           );
            if (numberOfAffectedRows < 1)
            {
                logger.LogWarning(
                    "Not removing competencies linked to source framework as db update failed. " +
                    $"assessmentId: {competencyAssessmentId}, taskStatus: {frameworkId}"
                );
                return false;
            }
            return true;
        }

        public bool UpdateSelectCompetenciesTaskStatus(int assessmentId, bool taskStatus, bool? previousStatus)
        {
            var numberOfAffectedRows = connection.Execute(
               @"UPDATE SelfAssessmentTaskStatus SET SelectCompetenciesTaskStatus = @taskStatus
                    WHERE SelfAssessmentId = @assessmentId AND (@previousStatus IS NULL OR SelectCompetenciesTaskStatus = @previousStatus)",
               new { assessmentId, taskStatus, previousStatus }
           );
            if (numberOfAffectedRows < 1)
            {
                logger.LogWarning(
                    "Not updating SelectCompetenciesTaskStatus as db update failed. " +
                    $"assessmentId: {assessmentId}, taskStatus: {taskStatus}"
                );
                return false;
            }
            return true;
        }
        public bool UpdateOptionalCompetenciesTaskStatus(int assessmentId, bool taskStatus, bool? previousStatus)
        {
            var numberOfAffectedRows = connection.Execute(
               @"UPDATE SelfAssessmentTaskStatus SET OptionalCompetenciesTaskStatus = @taskStatus
                    WHERE SelfAssessmentId = @assessmentId AND (@previousStatus IS NULL OR OptionalCompetenciesTaskStatus = @previousStatus)",
               new { assessmentId, taskStatus, previousStatus }
           );
            if (numberOfAffectedRows < 1)
            {
                logger.LogWarning(
                    "Not updating OptionalCompetenciesTaskStatus as db update failed. " +
                    $"assessmentId: {assessmentId}, taskStatus: {taskStatus}"
                );
                return false;
            }
            return true;
        }
        public bool UpdateRoleRequirementsTaskStatus(int assessmentId, bool taskStatus, bool? previousStatus)
        {
            var numberOfAffectedRows = connection.Execute(
               @"UPDATE SelfAssessmentTaskStatus SET RoleRequirementsTaskStatus = @taskStatus
                    WHERE SelfAssessmentId = @assessmentId AND (@previousStatus IS NULL OR RoleRequirementsTaskStatus = @previousStatus)",
               new { assessmentId, taskStatus, previousStatus }
           );
            if (numberOfAffectedRows < 1)
            {
                logger.LogWarning(
                    "Not updating RoleRequirementsTaskStatus as db update failed. " +
                    $"assessmentId: {assessmentId}, taskStatus: {taskStatus}"
                );
                return false;
            }
            return true;
        }
        public bool UpdateWorkingGroupTaskStatus(int assessmentId, bool taskStatus, bool? previousStatus)
        {
            var numberOfAffectedRows = connection.Execute(
               @"UPDATE SelfAssessmentTaskStatus SET WorkingGroupTaskStatus = @taskStatus
                    WHERE SelfAssessmentId = @assessmentId AND (@previousStatus IS NULL OR WorkingGroupTaskStatus = @previousStatus)",
               new { assessmentId, taskStatus, previousStatus }
           );
            if (numberOfAffectedRows < 1)
            {
                logger.LogWarning(
                    "Not updating WorkingGroupTaskStatus as db update failed. " +
                    $"assessmentId: {assessmentId}, taskStatus: {taskStatus}"
                );
                return false;
            }
            return true;
        }

        public IEnumerable<Competency> GetCompetenciesForCompetencyAssessment(int competencyAssessmentId)
        {
            return connection.Query<Competency>(
               @"SELECT sas.ID AS StructureId, sas.CompetencyID, f.ID AS FrameworkId, f.FrameworkName, cg.ID AS GroupId, cg.Name AS GroupName, c.Name AS CompetencyName, c.Description AS CompetencyDescription, sas.Optional, sas.GroupOptionalCompetencies
             FROM   SelfAssessmentStructure AS sas INNER JOIN
                         Competencies AS c ON sas.CompetencyID = c.ID LEFT JOIN
                         CompetencyGroups AS cg ON sas.CompetencyGroupID = cg.ID
             CROSS APPLY (
                 SELECT TOP 1 f.ID, f.FrameworkName
                 FROM FrameworkCompetencies AS fc
                 LEFT JOIN FrameworkCompetencyGroups AS fcg ON fc.FrameworkCompetencyGroupID = fcg.ID
                 INNER JOIN Frameworks AS f ON fc.FrameworkID = f.ID
                 INNER JOIN SelfAssessmentFrameworks AS saf ON f.ID = saf.FrameworkId
                     AND sas.SelfAssessmentID = saf.SelfAssessmentId
                 WHERE fc.CompetencyID = c.ID
                     AND ((sas.CompetencyGroupID = fcg.CompetencyGroupID)
                         OR (sas.CompetencyGroupID IS NULL AND fc.FrameworkCompetencyGroupID IS NULL))
                 ORDER BY saf.IsPrimary DESC, f.ID
             ) AS f
             WHERE (sas.SelfAssessmentID = @competencyAssessmentId)
             AND EXISTS (SELECT 1 FROM CompetencyAssessmentQuestions caq WHERE caq.CompetencyID = c.ID)
             ORDER BY sas.Ordering", new { competencyAssessmentId }
           );
        }

        public IEnumerable<LinkedFramework> GetLinkedFrameworksForCompetencyAssessment(int competencyAssessmentId)
        {
            return connection.Query<LinkedFramework>(
                @"SELECT f.ID,
            FrameworkName,
            f.OwnerAdminID,
            f.BrandID,
            f.CategoryID,
            f.TopicID,
            f.CreatedDate,
            f.PublishStatusID,
            f.UpdatedByAdminID,
            saf.IsPrimary
                    FROM   SelfAssessmentFrameworks saf INNER JOIN
                                Frameworks AS f ON saf.FrameworkId = f.ID
                    WHERE (saf.SelfAssessmentId = @competencyAssessmentId) AND (saf.RemovedDate IS NULL)
                    ORDER BY saf.ID", new { competencyAssessmentId }
            );
        }

        public int[] GetLinkedFrameworkCompetencyIds(int competencyAssessmentId, int frameworkId)
        {
            return [.. connection.Query<int>(
              @"SELECT fc.ID
                    FROM SelfAssessmentStructure AS sas
                    INNER JOIN FrameworkCompetencies AS fc ON sas.CompetencyID = fc.CompetencyID
                    LEFT JOIN FrameworkCompetencyGroups AS fcg ON fc.FrameworkCompetencyGroupID = fcg.ID
                    WHERE sas.SelfAssessmentID = @competencyAssessmentId
                    AND fc.FrameworkID = @frameworkId
                    AND (sas.CompetencyGroupID = fcg.CompetencyGroupID OR (sas.CompetencyGroupID IS NULL AND fcg.CompetencyGroupID IS NULL))
                    AND EXISTS (SELECT 1 FROM CompetencyAssessmentQuestions caq WHERE caq.CompetencyID = sas.CompetencyID)
                    ORDER BY fc.Ordering",
              new { competencyAssessmentId,  frameworkId}
          )];
        }

        public bool InsertCompetenciesIntoAssessmentFromFramework(int[] selectedFrameworkCompetencyIds, int frameworkId, int competencyAssessmentId)
        {

            var currentMaxOrdering = connection.ExecuteScalar<int>(
                @"SELECT ISNULL(MAX(Ordering), 0) FROM SelfAssessmentStructure WHERE SelfAssessmentID = @competencyAssessmentId",
                new { competencyAssessmentId }
            );
            var numberOfAffectedRows = connection.Execute(
               @"INSERT INTO SelfAssessmentStructure (SelfAssessmentID, CompetencyID, Ordering, CompetencyGroupID)
                    SELECT
                        @competencyAssessmentId,
                        FC.CompetencyID,
                        ROW_NUMBER() OVER (ORDER BY FCG.Ordering, FC.Ordering) + @currentMaxOrdering,
                        FCG.CompetencyGroupID
                    FROM FrameworkCompetencies AS FC
                    LEFT JOIN FrameworkCompetencyGroups AS FCG ON FC.FrameworkCompetencyGroupID = FCG.ID
                    WHERE FC.FrameworkID = @frameworkId
                    AND FC.ID IN @selectedFrameworkCompetencyIds AND NOT EXISTS
                        (
                            SELECT 1
                            FROM SelfAssessmentStructure AS SAS
                            WHERE SAS.SelfAssessmentID = @competencyAssessmentId
                              AND SAS.CompetencyID = FC.CompetencyID
                              AND SAS.CompetencyGroupID = FCG.CompetencyGroupID
                        )",
               new { selectedFrameworkCompetencyIds, frameworkId, competencyAssessmentId, currentMaxOrdering }
           );
            if (numberOfAffectedRows < 1)
            {
                logger.LogWarning(
                    "Not inserting competencies into assessment as db update failed. " +
                    $"assessmentId: {competencyAssessmentId}, frameworkId: {frameworkId}, selectedFrameworkCompetencyIds: {selectedFrameworkCompetencyIds}"
                );
                return false;
            }
            return true;
        }
        public bool RemoveCompetencyFromAssessment(int competencyAssessmentId, int competencyId)
        {
            var numberOfAffectedRows = connection.Execute(
                @"DELETE FROM SelfAssessmentStructure
                    WHERE SelfAssessmentID = @competencyAssessmentId AND CompetencyID = @competencyId",
                new { competencyAssessmentId, competencyId }
            );
            if (numberOfAffectedRows < 1)
            {
                logger.LogWarning(
                    "Not removing competency from assessment as db update failed. " +
                    $"assessmentId: {competencyAssessmentId}, competencyId: {competencyId}"
                );
                return false;
            }
            return true;
        }

        public bool RemoveCompetencyGroupFromAssessment(int competencyAssessmentId, int competencyGroupId)
        {
            var numberOfAffectedRows = connection.Execute(
                @"DELETE FROM SelfAssessmentStructure
                    WHERE SelfAssessmentID = @competencyAssessmentId AND CompetencyGroupId = @competencyGroupId",
                new { competencyAssessmentId, competencyGroupId }
            );
            if (numberOfAffectedRows < 1)
            {
                logger.LogWarning(
                    "Not removing competency from assessment as db update failed. " +
                    $"assessmentId: {competencyAssessmentId}, competencyGroupId: {competencyGroupId}"
                );
                return false;
            }
            return true;
        }

        public void MoveCompetencyInSelfAssessment(int competencyAssessmentId, int competencyId, string direction)
        {
            connection.Execute(
                "usp_MoveCompetencyInSelfAssessment",
                    new { SelfAssessmentID = competencyAssessmentId, CompetencyID = competencyId, Direction = direction },
                    commandType: CommandType.StoredProcedure
                );

        }

        public void MoveCompetencyGroupInSelfAssessment(int competencyAssessmentId, int groupId, string direction)
        {
            connection.Execute(
                "usp_MoveCompetencyGroupInSelfAssessment",
                    new { SelfAssessmentID = competencyAssessmentId, GroupID = groupId, Direction = direction },
                    commandType: CommandType.StoredProcedure
                );
        }

        public bool UpdateCompetencyAssessmentFeaturesTaskStatus(int id, bool descriptionStatus, bool providerandCategoryStatus, bool vocabularyStatus,
            bool workingGroupStatus, bool AllframeworkCompetenciesStatus)
        {
            var numberOfAffectedRows = connection.Execute(
               @"IF EXISTS (SELECT 1 FROM SelfAssessmentTaskStatus WHERE SelfAssessmentId = @id)
                    BEGIN
                        UPDATE SelfAssessmentTaskStatus
                        SET IntroductoryTextTaskStatus =
                            CASE WHEN @descriptionStatus = 1 AND (IntroductoryTextTaskStatus IS NULL OR IntroductoryTextTaskStatus <> 1)
                            THEN 0 ELSE IntroductoryTextTaskStatus END,
                        BrandingTaskStatus =
                            CASE WHEN @providerandCategoryStatus = 1 AND (BrandingTaskStatus IS NULL OR BrandingTaskStatus <> 1)
                            THEN 0 ELSE BrandingTaskStatus END,
                        VocabularyTaskStatus =
                            CASE WHEN @vocabularyStatus = 1 AND (VocabularyTaskStatus IS NULL OR VocabularyTaskStatus <> 1)
                            THEN 0 ELSE VocabularyTaskStatus END,
                        WorkingGroupTaskStatus =
                            CASE WHEN @workingGroupStatus = 1 AND (WorkingGroupTaskStatus IS NULL OR WorkingGroupTaskStatus <> 1)
                            THEN 0 ELSE WorkingGroupTaskStatus END,
                        FrameworkLinksTaskStatus =
                            CASE WHEN @AllframeworkCompetenciesStatus = 1 AND (FrameworkLinksTaskStatus IS NULL OR FrameworkLinksTaskStatus <> 1)
                            THEN 0 ELSE FrameworkLinksTaskStatus END,
                        SelectCompetenciesTaskStatus =
                            CASE WHEN @AllframeworkCompetenciesStatus = 1 AND (SelectCompetenciesTaskStatus IS NULL OR SelectCompetenciesTaskStatus <> 1)
                            THEN 0 ELSE SelectCompetenciesTaskStatus END
                        WHERE SelfAssessmentId = @id;
                    END
                ELSE
                    BEGIN
                        INSERT INTO SelfAssessmentTaskStatus
                            (SelfAssessmentId, IntroductoryTextTaskStatus, BrandingTaskStatus, VocabularyTaskStatus, WorkingGroupTaskStatus,
                            FrameworkLinksTaskStatus,SelectCompetenciesTaskStatus)
                        VALUES
                        (
                            @id,
                            CASE WHEN @descriptionStatus = 1 THEN 0 ELSE NULL END,
                            CASE WHEN @providerandCategoryStatus = 1 THEN 0 ELSE NULL END,
                            CASE WHEN @vocabularyStatus = 1 THEN 0 ELSE NULL END,
                            CASE WHEN @workingGroupStatus = 1 THEN 0 ELSE NULL END,
                            CASE WHEN @AllframeworkCompetenciesStatus = 1 THEN 0 ELSE NULL END,
                            CASE WHEN @AllframeworkCompetenciesStatus = 1 THEN 0 ELSE NULL END
                        );
                    END",
               new { id, descriptionStatus, providerandCategoryStatus, vocabularyStatus, workingGroupStatus, AllframeworkCompetenciesStatus }
           );
            if (numberOfAffectedRows < 1)
            {
                logger.LogWarning(
                    "Not updating SelfAssessmentTaskStatus as db update failed. " +
                    $"SelfAssessmentId: {id}, IntroductoryTextTaskStatus: {descriptionStatus}, BrandingTaskStatus: {providerandCategoryStatus}, " +
                    $"VocabularyTaskStatus: {vocabularyStatus}, WorkingGroupTaskStatus: {workingGroupStatus}, FrameworkLinksTaskStatus: {AllframeworkCompetenciesStatus}"
                );
                return false;
            }
            return true;
        }

        public CompetencyAssessmentFeatures? GetCompetencyAssessmentFeaturesTaskStatus(int competencyAssessmentId)
        {
            return connection.QueryFirstOrDefault<CompetencyAssessmentFeatures>(
               @"SELECT s.ID, s.Name AS CompetencyAssessmentName, sts.IntroductoryTextTaskStatus AS DescriptionStatus, sts.BrandingTaskStatus AS ProviderandCategoryStatus,
	           sts.VocabularyTaskStatus AS VocabularyStatus, sts.WorkingGroupTaskStatus AS WorkingGroupStatus, sts.FrameworkLinksTaskStatus AS AllframeworkCompetenciesStatus
	           FROM  SelfAssessments s INNER JOIN 
	           SelfAssessmentTaskStatus sts ON s.ID = sts.SelfAssessmentId 
	          WHERE s.ID = @competencyAssessmentId",
               new { competencyAssessmentId }
           );

        }

        public void UpdateSelfAssessmentFromFramework(int selfAssessmentId, int? frameworkId)
        {

            var numberOfAffectedRows = connection.Execute(
                @"UPDATE s
                    SET
                    [Description] = CASE 
                    WHEN sts.IntroductoryTextTaskStatus IS NULL THEN NULL
                    ELSE COALESCE(F.[Description], 'No description provided')
                    END,
                    BrandID = CASE 
                    WHEN sts.BrandingTaskStatus IS NULL THEN s.BrandID
                    ELSE F.BrandID
                    END,
                    CategoryID = CASE 
                    WHEN sts.BrandingTaskStatus IS NULL THEN s.CategoryID
                    ELSE F.CategoryID
                    END,
                    Vocabulary = CASE 
                    WHEN sts.VocabularyTaskStatus IS NULL THEN NULL
                    ELSE F.FrameworkConfig
                    END
                    FROM SelfAssessments s
                    INNER JOIN Frameworks F ON F.ID = @frameworkId
                    INNER JOIN SelfAssessmentTaskStatus sts ON s.ID = sts.SelfAssessmentId
                    WHERE s.ID = @selfAssessmentId;",
                new { selfAssessmentId, frameworkId }
            );
        }
        public bool InsertSelfAssessmentGroupedCompetencies(int selfAssessmentId, int? frameworkId)
        {

            var numberOfAffectedRows = connection.Execute(
            @"INSERT INTO SelfAssessmentStructure (SelfAssessmentID, CompetencyID, Ordering, CompetencyGroupID)
                SELECT s.ID, FC.CompetencyID, ROW_NUMBER() OVER( ORDER BY FCG.Ordering, FC.Ordering ), FCG.CompetencyGroupID
                 FROM FrameworkCompetencies AS FC 
                INNER JOIN FrameworkCompetencyGroups AS FCG ON FC.FrameworkCompetencyGroupID = FCG.ID INNER JOIN
				SelfAssessments s ON s.id = @selfAssessmentId
                WHERE FC.FrameworkID = @frameworkId
                AND FC.CompetencyID NOT IN (SELECT CompetencyID FROM SelfAssessmentStructure WHERE SelfAssessmentID = @selfAssessmentId)"
        ,
            new { selfAssessmentId, frameworkId }
        );
            if (numberOfAffectedRows < 1)
            {
                logger.LogWarning(
                "Not inserting SelfAssessmentStructure record as db insert failed. " +
                    $"selfAssessmentId: {selfAssessmentId}, frameworkId: {frameworkId}"
                );
                return false;
            }

            return true;
        }
        public bool InsertSelfAssessmentUngroupedCompetencies(int selfAssessmentId, int? frameworkId)
        {

            var numberOfAffectedRows = connection.Execute(
            @"INSERT INTO SelfAssessmentStructure (SelfAssessmentID, CompetencyID, Ordering)
            SELECT s.ID, FC.CompetencyID,  FC.Ordering 
            FROM FrameworkCompetencies AS fc               
            INNER JOIN SelfAssessments s ON s.id = @selfAssessmentId      
            WHERE fc.FrameworkID = @frameworkId            
            AND fc.FrameworkCompetencyGroupID IS NULL
            AND FC.CompetencyID NOT IN (SELECT CompetencyID FROM SelfAssessmentStructure WHERE SelfAssessmentID = @selfAssessmentId)"
        ,
            new { selfAssessmentId, frameworkId }
        );
            if (numberOfAffectedRows < 1)
            {
                logger.LogWarning(
                "Not inserting SelfAssessmentStructure record as db insert failed. " +
                    $"selfAssessmentId: {selfAssessmentId}, frameworkId: {frameworkId}"
                );
                return false;
            }

            return true;
        }

        public bool UpdatePrimaryFrameworkCompetencies(int assessmentId, int frameworkId)
        {
            connection.EnsureOpen();
            using (var transaction = connection.BeginTransaction())
            {
                var numberOfAffectedRows = connection.Execute(
                    @"UPDATE SelfAssessmentFrameworks 
                  SET IsPrimary = 0  
                  WHERE (SelfAssessmentId = @assessmentId) 
                    AND (RemovedDate IS NULL)",
                    new { assessmentId },
                    transaction: transaction
                );

                var numberOfAffectedRow = connection.Execute(
                    @"UPDATE SelfAssessmentFrameworks 
                  SET IsPrimary = 1  
                  WHERE (SelfAssessmentId = @assessmentId) 
                    AND (FrameworkId = @frameworkId) 
                    AND (RemovedDate IS NULL)",
                    new { assessmentId, frameworkId },
                    transaction: transaction
                );

                if ((numberOfAffectedRow < 1) || (numberOfAffectedRows < 1))
                {
                    logger.LogWarning(
                        "Not updating SelfAssessmentFrameworks as db update failed. " +
                        $"assessmentId: {assessmentId}, frameworkId: {frameworkId}"
                    );
                    transaction.Rollback();
                    return false;
                }

                transaction.Commit();
                return true;
            }
        }
        public int? GetSelfAssessmentStructure(int competencyAssessmentId)
        {
            return connection.QueryFirstOrDefault<int>(
               @"SELECT 1 from dbo.SelfAssessmentStructure where selfassessmentid  = @competencyAssessmentId",
               new { competencyAssessmentId }
               );
        }
        public IEnumerable<CompetencyAssessmentCollaboratorDetail> GetCollaboratorsForCompetencyAssessmentId(int competencyAssessmentId)
        {
            return connection.Query<CompetencyAssessmentCollaboratorDetail>(
                @"SELECT
                        0 AS ID,
                        sa.ID AS SelfAssessmentID,
                        au.AdminID AS AdminID,
                        1 AS CanModify,
                        au.Email AS UserEmail,
                        au.Active AS UserActive,
                        'Owner' AS CompetencyAssessmentRole,
						0 AS SelfAssessmentReviewID,
						0 AS SignOffRequired,
                        NULL AS ReviewRequested,
                        NULL AS ReviewComplete,
                        ct.CentreName
                    FROM SelfAssessments AS sa
                    INNER JOIN AdminUsers AS au ON sa.CreatedByAdminID = au.AdminID
                    LEFT OUTER JOIN Centres AS ct ON ct.CentreID = au.CentreID
                    WHERE (sa.ID = @competencyAssessmentId)
                    UNION ALL
                    SELECT
                        sc.ID,
                        sc.SelfAssessmentID,
                        sc.AdminID,
                        CanModify,
                        UserEmail,
                        au.Active AS UserActive,
                        CASE WHEN CanModify = 1 THEN 'Contributor' ELSE 'Reviewer' END AS CompetencyAssessmentRole,
                        sr.ID AS SelfAssessmentReviewID,
					   sr.SignOffRequired,
                       sr.ReviewRequested,
                       sr.ReviewComplete,
                       ct.CentreName
                    FROM SelfAssessmentCollaborators sc
                    INNER JOIN AdminUsers AS au ON sc.AdminID = au.AdminID
                        AND sc.IsDeleted = 0
                      LEFT OUTER JOIN Centres AS ct ON ct.CentreID = au.CentreID
                      LEFT OUTER JOIN SelfAssessmentReviews sr ON sr.SelfAssessmentCollaboratorID = sc.ID AND sr.Archived IS NULL
                    WHERE (sc.SelfAssessmentID = @competencyAssessmentId)",
                new { competencyAssessmentId }
            );
        }
        public int AddCollaboratorToCompetencyAssessment(int competencyAssessmentId, string? userEmail, bool canModify, int? selectedAdminId)
        {
            userEmail = userEmail?.Trim();
            if (string.IsNullOrEmpty(userEmail))
            {
                logger.LogWarning(
                    $"Not adding collaborator to competency assessment as it failed server side valiidation. competencyAssessmentId: {competencyAssessmentId}, userEmail: {userEmail}, canModify:{canModify}"
                );
                return CollaboratorResultCodes.EmailMissing;
            }

            var existingId = connection.QuerySingle<int>(
                @"SELECT COALESCE
                     ((SELECT ID
                      FROM    SelfAssessmentCollaborators
                      WHERE (SelfAssessmentID = @competencyAssessmentId) AND (UserEmail = @userEmail) AND (IsDeleted=0)), 0) AS ID",
                new { competencyAssessmentId, userEmail }
            );
            if (existingId > 0)
            {
                return CollaboratorResultCodes.AlreadyCollaborator;
            }

            var ownerEmail = (string?)connection.ExecuteScalar(@"SELECT AU.Email FROM SelfAssessments SA
                            INNER JOIN AdminUsers AU ON AU.AdminID = SA.CreatedByAdminID
                            WHERE SA.ID = @competencyAssessmentId", new { competencyAssessmentId });
            if (string.Equals(ownerEmail, userEmail, StringComparison.OrdinalIgnoreCase))
            {
                return CollaboratorResultCodes.IsOwner;
            }

            // Resolve the admin account last, so that the user is only asked to choose
            // between accounts once every other validation has passed.
            var adminId = AdminAccountResolver.ResolveActiveAdminId(connection, userEmail, selectedAdminId);
            if (adminId < 0)
            {
                return adminId;
            }

            var numberOfAffectedRows = connection.Execute(
                @"INSERT INTO SelfAssessmentCollaborators (SelfAssessmentID, AdminID, UserEmail, CanModify)
                    VALUES (@competencyAssessmentId, @adminId, @userEmail, @canModify)",
                new { competencyAssessmentId, adminId, userEmail, canModify }
            );
            if (numberOfAffectedRows < 1)
            {
                logger.LogWarning(
                    $"Not inserting self assessment collaborator as db insert failed. AdminId: {adminId}, userEmail: {userEmail}, competencyAssessmentId: {competencyAssessmentId}, canModify: {canModify}"
                );
                return CollaboratorResultCodes.InsertFailed;
            }

            if (adminId > 0)
            {
                connection.Execute(
                    @"UPDATE AdminUsers SET IsWorkforceContributor = 1 WHERE AdminId = @adminId AND IsWorkforceContributor = 0",
                    new { adminId }
                );
            }

            existingId = connection.QuerySingle<int>(
                @"SELECT COALESCE
                     ((SELECT ID
                      FROM    SelfAssessmentCollaborators
                      WHERE (SelfAssessmentID = @competencyAssessmentId) AND (UserEmail = @userEmail) AND (IsDeleted=0)), 0) AS AdminID",
                new { competencyAssessmentId, adminId, userEmail }
            );
            return existingId;
        }

        public void RemoveCollaboratorFromCompetencyAssessment(int competencyAssessmentId, int id)
        {
            var adminId = (int?)connection.ExecuteScalar(
                @"SELECT AdminID FROM SelfAssessmentCollaborators WHERE  (SelfAssessmentID = @competencyAssessmentId) AND (ID = @id)",
                new { competencyAssessmentId, id }
            );
            connection.Execute(
                @"UPDATE SelfAssessmentCollaborators SET IsDeleted=1 WHERE (SelfAssessmentID = @competencyAssessmentId) AND (ID = @id);
                    UPDATE AdminUsers SET IsWorkforceContributor = 0 WHERE AdminID = @adminId AND
                        NOT EXISTS (SELECT 1 FROM SelfAssessmentCollaborators WHERE AdminID = @adminId AND IsDeleted = 0);",
                new { competencyAssessmentId, id, adminId }
            );
        }
        public CompetencyAssessmentCollaboratorNotification? GetCollaboratorNotification(int id, int invitedByAdminId)
        {
            return connection.Query<CompetencyAssessmentCollaboratorNotification>(
                @"SELECT
                    sc.SelfAssessmentID,
                    sc.AdminID,
                    sc.CanModify,
                    sc.UserEmail,
                    au.Active AS UserActive,
                    CASE WHEN sc.CanModify = 1 THEN 'Contributor' ELSE 'Reviewer' END AS CompetencyAssessmentRole,
                    sa.[Name] AS CompetencyAssessmentName,
                    auInvitedBy.Forename + ' ' + auInvitedBy.Surname + (CASE WHEN auInvitedBy.Active = 1 THEN '' ELSE ' (Inactive)' END) AS InvitedByName,
                    auInvitedBy.Email AS InvitedByEmail,
                    sr.ID AS SelfAssessmentReviewID
                FROM SelfAssessmentCollaborators AS sc
                    INNER JOIN SelfAssessments AS sa ON sc.SelfAssessmentID = sa.ID
                    INNER JOIN AdminUsers AS au ON sc.AdminID = au.AdminID
                    LEFT JOIN SelfAssessmentReviews AS sr 
                        ON sr.SelfAssessmentID = sa.ID AND sr.SelfAssessmentCollaboratorID = sc.ID
                        AND sr.ReviewComplete IS NULL AND sr.Archived IS NULL
                    LEFT JOIN AdminUsers AS auInvitedBy ON auInvitedBy.AdminID = @invitedByAdminId
                WHERE sc.ID = @id AND sc.IsDeleted = 0",
                new { invitedByAdminId, id }).FirstOrDefault();
        }

        public bool HasCompetencyWithSignpostedLearning(int competencyAssessmentId)
        {
            var hasSignpostedLearning = connection.QueryFirstOrDefault<int?>(
                @"SELECT TOP(1) 1 FROM SelfAssessmentStructure sas INNER JOIN 
		        CompetencyLearningResources clr ON sas.CompetencyID = clr.CompetencyID AND
		        clr.RemovedDate IS NULL
	        WHERE sas.SelfAssessmentID = @competencyAssessmentId",
                new { competencyAssessmentId });

            return hasSignpostedLearning.HasValue;
        }

        public bool UpdateCompetencyAssessmentOptions(
            bool includeLearnerDeclarationPrompt,
            bool includesSignposting,
            bool linearNavigation,
            bool useDescriptionExpanders,
            string? questionLabelText,
            string? reviewerCommentsLabelText,
            int competencyAssessmentId, int adminId)
        {
            if ((adminId < 1) | (competencyAssessmentId < 1))
            {
                logger.LogWarning(
                    $"Not updating role profile name as it failed server side validation. AdminId: {adminId}, competencyAssessmentId: {competencyAssessmentId}"
                );
                return false;
            }

            var numberOfAffectedRows = connection.Execute(
                @"UPDATE SelfAssessments SET IncludeLearnerDeclarationPrompt = @includeLearnerDeclarationPrompt,
                    IncludesSignposting = @includesSignposting,
                    LinearNavigation = @linearNavigation,
                    UseDescriptionExpanders = @useDescriptionExpanders,
                    QuestionLabel = @questionLabelText,
                    ReviewerCommentsLabel = @reviewerCommentsLabelText,
                    UpdatedByAdminID = @adminId
                    WHERE ID = @competencyAssessmentId ",
                new
                {
                    includeLearnerDeclarationPrompt,
                    includesSignposting,
                    linearNavigation,
                    useDescriptionExpanders,
                    questionLabelText,
                    reviewerCommentsLabelText,
                    adminId,
                    competencyAssessmentId
                }
            );
            if (numberOfAffectedRows < 1)
            {
                logger.LogWarning(
                    "Not updating options/labels as db update failed. " +
                    $"admin id: {adminId}, competencyAssessmentId: {competencyAssessmentId}"
                );
                return false;
            }

            return true;
        }

        public bool UpdateCompetencyAssessmentOptionsTaskStatus(int assessmentId, bool taskStatus)
        {
            var numberOfAffectedRows = connection.Execute(
               @"UPDATE SelfAssessmentTaskStatus SET SelfAssessmentOptionsTaskStatus = @taskStatus
                    WHERE SelfAssessmentId = @assessmentId",
               new { assessmentId, taskStatus }
           );
            if (numberOfAffectedRows < 1)
            {
                logger.LogWarning(
                    "Not updating SelfAssessmentOptionsTaskStatus as db update failed. " +
                    $"assessmentId: {assessmentId}, taskStatus: {taskStatus}"
                );
                return false;
            }
            return true;
        }

        public bool UpdateOptionalCompetenciesInAssessment(int selfAssessmentId, int[] groupIds, int[] selectedStructureIds)
        {
            const string sql = @"UPDATE sas
                                 SET 
                                    Optional =
                                        CASE 
                                            WHEN sas.CompetencyGroupID IN @GroupIds THEN 1
                                            WHEN sas.ID IN @SelectedIds THEN 1
                                            ELSE 0
                                        END,
                                    GroupOptionalCompetencies =
                                        CASE 
                                            WHEN sas.CompetencyGroupID IN @GroupIds THEN 1
                                            ELSE 0
                                        END
                                 FROM SelfAssessmentStructure sas
                                    WHERE sas.SelfAssessmentID = @SelfAssessmentId;";

            var safeGroupIds = (groupIds != null && groupIds.Length > 0)
                ? groupIds
                : [-1];

            var safeSelectedIds = (selectedStructureIds != null && selectedStructureIds.Length > 0)
                ? selectedStructureIds
                : [-1];


            var rows = connection.Execute(sql, new
            {
                SelfAssessmentId = selfAssessmentId,
                GroupIds = safeGroupIds,
                SelectedIds = safeSelectedIds
            });

            // Returns true if any rows were updated
            return rows > 0;
        }

        public void UpdateMinimumOptionalCompetencies(int selfAssessmentId, int minimumOptionalCompetecies)
        {
            connection.Execute(
                @"UPDATE SelfAssessments
                    SET 
                    [MinimumOptionalCompetencies] = @minimumOptionalCompetecies
                    WHERE id = @selfAssessmentId;"
            ,
                new { selfAssessmentId, minimumOptionalCompetecies }
            );
        }
        public void UpdateManageOptionalCompetenciesPrompt(int selfAssessmentId, string? manageOptionalCompetenciesPrompt)
        {
            connection.Execute(
                @"UPDATE SelfAssessments
                    SET 
                    [ManageOptionalCompetenciesPrompt] = @manageOptionalCompetenciesPrompt
                    WHERE id = @selfAssessmentId;"
            ,
                new { selfAssessmentId, manageOptionalCompetenciesPrompt }
            );
        }

        public IEnumerable<CompetencyWithAssessmentQuestionRoleRequirements> GetCompetencyWithAssessmentQuestionRoleRequirements(int competencyAssessmentId, int? competencyId, int? assessmentQuestionId)
        {
            return connection.Query<CompetencyWithAssessmentQuestionRoleRequirements>(
                 @"SELECT
    sas.CompetencyGroupID,
    cg.Name AS GroupName,
    sas.CompetencyID,
    c.Name AS Competency,
    c.Description AS CompetencyDescription,
    sas.Optional,
    caq.AssessmentQuestionID,
    aq.Question,
    caq.Required,
    aqit.InputTypeName,
    aql.LevelValue       AS ResponseValue,
    aql.LevelLabel       AS Response,
    caqrr.LevelRAG
FROM SelfAssessmentStructure AS sas
INNER JOIN Competencies AS c
    ON sas.CompetencyID = c.ID
INNER JOIN CompetencyAssessmentQuestions AS caq
    ON c.ID = caq.CompetencyID
INNER JOIN AssessmentQuestions AS aq
    ON caq.AssessmentQuestionID = aq.ID
INNER JOIN AssessmentQuestionInputTypes AS aqit
    ON aq.AssessmentQuestionInputTypeID = aqit.ID
LEFT JOIN CompetencyGroups AS cg
    ON sas.CompetencyGroupID = cg.ID

INNER JOIN AssessmentQuestionLevels AS aql
    ON aql.AssessmentQuestionID = aq.ID

LEFT JOIN CompetencyAssessmentQuestionRoleRequirements AS caqrr
    ON caqrr.AssessmentQuestionID = aq.ID
    AND caqrr.SelfAssessmentID = sas.SelfAssessmentID
    AND caqrr.CompetencyID = sas.CompetencyID
   AND caqrr.LevelValue = aql.LevelValue

WHERE sas.SelfAssessmentID = @competencyAssessmentId
  AND (@competencyId IS NULL OR sas.CompetencyID = @competencyId)
  AND (@assessmentQuestionId IS NULL OR caq.AssessmentQuestionID = @assessmentQuestionId)

ORDER BY
    sas.Ordering,
    caq.Ordering,
    aql.LevelValue;",
                 new { competencyAssessmentId, competencyId, assessmentQuestionId }
             );
        }

        public bool UpdateCompetencyAssessmentRoleRequirementsTaskStatus(int assessmentId, bool taskStatus)
        {
            var numberOfAffectedRows = connection.Execute(
              @"UPDATE SelfAssessmentTaskStatus SET RoleRequirementsTaskStatus = @taskStatus
                    WHERE SelfAssessmentId = @assessmentId",
              new { assessmentId, taskStatus }
          );
            if (numberOfAffectedRows < 1)
            {
                logger.LogWarning(
                    "Not updating RoleRequirementsTaskStatus as db update failed. " +
                    $"assessmentId: {assessmentId}, taskStatus: {taskStatus}"
                );
                return false;
            }
            return true;
        }

        public void UpdateRoleRequirementsFlags(int assessmentId, bool enforceRoleRequirementsForSignOff, bool includeRequirementsFilters)
        {
            connection.Execute(
                 @"UPDATE SelfAssessments
                    SET 
                    [EnforceRoleRequirementsForSignOff] = @enforceRoleRequirementsForSignOff, [IncludeRequirementsFilters] = @includeRequirementsFilters
                    WHERE id = @assessmentId AND (EnforceRoleRequirementsForSignOff <> @enforceRoleRequirementsForSignOff OR IncludeRequirementsFilters <> @includeRequirementsFilters);"
             ,
                 new { assessmentId, enforceRoleRequirementsForSignOff, includeRequirementsFilters }
             );
        }

        public int GetCountOfAsssessmentQuestionInCompetencyAssessment(int competencyAssessmentId, int assessmentQuestionId)
        {
            return connection.QuerySingle<int>(
               @"SELECT COUNT(1) 
                    FROM   SelfAssessmentStructure AS sas INNER JOIN
                                Competencies AS c ON sas.CompetencyID = c.ID INNER JOIN
                                CompetencyAssessmentQuestions AS caq ON c.ID = caq.CompetencyID
                    WHERE (sas.SelfAssessmentID = @competencyAssessmentId) AND (caq.AssessmentQuestionID = @assessmentQuestionId)",
               new { competencyAssessmentId, assessmentQuestionId }
               );
        }

        public int InsertAssessmentQuestionRoleRequirementForSelfAssessment(int assessmentId, int assessmentQuestionId, int levelValue, int? levelRAG)
        {
            var numberOfAffectedRows = connection.Execute(
                             @"INSERT INTO CompetencyAssessmentQuestionRoleRequirements
                                (
                                SelfAssessmentID,
                                CompetencyID,
                                AssessmentQuestionID,
                                LevelValue,
                                LevelRAG
                                )
                                SELECT DISTINCT
                                sas.SelfAssessmentID,
                                sas.CompetencyID,
                                caq.AssessmentQuestionID,
                                @levelValue,
                                @levelRAG
                                FROM SelfAssessmentStructure AS sas
                                INNER JOIN CompetencyAssessmentQuestions AS caq
                                 ON sas.CompetencyID = caq.CompetencyID
                                WHERE
                                sas.SelfAssessmentID = @assessmentId
                                AND caq.AssessmentQuestionID = @assessmentQuestionId
                                AND NOT EXISTS
                                    (
                                SELECT 1
                                FROM CompetencyAssessmentQuestionRoleRequirements existing
                                WHERE existing.SelfAssessmentID = sas.SelfAssessmentID
                                AND existing.CompetencyID = sas.CompetencyID
                                AND existing.AssessmentQuestionID = caq.AssessmentQuestionID
                                AND existing.LevelValue = @levelValue
                                );"
                         ,
                             new { assessmentId, assessmentQuestionId, levelValue, levelRAG }
                         );
            return numberOfAffectedRows;
        }

        public int InsertCompetencyAssessmentQuestionRoleRequirement(int assessmentId, int competencyId, int assessmentQuestionId, int levelValue, int? levelRAG)
        {
            var numberOfAffectedRows = connection.Execute(
                             @"INSERT INTO dbo.CompetencyAssessmentQuestionRoleRequirements
                                   (SelfAssessmentID
                                   ,CompetencyID
                                   ,AssessmentQuestionID
                                   ,LevelValue
                                   ,LevelRAG)
                                 VALUES
                                   (@assessmentId
                                   ,@competencyId
                                   ,@assessmentQuestionId
                                   ,@levelValue
                                   ,@levelRAG);"
                         ,
                             new { assessmentId, competencyId, assessmentQuestionId, levelValue, levelRAG }
                         );
            return numberOfAffectedRows;
        }

        public bool DeleteCompetencyAssessmentQuestionRoleRequirement(int assessmentId, int? competencyId, int assessmentQuestionId, int levelValue)
        {
            var numberOfAffectedRows = connection.Execute(
                             @"DELETE FROM CompetencyAssessmentQuestionRoleRequirements
                                  WHERE SelfAssessmentID = @assessmentId
                                    AND AssessmentQuestionID = @assessmentQuestionId
                                    AND LevelValue = @levelValue
                                    AND (CompetencyID = @competencyId OR @competencyId IS NULL);"
                         ,
                             new { assessmentId, competencyId, assessmentQuestionId, levelValue }
                         );
            return numberOfAffectedRows > 0;
        }
        public void InsertIntoSelfAssessmentCollaboratorsFromFrameworkCollaborators(int selfAssessmentId, int? frameworkId)
        {
            var numberOfAffectedRows = connection.Execute(
                @"INSERT INTO [dbo].[SelfAssessmentCollaborators]
                  (
                    [SelfAssessmentID],
                    [UserEmail],
                    [AdminID],
                    [CanModify],
                    [IsDeleted])
                    SELECT
                    @selfAssessmentID,
                    fc.UserEmail,
                    fc.AdminID,
                    fc.CanModify,
                    fc.IsDeleted
                    FROM FrameworkCollaborators fc
                    INNER JOIN AdminUsers au
                    ON fc.AdminID = au.AdminID
                    WHERE fc.FrameworkID = @frameworkId
                    AND fc.IsDeleted = 0
                    AND NOT EXISTS (SELECT 1 FROM AdminAccounts AS aa JOIN SelfAssessmentCollaborators AS sac ON sac.AdminID = aa.ID 
					    WHERE aa.UserID = au.AdminUserID AND sac.SelfAssessmentID = @selfAssessmentId AND sac.IsDeleted = 0)
	                AND NOT EXISTS (SELECT 1 FROM AdminAccounts AS aa JOIN SelfAssessments AS sa ON sa.CreatedByAdminID = aa.ID 
					    WHERE aa.UserID = au.AdminUserID AND sa.ID = @selfAssessmentId);",
                new { selfAssessmentId, frameworkId }
            );
        }
        public bool UpdateSupervisorRolesTaskStatus(int competencyAssessmentId, bool taskCompleteChecked)
        {
            var numberOfAffectedRows = connection.Execute(
                        @"  UPDATE SelfAssessmentTaskStatus
            SET SupervisorRolesTaskStatus = CASE WHEN @taskCompleteChecked = 1 THEN 1 ELSE 0 END
            WHERE SelfAssessmentId = @competencyAssessmentId",
                        new { competencyAssessmentId, taskCompleteChecked = taskCompleteChecked ? 1 : 0 }
                    );
            if (numberOfAffectedRows < 1)
            {
                logger.LogWarning(
                    "Not updating SupervisorRolesTaskStatus as db update failed. " +
                    $"competencyAssessmentId: {competencyAssessmentId}, taskCompleteChecked: {taskCompleteChecked}"
                );
                return false;
            }
            return true;
        }
        public bool UpdateSelfAssessments(int competencyAssessmentId,
            int? signoff,
            int? confirm,
            int? supervisorDeclarationValue,
            string? supervisorCustomText,
            int? leanerDeclarationValue,
            string? leanerCustomText
           )
        {
            var sqlQuery = @"
            IF @signoff = 0 
            BEGIN
                UPDATE SelfAssessments SET SupervisorSelfAssessmentReview = 0,
                    SupervisorResultsReview = 0,
                    SignOffSupervisorStatement =  NULL,
                    SignOffRequestorStatement = NULL
                WHERE ID = @competencyAssessmentId;
            END
            ELSE
            BEGIN
                UPDATE SelfAssessments
                SET SupervisorSelfAssessmentReview = 1,
                    SupervisorResultsReview = @confirm,
                    SignOffSupervisorStatement = CASE WHEN @supervisorDeclarationValue = 0 THEN NULL ELSE @supervisorCustomText END,
                    SignOffRequestorStatement = CASE WHEN @leanerDeclarationValue = 0 THEN NULL ELSE @leanerCustomText END
                WHERE ID = @competencyAssessmentId;
            END
        ";
            var affectedRows = connection.Execute(
            sqlQuery,
            new
            {
                competencyAssessmentId,
                signoff,
                confirm,
                supervisorDeclarationValue,
                supervisorCustomText,
                leanerDeclarationValue,
                leanerCustomText
            }
             );

            if ((affectedRows < 1))
            {
                logger.LogWarning(
                    "Not updating SelfAssessments  as db update failed. " +
                    $"competencyAssessmentId: {competencyAssessmentId}, signoff: {signoff}" +
                    $"confirm: {confirm}, supervisorDeclarationValue: {supervisorDeclarationValue} " +
                    $"supervisorCustomText: {supervisorCustomText}, leanerDeclarationValue: {leanerDeclarationValue}, leanerCustomText: {leanerCustomText} "
                    );
                return false;
            }
            return true;
        }
        public void UpdateCompetencyAssessmentPublishStatus(int competencyAssessmentId, int status, int adminId)
        {
            connection.Execute(
                 @"UPDATE SelfAssessments
                    SET 
                    [PublishStatusID] = @status,
                    UpdatedByAdminID = @adminId
                    WHERE id = @competencyAssessmentId;"
             ,
                 new { competencyAssessmentId, status, adminId }
             );
        }
        public void UpdateCompetencyAssessmentPublish(int competencyAssessmentId, int status, int adminId, bool national, bool pub)
        {
            connection.Execute(
                 @"UPDATE SelfAssessments
                    SET 
                    [PublishStatusID] = @status,
                    UpdatedByAdminID = @adminId,
					[National]  = @national,
					[Public] = @pub
                    WHERE id = @competencyAssessmentId;"
             ,
                 new { competencyAssessmentId, status, adminId, national, pub }
             );
        }
        public void InsertSelfAssessmentReview(int competencyAssessmentId, int selfAssessmentCollaboratorID, bool required)
        {
            var exists = (int?)connection.ExecuteScalar(
                @"SELECT COUNT(*)
                    FROM SelfAssessmentReviews
                    WHERE SelfAssessmentID = @competencyAssessmentId
                    AND SelfAssessmentCollaboratorID = @selfAssessmentCollaboratorID AND Archived IS NULL",
                new { competencyAssessmentId, selfAssessmentCollaboratorID }
            );
            if (exists != 0)
            {
                connection.Query(
                    @"UPDATE SelfAssessmentReviews
                    SET Archived = GETUTCDATE()
                    WHERE SelfAssessmentID = @competencyAssessmentId AND SelfAssessmentCollaboratorID = @selfAssessmentCollaboratorID",
                    new { competencyAssessmentId, selfAssessmentCollaboratorID, required }
                );
            }

            connection.Query(
                @"INSERT INTO SelfAssessmentReviews
                    (SelfAssessmentID, SelfAssessmentCollaboratorID, SignOffRequired)
                    VALUES
                    (@competencyAssessmentId, @selfAssessmentCollaboratorID, @required)",
                new { competencyAssessmentId, selfAssessmentCollaboratorID, required }
            );

        }
        public IEnumerable<SelfAssessmentReview> GetCompetencySelfAssessmentReviews(int competencyAssessmentId)
        {
            return connection.Query<SelfAssessmentReview>(
                @"SELECT SR.ID, SR.SelfAssessmentID, SR.SelfAssessmentCollaboratorID, SC.UserEmail,
					CAST(CASE WHEN SC.AdminID IS NULL THEN 0 ELSE 1 END AS bit) AS IsRegistered,
					SR.ReviewRequested, SR.ReviewComplete, SR.SignedOff, SR.SelfAssessmentCommentID, SC1.Comments AS Comment, SR.SignOffRequired
                    FROM   SelfAssessmentReviews AS SR INNER JOIN
                         SelfAssessmentCollaborators AS SC ON SR.SelfAssessmentCollaboratorID = SC.ID LEFT OUTER JOIN
                         SelfAssessmentComments AS SC1 ON SR.SelfAssessmentCommentID = SC1.ID
                    WHERE SR.SelfAssessmentID = @competencyAssessmentId AND SR.Archived IS NULL  AND (SC.IsDeleted = 0)",
                new { competencyAssessmentId }
            );
        }

        public SelfAssessmentReview? GetCompetencySelfAssessmentReviewById(int competencyAssessmentId, int selfAssessmentReviewId)
        {
            return connection.Query<SelfAssessmentReview?>(
                @"SELECT SR.ID, SR.SelfAssessmentID, SR.SelfAssessmentCollaboratorID, SC.UserEmail,
					CAST(CASE WHEN SC.AdminID IS NULL THEN 0 ELSE 1 END AS bit) AS IsRegistered,
					SR.ReviewRequested, SR.ReviewComplete, SR.SignedOff, SR.SelfAssessmentCommentID, SC1.Comments AS Comment, SR.SignOffRequired
                    FROM   SelfAssessmentReviews AS SR INNER JOIN
                         SelfAssessmentCollaborators AS SC ON SR.SelfAssessmentCollaboratorID = SC.ID LEFT OUTER JOIN
                         SelfAssessmentComments AS SC1 ON SR.SelfAssessmentCommentID = SC1.ID
                    WHERE SR.SelfAssessmentID = @competencyAssessmentId AND SR.ID = @selfAssessmentReviewId AND SR.Archived IS NULL  AND (SC.IsDeleted = 0)",
                new { competencyAssessmentId, selfAssessmentReviewId }
            ).FirstOrDefault();
        }
        public void ArchiveSelfAssessmentReviewRequest(int reviewId)
        {
            var numberOfAffectedRows = connection.Execute(
                @"UPDATE SelfAssessmentReviews
                    SET Archived = GETUTCDATE()
                    WHERE ID = @reviewId",
                new { reviewId }
            );
            if (numberOfAffectedRows < 1)
            {
                logger.LogWarning(
                    "Not archiving framework review as db update failed. " +
                    $"reviewId: {reviewId}."
                );
            }
        }
        public void UpdateSelfAssessmentReview(int selfAssessmentID, int reviewId, bool signedOff, int? commentId)
        {
            var numberOfAffectedRows = connection.Execute(
                @"UPDATE SelfAssessmentReviews
                    SET ReviewComplete = GETUTCDATE(), SelfAssessmentCommentID = @commentId, SignedOff = @signedOff
                    WHERE ID = @reviewId AND SelfAssessmentID = @selfAssessmentID",
                new { reviewId, commentId, signedOff, selfAssessmentID }
            );
            if (numberOfAffectedRows < 1)
            {
                logger.LogWarning(
                    "Not submitting selfAssessment review as db update failed. " +
                    $"commentId: {commentId}, frameworkId: {selfAssessmentID}, reviewId: {reviewId}, signedOff: {signedOff} ."
                );
            }
        }
        public int InsertComment(int selfAssessmentID, int adminId, string comment, int? replyToCommentId)
        {
            if ((selfAssessmentID < 1) | (adminId < 1) | (comment == null))
            {
                logger.LogWarning(
                    $"Not inserting selfAssessment comment as it failed server side validation. AdminId: {adminId}, selfAssessmentID: {selfAssessmentID}, comment: {comment}"
                );
            }

            var commentId = connection.ExecuteScalar<int>(
                @"INSERT INTO SelfAssessmentComments
                     (AdminID
           ,ReplyToSelfAssessmentCommentID
           ,Comments
           ,SelfAssessmentID)
                      VALUES (@adminId, @replyToCommentId, @comment, @selfAssessmentID);
                      SELECT CAST(SCOPE_IDENTITY() as int)",
                new { adminId, replyToCommentId, comment, selfAssessmentID }
            );
            if (commentId < 1)
            {
                logger.LogWarning(
                    "Not inserting selfAssessment comment as db insert failed. " +
                    $"AdminId: {adminId}, selfAssessmentID: {selfAssessmentID}, comment: {comment}."
                );
            }

            return commentId;
        }
        public SelfAssessmentReviewOutcomeNotification? GetSelfAssessmentReviewNotification(int reviewId)
        {
            return connection.Query<SelfAssessmentReviewOutcomeNotification>(
                @"SELECT
                 sr.ID,
                 sr.SelfAssessmentID,
                 sr.SelfAssessmentCollaboratorID,
                 sc.UserEmail,
                 CAST(CASE WHEN sc.AdminID IS NULL THEN 0 ELSE 1 END AS bit) AS IsRegistered,
                 sr.ReviewRequested,
                 sr.ReviewComplete,
                 sr.SignedOff,
                 sr.SelfAssessmentCommentID,
                 sc1.Comments AS Comment,
                 sr.SignOffRequired,
                 AU.Forename AS ReviewerFirstName,
                 AU.Surname AS ReviewerLastName,
                 AU.Active AS ReviewerActive,
                 AU1.Forename AS OwnerFirstName,
                 AU1.Email AS OwnerEmail,
                 s.Name AS SelfAssessmentName
             FROM SelfAssessmentReviews AS sr
             INNER JOIN SelfAssessmentCollaborators AS sc ON sr.SelfAssessmentCollaboratorID = sc.ID  AND sc.IsDeleted = 0
             INNER JOIN AdminUsers AS AU ON sc.AdminID = AU.AdminID
             INNER JOIN SelfAssessments AS s ON sr.SelfAssessmentID = s.ID
             INNER JOIN AdminUsers AS AU1 ON s.CreatedByAdminID = AU1.AdminID
             LEFT OUTER JOIN SelfAssessmentComments AS sc1 ON sr.SelfAssessmentCommentID = sc1.ID
             WHERE (sr.ID = @reviewId) AND (sr.ReviewComplete IS NOT NULL)",
                new { reviewId }
            ).FirstOrDefault();
        }
        public void UpdateReviewRequestedDate(int reviewId)
        {
            var numberOfAffectedRows = connection.Execute(
                @"UPDATE SelfAssessmentReviews
                    SET ReviewRequested = GETUTCDATE()
                    WHERE ID = @reviewId",
                new { reviewId }
            );
            if (numberOfAffectedRows < 1)
            {
                logger.LogWarning(
                    "Not updating selfAssessment review requested date as db update failed. " +
                    $"reviewId: {reviewId}."
                );
            }
        }
        public int InsertCompetencySelfAssessmentReview(int reviewId)
        {
            ArchiveSelfAssessmentReviewRequest(reviewId);
            var id = connection.QuerySingle<int>(
                @"INSERT INTO SelfAssessmentReviews
                    (SelfAssessmentID, SelfAssessmentCollaboratorID, SignOffRequired)
                      OUTPUT INSERTED.ID
                      SELECT sr1.SelfAssessmentID, sr1.SelfAssessmentCollaboratorID, sr1.SignOffRequired FROM SelfAssessmentReviews AS sr1 WHERE sr1.ID = @reviewId",
                new { reviewId }
            );
            if (id < 1)
            {
                logger.LogWarning(
                    "Not inserting assessment question as db update failed. " +
                    $"reviewId: {reviewId}"
                );
                return 0;
            }

            return id;
        }
        public void RetireCompetencyAssessment(int competencyAssessmentId, DateTime? retirementDate, string retirementReason)
        {
            // Example using Dapper
            connection.Execute(
                @"UPDATE SelfAssessments
          SET RetirementDate = @retirementDate, RetirementReason = @retirementReason
          WHERE ID = @competencyAssessmentId",
                new { retirementDate, retirementReason, competencyAssessmentId }
            );
        }

        public bool UpdateCompetencyAssessmentReviewTaskStatus(int assessmentId, bool taskStatus)
        {
            var numberOfAffectedRows = connection.Execute(
              @"UPDATE SelfAssessmentTaskStatus SET ReviewTaskStatus = @taskStatus
                    WHERE SelfAssessmentId = @assessmentId",
              new { assessmentId, taskStatus }
          );
            if (numberOfAffectedRows < 1)
            {
                logger.LogWarning(
                    "Not updating ReviewTaskStatus as db update failed. " +
                    $"assessmentId: {assessmentId}, taskStatus: {taskStatus}"
                );
                return false;
            }
            return true;
        }
        public bool CancelCompetencyAssessment(int selfAssessmentId, int frameworkId)
        {
            connection.EnsureOpen();

            using (var transaction = connection.BeginTransaction())
            {
                var numberOfAffectedRows = connection.Execute(
                    @"DELETE FROM SelfAssessmentFrameworks
              WHERE SelfAssessmentId = @selfAssessmentId
                AND FrameworkId = @frameworkId",
                    new { selfAssessmentId, frameworkId },
                    transaction: transaction
                );

                var numberOfAffectedSelfAssessments = connection.Execute(
                    @"DELETE FROM SelfAssessments
              WHERE Id = @selfAssessmentId",
                    new { selfAssessmentId },
                    transaction: transaction
                );

                if (numberOfAffectedRows < 1 || numberOfAffectedSelfAssessments < 1)
                {
                    logger.LogWarning(
                        "Failed to delete SelfAssessmentFrameworks or SelfAssessments. " +
                        $"selfAssessmentId: {selfAssessmentId}, frameworkId: {frameworkId}"
                    );

                    transaction.Rollback();
                    return false;
                }

                transaction.Commit();
                return true;
            }
        }
        public bool CheckIfSelfAssessmenthaveRequiredCompetency(int competencyAssessmentId)
        {
            return connection.ExecuteScalar<bool>(
                @"SELECT CASE WHEN EXISTS ( SELECT 1 FROM SelfAssessmentStructure AS SAS
                    INNER JOIN Competencies AS C
                        ON SAS.CompetencyID = C.ID
                    INNER JOIN CompetencyGroups AS CG
                            ON SAS.CompetencyGroupID = CG.ID 
						WHERE	 SAS.SelfAssessmentID = @competencyAssessmentId  AND (SAS.Optional = 0)
						 ) THEN 1 ELSE 0 END",
                new { competencyAssessmentId });
        }
    }
}
