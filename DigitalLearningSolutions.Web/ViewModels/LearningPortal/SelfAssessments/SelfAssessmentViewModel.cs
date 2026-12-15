using DigitalLearningSolutions.Data.Models.SelfAssessments;
using System;

namespace DigitalLearningSolutions.Web.ViewModels.LearningPortal.SelfAssessments
{
    /// <summary>
    /// Represents the details and configuration of a self-assessment
    /// returned by the Open API.
    /// </summary>
    /// <remarks>
    /// Contains the self-assessment's identifying information, description,
    /// categorisation, availability, retirement details, navigation settings,
    /// assessment configuration, review settings and sign-off requirements.
    /// </remarks>
    public class SelfAssessmentViewModel
    {
        /// <summary>
        /// Initialises a new instance of the <see cref="SelfAssessmentViewModel"/> class.
        /// </summary>
        public SelfAssessmentViewModel()
        {
                
        }
        /// <summary>
        /// Initialises a new instance of the <see cref="SelfAssessmentViewModel"/>
        /// class using the specified self-assessment entity.
        /// </summary>
        /// <param name="selfAssessment">
        /// The self-assessment entity containing the details and configuration.
        /// </param>
        public SelfAssessmentViewModel(SelfAssessment selfAssessment)
        {
            Id = selfAssessment.Id;
            Name = selfAssessment.Name;
            Description = selfAssessment.Description;
            BrandId = selfAssessment.BrandId;
            CategoryId = selfAssessment.CategoryId;
            ParentSelfAssessmentId = selfAssessment.ParentSelfAssessmentId;
            IsNational = selfAssessment.National;
            IsPublic = selfAssessment.Public;
            IsArchived = selfAssessment.Archived != null;
            RetirementDate = selfAssessment.RetirementDate;
            RetirementReason = selfAssessment.RetirementReason;
            EnrolmentCutoffDate = selfAssessment.EnrolmentCutoffDate;
            linearNavigation = selfAssessment.linearNavigation;
            useDescriptionExpanders = selfAssessment.useDescriptionExpanders;
            includesSignposting = selfAssessment.includesSignposting;
            includeDevelopment = selfAssessment.includeDevelopment;
            ragResults = selfAssessment.ragResults;
            includeRequirementsFilters = selfAssessment.includeRequirementsFilters;
            vocabulary = selfAssessment.vocabulary;
            questionLabel = selfAssessment.questionLabel;
            descriptionLabel = selfAssessment.descriptionLabel;
            reviewerCommentsLabel = selfAssessment.reviewerCommentsLabel;
            SupervisorSelfAssessmentReview = selfAssessment.SupervisorSelfAssessmentReview;
            SupervisorResultsReview = selfAssessment.SupervisorResultsReview;
            IsSupervised = selfAssessment.SupervisorSelfAssessmentReview;
            SignOffRequestorStatement = selfAssessment.SignOffRequestorStatement;
            SignOffSupervisorStatement = selfAssessment.SignOffSupervisorStatement;
            EnforceRoleRequirementsForSignOff = selfAssessment.EnforceRoleRequirementsForSignOff;
            MinimumOptionalCompetencies = selfAssessment.MinimumOptionalCompetencies;
            ManageOptionalCompetenciesPrompt = selfAssessment.ManageOptionalCompetenciesPrompt;

        }
        /// <summary>
        /// The unique identifier of the self-assessment.
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// The name of the self-assessment.
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// The description of the self-assessment.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// The identifier of the brand associated with the self-assessment.
        /// </summary>
        public int BrandId { get; set; }

        /// <summary>
        /// The identifier of the category associated with the self-assessment.
        /// </summary>
        public int CategoryId { get; set; }

        /// <summary>
        /// The identifier of the parent self-assessment, if applicable.
        /// </summary>
        public int? ParentSelfAssessmentId { get; set; }

        /// <summary>
        /// A value indicating whether the self-assessment is national.
        /// </summary>
        public bool IsNational { get; set; }

        /// <summary>
        /// A value indicating whether the self-assessment is publicly available.
        /// </summary>
        public bool IsPublic { get; set; }

        /// <summary>
        /// A value indicating whether the self-assessment is archived.
        /// </summary>
        public bool IsArchived { get; set; }

        /// <summary>
        /// The date on which the self-assessment is due to be retired, if applicable.
        /// </summary>
        public DateTime? RetirementDate { get; set; }

        /// <summary>
        /// The reason for retiring the self-assessment, if applicable.
        /// </summary>
        public string? RetirementReason { get; set; }

        /// <summary>
        /// The enrolment cut-off date for the self-assessment, if applicable.
        /// </summary>
        public DateTime? EnrolmentCutoffDate { get; set; }

        /// <summary>
        /// A value indicating whether supervisor review of self-assessments is needed.
        /// </summary>
        public bool SupervisorSelfAssessmentReview { get; set; }

        /// <summary>
        /// A value indicating whether supervisor review of assessment results is needed.
        /// </summary>
        public bool SupervisorResultsReview { get; set; }

        /// <summary>
        /// A value indicating whether the self-assessment is supervised.
        /// </summary>
        public bool IsSupervised { get; set; }

        /// <summary>
        /// A value indicating whether linear navigation is enabled.
        /// </summary>
        public bool linearNavigation { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether description expanders are enabled.
        /// </summary>
        public bool useDescriptionExpanders { get; set; }

        /// <summary>
        /// A value indicating whether signposting is included in the self-assessment.
        /// </summary>
        public bool includesSignposting { get; set; }

        /// <summary>
        /// A value indicating whether development information is included.
        /// </summary>
        public bool includeDevelopment { get; set; }

        /// <summary>
        /// A value indicating whether RAG results are enabled.
        /// </summary>
        public bool ragResults { get; set; }

        /// <summary>
        /// A value indicating whether requirements filters are included.
        /// </summary>
        public bool includeRequirementsFilters { get; set; }

        /// <summary>
        /// The vocabulary used throughout the self-assessment.
        /// </summary>
        public string vocabulary { get; set; }

        /// <summary>
        /// The custom label used for questions.
        /// </summary>
        public string? questionLabel { get; set; }

        /// <summary>
        /// The custom label used for descriptions.
        /// </summary>
        public string? descriptionLabel { get; set; }

        /// <summary>
        /// The custom label used for reviewer comments.
        /// </summary>
        public string? reviewerCommentsLabel { get; set; }

        /// <summary>
        /// The statement displayed to the person requesting sign-off.
        /// </summary>
        public string? SignOffRequestorStatement { get; set; }

        /// <summary>
        /// The statement displayed to the supervisor during sign-off.
        /// </summary>
        public string? SignOffSupervisorStatement { get; set; }

        /// <summary>
        /// A value indicating whether role requirements must be met
        /// before sign-off can be completed.
        /// </summary>
        public bool EnforceRoleRequirementsForSignOff { get; set; }

        /// <summary>
        /// The minimum number of optional competencies required.
        /// </summary>
        public int MinimumOptionalCompetencies { get; set; }

        /// <summary>
        /// The prompt displayed when managing optional competencies.
        /// </summary>
        public string? ManageOptionalCompetenciesPrompt { get; set; }

    }
}
