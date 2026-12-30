namespace DigitalLearningSolutions.Api.Controllers.V1
{
    using Asp.Versioning;
    using DigitalLearningSolutions.Api.Authentication;
    using DigitalLearningSolutions.Api.Common;
    using DigitalLearningSolutions.Web.Services;
    using DigitalLearningSolutions.Web.ViewModels.LearningPortal.SelfAssessments;
    using DigitalLearningSolutions.Api.Models;
    using DigitalLearningSolutions.Data.DataServices.SelfAssessmentDataService;
    using DigitalLearningSolutions.Data.DataServices.UserDataService;
    using DigitalLearningSolutions.Data.Models.SelfAssessments;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using System.ComponentModel.DataAnnotations;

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
    [Route("api/v{version:apiVersion}/self-assessments")]
    [Produces("application/json")]
    public class SelfAssessmentController : ControllerBase
    {
        private readonly ISelfAssessmentService selfAssessmentService;
        private readonly ISelfAssessmentDataService selfAssessmentDataService;
        private readonly IUserDataService userDataService;

        public SelfAssessmentController(
            ISelfAssessmentService selfAssessmentService,
            ISelfAssessmentDataService selfAssessmentDataService,
            IUserDataService userDataService
        )
        {
            this.selfAssessmentService = selfAssessmentService;
            this.selfAssessmentDataService = selfAssessmentDataService;
            this.userDataService = userDataService;
        }


        /// <summary>
        /// Gets the details and configuration of a self-assessment.
        /// </summary>
        /// <remarks>
        /// Retrieves the self-assessment configuration and details for the specified
        /// self-assessment ID.
        ///
        /// This is a secured endpoint and requires a valid bearer token in the
        /// Authorization header.
        ///
        /// The authenticated user must have a valid Learning Hub authentication ID
        /// claim. If this claim is missing, the request returns HTTP 401 Unauthorized.
        ///
        /// The endpoint retrieves the self-assessment by its ID. No additional
        /// filtering parameters are supported.
        /// </remarks>
        /// <param name="selfAssessmentId">
        /// The unique identifier of the self-assessment to retrieve.
        /// </param>
        /// <returns>
        /// The self-assessment details and configuration as a
        /// <see cref="SelfAssessmentViewModel"/>.
        /// </returns>
        /// <response code="200">
        /// Returns the self-assessment details and configuration.
        /// </response>
        /// <response code="401">
        /// The bearer token is missing, invalid or expired, or the authenticated
        /// user does not have a Learning Hub authentication ID.
        /// </response>
        /// <response code="404">
        /// No self-assessment exists with the specified ID.
        /// </response>
        [HttpGet("{selfAssessmentId:int}")]
        [ProducesResponseType(typeof(Result<SelfAssessmentViewModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Result<SelfAssessmentViewModel>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(Result<SelfAssessmentViewModel>), StatusCodes.Status404NotFound)]
        public ActionResult<Result<SelfAssessmentViewModel>> GetSelfAssessment(int selfAssessmentId)
        {
            // Get the learningHubAuthId from the claims in the validated bearer token
            // (the same claim the Web project reads in Startup.OnTicketReceived).
            var learningHubAuthId = User.GetLearningHubAuthId();
            if (learningHubAuthId == null)
            {
                return Unauthorized(Result.Fail<SelfAssessmentViewModel>("The bearer token is missing, invalid or expired, or has no Learning Hub auth ID.", "401"));
            }

            var selfAssessment = selfAssessmentService.GetSelfAssessmentById(selfAssessmentId);
            if (selfAssessment == null)
            {
                return NotFound(Result.Fail<SelfAssessmentViewModel>("No self-assessment exists with the specified ID.", "404"));
            }

            return Ok(Result<SelfAssessmentViewModel>.Ok(new SelfAssessmentViewModel(selfAssessment)));
        }

        /// <summary>
        /// Gets a searchable, filterable and paged list of self assessments.
        /// </summary>
        /// <remarks>
        /// This is a secured API and a valid bearer token is required in the Authorization header.
        /// The Learning Hub account must be linked to a DLS user. Each result contains only the columns
        /// selected by the list query. Page numbers start at 1; the default page size is 10.
        /// </remarks>
        /// <param name="search">Text to search for in the self assessment name.</param>
        /// <param name="brandId">Optional BrandID filter.</param>
        /// <param name="archived">Optional archive filter; true matches records with Archived set.</param>
        /// <param name="publishStatusId">Optional PublishStatusID filter.</param>
        /// <param name="national">Optional National filter.</param>
        /// <param name="supervised">Optional filter; true when either supervisor review setting is enabled.</param>
        /// <param name="categoryId">Optional CategoryID filter.</param>
        /// <param name="retired">Optional filter based on whether RetirementDate is set.</param>
        /// <param name="sortBy">Column to sort by. Defaults to Name; unsupported values also use Name.</param>
        /// <param name="sortDirection">Ascending or Descending. Defaults to Ascending.</param>
        /// <param name="pageNumber">1-based page number. Defaults to 1.</param>
        /// <param name="pageSize">Number of records per page. Defaults to 10.</param>
        /// <returns>A page of self assessments and the total matching record count.</returns>
        /// <response code="200">The requested page and total number of matching records.</response>
        /// <response code="401">The bearer token is missing, invalid or expired, or has no Learning Hub auth ID.</response>
        /// <response code="403">The Learning Hub account is not linked to a DLS user.</response>
        [HttpGet]
        [ProducesResponseType(typeof(PagedResponse<SelfAssessmentListItem>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<PagedResponse<SelfAssessmentListItem>> GetSelfAssessments(
            string? search = null,
            int? brandId = null,
            bool? archived = null,
            int? publishStatusId = null,
            bool? national = null,
            bool? supervised = null,
            int? categoryId = null,
            bool? retired = null,
            string? sortBy = "Name",
            string? sortDirection = "Ascending",
            [Range(1, int.MaxValue)] int pageNumber = 1,
            [Range(1, int.MaxValue)] int pageSize = 10
        )
        {
            var learningHubAuthId = User.GetLearningHubAuthId();
            if (learningHubAuthId == null)
            {
                return Unauthorized();
            }

            var candidateUserId = userDataService.GetUserIdFromLearningHubAuthId(learningHubAuthId.Value);
            if (candidateUserId == null)
            {
                return Forbid();
            }

            var offsetAsLong = ((long)pageNumber - 1) * pageSize;
            if (offsetAsLong > int.MaxValue)
            {
                return BadRequest();
            }

            var (selfAssessments, totalRecords) = selfAssessmentService.GetAllSelfAssessments(
                search,
                brandId,
                archived,
                publishStatusId,
                national,
                supervised,
                categoryId,
                retired,
                (int)offsetAsLong,
                pageSize,
                sortBy,
                sortDirection
            );

            return Ok(
                new PagedResponse<SelfAssessmentListItem>
                {
                    Items = selfAssessments,
                    TotalRecords = totalRecords,
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                }
            );
        }
    }
}
