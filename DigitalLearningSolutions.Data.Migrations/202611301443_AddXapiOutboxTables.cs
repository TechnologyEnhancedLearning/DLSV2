namespace DigitalLearningSolutions.Data.Migrations
{
    using FluentMigrator;
    [Migration(202611301443)]

    public class AddXapiOutboxTables : Migration
    {
        public override void Up()
        {
            Create.Table("XapiOutbox")
            // Base XapiOutbox table  processing columns
            .WithColumn("ID").AsInt64()
                .PrimaryKey().Identity()

            .WithColumn("EventKey").AsGuid()
                .NotNullable()

            .WithColumn("EventType").AsString(100)
                .NotNullable()

            .WithColumn("EventVersion").AsInt16()
                .NotNullable()

            .WithColumn("SourceTable").AsString(100)
                .Nullable()

            .WithColumn("SourceRecordID").AsInt64()
                .Nullable()

            .WithColumn("EventDate").AsCustom("datetime2(3)")
                .Nullable()

            .WithColumn("StatementID").AsGuid()
                .Nullable()

            .WithColumn("Status").AsString(20)
                .Nullable()

            .WithColumn("CreatedDate").AsCustom("datetime2(3)")
                .Nullable()

            .WithColumn("ClaimedForPublishingDate").AsCustom("datetime2(3)")
                .Nullable()

            .WithColumn("PublishedDate").AsCustom("datetime2(3)")
                .Nullable()

            .WithColumn("ProcessedDate").AsCustom("datetime2(3)")
                .Nullable()

            .WithColumn("RetryCount").AsInt32()
                .NotNullable()
                .WithDefaultValue(0)

            .WithColumn("LastAttemptDate").AsCustom("datetime2(3)")
                .Nullable()

            .WithColumn("LastError").AsCustom("nvarchar(max)")
                .Nullable()

            // Learner assessment context
            .WithColumn("LearnerUserID").AsInt32()
                .NotNullable()

            .WithColumn("LearnerLearningHubAuthID").AsInt32()
                .Nullable()

            .WithColumn("SelfAssessmentID").AsInt32()
                .NotNullable()

            .WithColumn("SelfAssessmentName").AsString(255)
                .NotNullable()

            .WithColumn("SelfAssessmentIsSupervised").AsBoolean()
                .Nullable()

            .WithColumn("CandidateAssessmentID").AsInt32()
                .Nullable()

            .WithColumn("CentreID").AsInt32()
                .Nullable()

            .WithColumn("CentreName").AsString(255)
                .Nullable()

            // Supervisor context
            .WithColumn("SupervisorUserID").AsInt32()
                .Nullable()

            .WithColumn("SupervisorLearningHubAuthID").AsInt32()
                .Nullable()

            // Competency and question context
            .WithColumn("CompetencyID").AsInt32()
                .Nullable()

            .WithColumn("CompetencyName").AsString(500)
                .Nullable()

            .WithColumn("IsOptionalCompetency").AsBoolean()
                .Nullable()

            .WithColumn("CompetencyFrameworkID").AsInt32()
                .Nullable()

            .WithColumn("CompetencyFrameworkName").AsString(255)
                .Nullable()

            .WithColumn("CompetencyGroupID").AsInt32()
                .Nullable()

            .WithColumn("CompetencyGroupName").AsString(500)
                .Nullable()

            .WithColumn("AssessmentQuestionID").AsInt32()
                .Nullable()

            .WithColumn("AssessmentQuestionText").AsCustom("nvarchar(max)")
                .Nullable()

            .WithColumn("ResultID").AsInt32()
                .Nullable()

            .WithColumn("ResultValue").AsInt32()
                .Nullable()

            .WithColumn("ResultText").AsString(50)
                .Nullable()

            .WithColumn("QuestionMinValue").AsInt32()
                .Nullable()

            .WithColumn("QuestionMaxValue").AsInt32()
                .Nullable()

            .WithColumn("ResultDate").AsCustom("datetime2(3)")
                .Nullable()

            .WithColumn("IsRequiredQuestion").AsBoolean()
                .Nullable()

            .WithColumn("RequirementsMet").AsBoolean()
                .Nullable()

            // Result verification context
            .WithColumn("ResultSupervisorVerificationID").AsInt32()
                .Nullable()

            .WithColumn("ResultVerificationSignedOff").AsBoolean()
                .Nullable()

            .WithColumn("ResultVerificationVerifiedDate").AsCustom("datetime2(3)")
                .Nullable()

            .WithColumn("ResultVerificationSuperceded").AsBoolean()
                .Nullable()

            // Assessment sign-off context
            .WithColumn("AssessmentSupervisorVerificationID").AsInt32()
                .Nullable()

            .WithColumn("AssessmentSignOffSignedOff").AsBoolean()
                .Nullable()

            .WithColumn("AssessmentSignOffVerifiedDate").AsCustom("datetime2(3)")
                .Nullable();


            // Status enum constraint
            Execute.Sql(@"
            ALTER TABLE dbo.XapiOutbox
            ADD CONSTRAINT CK_XapiOutbox_Status
            CHECK
            (
               Status IN
                (
                    'Pending',
                    'Publishing',
                    'Published',
                    'Processed',
                    'Failed'
                )
            );
        ");

            // EventKey default
            Execute.Sql(@"
            ALTER TABLE dbo.XapiOutbox
            ADD CONSTRAINT DF_XapiOutbox_EventKey
            DEFAULT NEWSEQUENTIALID() FOR EventKey;
        ");

            // Unique index for event identifier
            Create.Index("UX_XapiOutbox_EventKey")
                .OnTable("XapiOutbox")
                .OnColumn("EventKey").Ascending()
                .WithOptions().Unique();

            // Event processing queries index
            Create.Index("IX_XapiOutbox_Status_CreatedDate")
                .OnTable("XapiOutbox")
                .OnColumn("Status").Ascending()
                .OnColumn("CreatedDate").Ascending();

            // Source record traceability / duplicate detection index
            Create.Index("IX_XapiOutbox_Source")
                .OnTable("XapiOutbox")
                .OnColumn("SourceTable").Ascending()
                .OnColumn("SourceRecordID").Ascending();

            // Learner assessment lookups index
            Create.Index("IX_XapiOutbox_CandidateAssessmentID")
                .OnTable("XapiOutbox")
                .OnColumn("CandidateAssessmentID").Ascending();

            // competency achievemnts table

            Create.Table("XapiOutboxCompetencyAchievements")
                .WithColumn("ID").AsInt32()
                    .PrimaryKey().Identity()

                .WithColumn("XapiOutboxID").AsInt64()
                    .NotNullable()

                .WithColumn("CompetencyID").AsInt32()
                    .NotNullable()

                .WithColumn("IsAchieved").AsBoolean()
                    .NotNullable()

                .WithColumn("RequiredQuestionsCount").AsInt16()
                    .NotNullable()

                .WithColumn("RequirementsMetCount").AsInt16()
                    .NotNullable()

                .WithColumn("AchievedDate").AsDateTime()
                    .NotNullable();

            // FK relationship
            Create.ForeignKey("FK_XapiOutboxCompetencyAchievements_XapiOutbox")
                .FromTable("XapiOutboxCompetencyAchievements")
                .ForeignColumn("XapiOutboxID")
                .ToTable("XapiOutbox")
                .PrimaryColumn("ID");

            // Lookup achievements by parent event index
            Create.Index("IX_XapiOutboxCompetencyAchievements_XapiOutboxID")
                .OnTable("XapiOutboxCompetencyAchievements")
                .OnColumn("XapiOutboxID").Ascending();

            // Lookup achievements by competency index
            Create.Index("IX_XapiOutboxCompetencyAchievements_CompetencyID")
                .OnTable("XapiOutboxCompetencyAchievements")
                .OnColumn("CompetencyID").Ascending();
            Execute.Sql(Properties.Resources.TD_8150_usp_PopulateXapiOutbox_UP);
        }
        public override void Down()
        {
            Execute.Sql("DROP PROCEDURE IF EXISTS [dbo].[usp_PopulateXapiOutbox]");
            Delete.Table("XapiOutboxCompetencyAchievements");
            Delete.Table("XapiOutbox");
        }
    }
}
