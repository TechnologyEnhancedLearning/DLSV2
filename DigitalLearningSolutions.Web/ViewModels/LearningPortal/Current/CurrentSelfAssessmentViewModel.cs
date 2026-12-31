
using DigitalLearningSolutions.Data.Models.SelfAssessments;
using System;

namespace DigitalLearningSolutions.Web.ViewModels.LearningPortal.Current
{
    /// <summary>
    /// Represents the current self-assessment information displayed
    /// to a delegate in the Learning Portal.
    /// </summary>
    public class CurrentSelfAssessmentViewModel
    {
        /// <summary>
        /// Initialises a new instance of the
        /// <see cref="CurrentSelfAssessmentViewModel"/> class.
        /// </summary>
        public CurrentSelfAssessmentViewModel()
        {
        }

        /// <summary>
        /// Initialises a new instance of the view model using
        /// the specified self-assessment entity.
        /// </summary>
        /// <param name="currentSelfAssessment">
        /// The self-assessment entity containing the information to display.
        /// </param>
        public CurrentSelfAssessmentViewModel(CurrentSelfAssessment currentSelfAssessment)
        {
            // Map the remaining properties from CurrentSelfAssessment
            // according to the existing entity-to-view-model mapping.
            Id = currentSelfAssessment.Id;
            Name = currentSelfAssessment.Name;
            Description = currentSelfAssessment.Description;
            IncludesSignposting = currentSelfAssessment.IncludesSignposting;
            IncludeRequirementsFilters = currentSelfAssessment.IncludeRequirementsFilters;
            IsSupervisorResultsReviewed = currentSelfAssessment.IsSupervisorResultsReviewed;
            ReviewerCommentsLabel = currentSelfAssessment.ReviewerCommentsLabel;
            Vocabulary = currentSelfAssessment.Vocabulary;
            NumberOfCompetencies = currentSelfAssessment.NumberOfCompetencies;
            StartedDate = currentSelfAssessment.StartedDate;
            LastAccessed = currentSelfAssessment.LastAccessed;
            CompleteByDate = currentSelfAssessment.CompleteByDate;
            CandidateAssessmentId = currentSelfAssessment.CandidateAssessmentId;
            UserBookmark = currentSelfAssessment.UserBookmark;
            UnprocessedUpdates = currentSelfAssessment.UnprocessedUpdates;
            LaunchCount = currentSelfAssessment.LaunchCount;
            IsSelfAssessment = currentSelfAssessment.IsSelfAssessment;
            SubmittedDate = currentSelfAssessment.SubmittedDate;
            CentreName = currentSelfAssessment.CentreName;
            EnrolmentMethodId = currentSelfAssessment.EnrolmentMethodId;
            RetirementDate = currentSelfAssessment.RetirementDate;
            EnrolmentCutoffDate = currentSelfAssessment.EnrolmentCutoffDate;
            RetirementReason = currentSelfAssessment.RetirementReason;
            EnrolmentCutoffDate = currentSelfAssessment.EnrolmentCutoffDate;
            SignedOff = currentSelfAssessment.SignedOff;
            Verified = currentSelfAssessment.Verified;
            EnrolledByFullName = currentSelfAssessment.EnrolledByFullName;
        }

        /// <summary>
        /// The unique identifier of the self-assessment.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The name of the self-assessment.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// The description of the self-assessment.
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Whether the self-assessment includes signposting.
        /// </summary>
        public bool IncludesSignposting { get; set; }

        /// <summary>
        /// Whether requirements filters are included.
        /// </summary>
        public bool IncludeRequirementsFilters { get; set; }

        /// <summary>
        /// Whether the supervisor has reviewed the results.
        /// </summary>
        public bool IsSupervisorResultsReviewed { get; set; }

        /// <summary>
        /// The label displayed for reviewer comments.
        /// </summary>
        public string? ReviewerCommentsLabel { get; set; } = string.Empty;

        /// <summary>
        /// The vocabulary used by the self-assessment.
        /// </summary>
        public string Vocabulary { get; set; } = string.Empty;

        /// <summary>
        /// The total number of competencies in the self-assessment.
        /// </summary>
        public int NumberOfCompetencies { get; set; }

        /// <summary>
        /// The date when the delegate started the self-assessment.
        /// </summary>
        public DateTime StartedDate { get; set; }

        /// <summary>
        /// The date when the delegate last accessed the self-assessment.
        /// </summary>
        public DateTime? LastAccessed { get; set; }

        /// <summary>
        /// The deadline for completing the self-assessment.
        /// </summary>
        public DateTime? CompleteByDate { get; set; }

        /// <summary>
        /// The identifier of the candidate assessment.
        /// </summary>
        public int CandidateAssessmentId { get; set; }

        /// <summary>
        /// The delegate's bookmark within the self-assessment.
        /// </summary>
        public string? UserBookmark { get; set; } = string.Empty;

        /// <summary>
        /// Whether there are unprocessed updates.
        /// </summary>
        public bool UnprocessedUpdates { get; set; }

        /// <summary>
        /// The number of times the self-assessment has been launched.
        /// </summary>
        public int LaunchCount { get; set; }

        /// <summary>
        /// Whether this is a self-assessment.
        /// </summary>
        public bool IsSelfAssessment { get; set; }

        /// <summary>
        /// The date when the self-assessment was submitted.
        /// </summary>
        public DateTime? SubmittedDate { get; set; }

        /// <summary>
        /// The name of the centre associated with the assessment.
        /// </summary>
        public string CentreName { get; set; } = string.Empty;

        /// <summary>
        /// The enrolment method identifier.
        /// </summary>
        public int EnrolmentMethodId { get; set; }

        /// <summary>
        /// The date when the self-assessment is due to be retired.
        /// </summary>
        public DateTime? RetirementDate { get; set; }

        /// <summary>
        /// The enrolment cutoff date.
        /// </summary>
        public DateTime? EnrolmentCutoffDate { get; set; }

        /// <summary>
        /// The reason for retiring the self-assessment.
        /// </summary>
        public string RetirementReason { get; set; } = string.Empty;

        /// <summary>
        /// Whether the self-assessment has been signed off.
        /// </summary>
        public bool SignedOff { get; set; }

        /// <summary>
        /// The date when the self-assessment was verified.
        /// </summary>
        public DateTime? Verified { get; set; }

        /// <summary>
        /// The full name of the person who enrolled the delegate.
        /// </summary>
        public string? EnrolledByFullName { get; set; } = string.Empty;
    }
}
