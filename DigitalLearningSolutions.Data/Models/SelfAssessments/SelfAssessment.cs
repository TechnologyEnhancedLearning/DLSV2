using System;

namespace DigitalLearningSolutions.Data.Models.SelfAssessments
{
    public class SelfAssessment : CurrentLearningItem
    {
        public string Description { get; set; } = string.Empty;
        public int NumberOfCompetencies { get; set; }
        public int MinimumOptionalCompetencies { get; set; }
        public bool LinearNavigation { get; set; }
        public bool HasDelegateNominatedRoles { get; set; }
        public bool UseDescriptionExpanders { get; set; }
        public string? ManageOptionalCompetenciesPrompt { get; set; }
        public string? QuestionLabel { get; set; }
        public string? DescriptionLabel { get; set; }
        public DateTime? RetirementDate { get; set; }
        public DateTime? EnrolmentCutoffDate { get; set; }
        public string? RetirementReason { get; set; }
        public bool IncludeLearnerDeclarationPrompt { get; set; }
        public int BrandId { get; set; }
        public int CategoryId { get; set; }
        public bool National { get; set; }
        public bool Public { get; set; }
        public DateTime? Archived { get; set; }
        public int? ParentSelfAssessmentId { get; set; }
        public bool linearNavigation { get; set; }
        public bool useDescriptionExpanders { get; set; }
        public bool includesSignposting { get; set; }
        public bool includeDevelopment { get; set; }
        public bool ragResults { get; set; }
        public bool includeRequirementsFilters { get; set; }
        public string? vocabulary { get; set; }
        public string? questionLabel { get; set; }
        public string? descriptionLabel { get; set; }
        public string? reviewerCommentsLabel { get; set; }
        public bool SupervisorSelfAssessmentReview { get; set; }
        public bool SupervisorResultsReview { get; set; }
        public string? SignOffRequestorStatement { get; set; }
        public string? SignOffSupervisorStatement { get; set; }
        public bool EnforceRoleRequirementsForSignOff { get; set; }
    }
}
