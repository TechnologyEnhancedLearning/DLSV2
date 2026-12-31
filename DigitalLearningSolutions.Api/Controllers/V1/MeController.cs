using Asp.Versioning;
using DigitalLearningSolutions.Api.Authentication;
using DigitalLearningSolutions.Api.Models;
using DigitalLearningSolutions.Data.DataServices.UserDataService;
using DigitalLearningSolutions.Data.Models.SelfAssessments;
using DigitalLearningSolutions.Web.Services;
using DigitalLearningSolutions.Web.ViewModels.Common;
using DigitalLearningSolutions.Web.ViewModels.LearningPortal.Current;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;

namespace DigitalLearningSolutions.Api.Controllers.V1
{
    /// <summary>
    /// Self assessment endpoints (version 1).
    /// </summary>
    /// <remarks>
    /// All actions need a valid Learning Hub bearer token in the Authorization header.
    /// The caller is identified by the Learning Hub auth ID in the token, which is mapped to a DLS user.
    /// </remarks>
    [ApiController]
    [ApiVersion("1.0")]
    [Authorize]
    [Route("api/v{version:apiVersion}/me")]
    [Produces("application/json")]
    public class MeController : ControllerBase
    {
        private readonly ISelfAssessmentService selfAssessmentService;
        private readonly IUserDataService userDataService;

        public MeController(
            ISelfAssessmentService selfAssessmentService,
            IUserDataService userDataService
        )
        {
            this.selfAssessmentService = selfAssessmentService;
            this.userDataService = userDataService;
        }


        /// <summary>
        /// Retrieves the self-assessments associated with the authenticated delegate
        /// at the specified centre.
        /// </summary>
        /// <remarks>
        /// This is a secured API endpoint and requires a valid bearer token
        /// in the Authorization header.
        ///
        /// The delegate's DLS user account is resolved using the Learning Hub
        /// authentication ID contained in the validated bearer token.
        ///
        /// The results can be filtered by admin ID category and search term,
        /// sorted by the specified field and direction, and returned using pagination.
        ///
        /// Returns HTTP 401 if the bearer token is missing, invalid, expired,
        /// or does not contain a Learning Hub authentication ID.
        ///
        /// Returns HTTP 403 if the Learning Hub account is not linked to a DLS user.
        ///
        /// Returns HTTP 404 if no matching self-assessments are found.
        /// </remarks>
        /// <param name="centreId">The centre identifier.</param>
        /// <param name="adminIdCategoryID">Optional admin ID category identifier used to filter the results.</param>
        /// <param name="search">Optional search term used to filter assessments by name.</param>
        /// <param name="sortBy">The field used to sort the results. Defaults to LastAccessed.</param>
        /// <param name="sortDirection">The sort direction. Defaults to Ascending.</param>
        /// <param name="page">The page number. Defaults to 1.</param>
        /// <param name="itemsPerPage">The number of items per page. Defaults to 10.</param>
        /// <returns>A paginated collection of self-assessments.</returns>
        ///   /// <returns>
        /// The self-assessment details and configuration as a
        /// <see cref="CurrentSelfAssessmentViewModel"/>.
        /// </returns>
        /// <response code="200">
        /// Returns the self-assessments associated with the authenticated delegate at the specified centre.
        /// </response>
        /// <response code="401">
        /// The bearer token is missing, invalid or expired, or the authenticated
        /// user does not have a Learning Hub authentication ID.
        /// </response>
        /// <response code="404">
        /// No self-assessment exists with the specified ID.
        /// </response>
        [HttpGet()]
        [ProducesResponseType(typeof(PagedResponse<CurrentSelfAssessmentViewModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<PagedResponse<CurrentSelfAssessmentViewModel>> GetSelfAssessment(
            int centreId,
            int? adminIdCategoryID = null,
            string? search = null,
            string sortBy = "LastAccessed",
            string sortDirection = "Ascending",
            int page = 1,
            int itemsPerPage = 10)
        {
            // Retrieve the Learning Hub authentication ID from the validated bearer token.
            var learningHubAuthId = User.GetLearningHubAuthId();

            if (learningHubAuthId == null)
            {
                return Unauthorized();
            }

            // Resolve the authenticated Learning Hub account to its associated DLS user.
            var candidateUserId = userDataService.GetUserIdFromLearningHubAuthId(
                learningHubAuthId.Value);

            if (candidateUserId == null)
            {
                return Forbid();
            }

            // Retrieve the candidate's self-assessments using the supplied filters and sorting.
            var assessments = selfAssessmentService.GetSelfAssessmentsForCandidate(
                candidateUserId.Value,
                centreId,
                adminIdCategoryID,
                search,
                sortBy,
                sortDirection);

            // Return 404 when no matching assessments are available.
            var assessmentList = assessments.ToList();

            if (!assessmentList.Any())
            {
                    return NotFound();
            }

            // Map the assessment entities to their corresponding view models.
            var assessmentViewModels = assessmentList
                .Select(assessment => new CurrentSelfAssessmentViewModel(assessment))
                .ToList();

            // Ensure pagination values are valid.
            page = Math.Max(page, 1);
            itemsPerPage = itemsPerPage < 1 ? 10 : itemsPerPage;

            // Calculate the total number of records before pagination.
            var totalCount = assessmentViewModels.Count;

            // Apply pagination to the assessment results.
            var pagedItems = assessmentViewModels
                .Skip((page - 1) * itemsPerPage)
                .Take(itemsPerPage)
                .ToList();

            return Ok(new PagedResponse<CurrentSelfAssessmentViewModel>
            {
                Items = pagedItems,
                TotalRecords = totalCount,
                PageNumber = page,
                PageSize = itemsPerPage
            } );
        }

    }
}
