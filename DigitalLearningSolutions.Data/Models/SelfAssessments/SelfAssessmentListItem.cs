namespace DigitalLearningSolutions.Data.Models.SelfAssessments
{
    using System;

    /// <summary>
    /// A self assessment record containing only the columns returned by the list query.
    /// </summary>
    public class SelfAssessmentListItem
    {
        /// <summary>The self assessment's identifier.</summary>
        public int Id { get; set; }

        /// <summary>The self assessment's name.</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>The self assessment's description.</summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>Indicates whether the self assessment includes signposting.</summary>
        public bool IncludesSignposting { get; set; }

        /// <summary>The identifier of the brand associated with the self assessment.</summary>
        public int BrandId { get; set; }

        /// <summary>The date and time the self assessment was created.</summary>
        public DateTime CreatedDate { get; set; }

        /// <summary>The identifier of the centre that created the self assessment.</summary>
        public int CreatedByCentreId { get; set; }

        /// <summary>The identifier of the administrator who created the self assessment.</summary>
        public int CreatedByAdminId { get; set; }

        /// <summary>The date and time the self assessment was archived.</summary>
        public DateTime? ArchivedDate { get; set; }

        /// <summary>The identifier of the administrator who archived the self assessment.</summary>
        public int? ArchivedByAdminId { get; set; }

        /// <summary>Indicates whether the self assessment includes development content.</summary>
        public bool IncludeDevelopment { get; set; }

        /// <summary>The identifier of the parent self assessment, if this assessment has one.</summary>
        public int? ParentSelfAssessmentId { get; set; }

        /// <summary>The identifier of the associated NRP professional group, if set.</summary>
        public int? NrpProfessionalGroupId { get; set; }

        /// <summary>The identifier of the associated NRP subgroup, if set.</summary>
        public int? NrpSubGroupId { get; set; }

        /// <summary>The identifier of the associated NRP role, if set.</summary>
        public int? NrpRoleId { get; set; }

        /// <summary>The identifier of the self assessment's publish status.</summary>
        public int PublishStatusId { get; set; }

        /// <summary>The identifier of the administrator who last updated the self assessment.</summary>
        public int UpdatedByAdminId { get; set; }

        /// <summary>Indicates whether the self assessment is national.</summary>
        public bool National { get; set; }

        /// <summary>Indicates whether the self assessment is public.</summary>
        public bool Public { get; set; }

        /// <summary>The date and time recorded in the self assessment's archived field, if set.</summary>
        public DateTime? Archived { get; set; }

        /// <summary>The date and time the self assessment was last edited.</summary>
        public DateTime LastEdit { get; set; }

        /// <summary>Indicates whether a supervisor self-assessment review is enabled.</summary>
        public bool SupervisorSelfAssessmentReview { get; set; }

        /// <summary>Indicates whether a supervisor results review is enabled.</summary>
        public bool SupervisorResultsReview { get; set; }

        /// <summary>Indicates whether RAG results are enabled.</summary>
        public bool RagResults { get; set; }

        /// <summary>Indicates whether the self assessment uses linear navigation.</summary>
        public bool LinearNavigation { get; set; }

        /// <summary>The identifier of the self assessment's category.</summary>
        public int CategoryId { get; set; }

        /// <summary>Indicates whether description expanders are used.</summary>
        public bool UseDescriptionExpanders { get; set; }

        /// <summary>The prompt shown when managing optional competencies, if configured.</summary>
        public string? ManageOptionalCompetenciesPrompt { get; set; }

        /// <summary>The vocabulary label used for the self assessment, if configured.</summary>
        public string? Vocabulary { get; set; }

        /// <summary>The statement shown to a sign-off requestor, if configured.</summary>
        public string? SignOffRequestorStatement { get; set; }

        /// <summary>The statement shown to a sign-off supervisor, if configured.</summary>
        public string? SignOffSupervisorStatement { get; set; }

        /// <summary>The label used for self assessment questions, if configured.</summary>
        public string? QuestionLabel { get; set; }

        /// <summary>The label used for the self assessment description, if configured.</summary>
        public string? DescriptionLabel { get; set; }

        /// <summary>Indicates whether role requirements are enforced for sign-off.</summary>
        public bool EnforceRoleRequirementsForSignOff { get; set; }

        /// <summary>The label used for reviewer comments, if configured.</summary>
        public string? ReviewerCommentsLabel { get; set; }

        /// <summary>Indicates whether requirements filters are included.</summary>
        public bool IncludeRequirementsFilters { get; set; }

        /// <summary>The minimum number of optional competencies that must be selected.</summary>
        public int MinimumOptionalCompetencies { get; set; }

        /// <summary>The date and time the self assessment is due to retire, if set.</summary>
        public DateTime? RetirementDate { get; set; }

        /// <summary>The date and time after which enrolment is closed, if set.</summary>
        public DateTime? EnrolmentCutoffDate { get; set; }

        /// <summary>The reason the self assessment is being retired, if provided.</summary>
        public string? RetirementReason { get; set; }
    }
}
