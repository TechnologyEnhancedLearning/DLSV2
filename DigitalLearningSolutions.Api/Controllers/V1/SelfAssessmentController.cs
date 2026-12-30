namespace DigitalLearningSolutions.Api.Controllers.V1
{
    using Asp.Versioning;
    using DigitalLearningSolutions.Api.Authentication;
    using DigitalLearningSolutions.Api.Common;
    using DigitalLearningSolutions.Api.Models;
    using DigitalLearningSolutions.Data.DataServices.SelfAssessmentDataService;
    using DigitalLearningSolutions.Data.DataServices.UserDataService;
    using DigitalLearningSolutions.Data.Models.SelfAssessments;
    using DigitalLearningSolutions.Web.Services;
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
        /// Gets a self assessment for a delegate.
        /// </summary>
        /// <remarks>
        /// This is a secured API and a valid bearer token is required
        /// as an authentication header while making this request.
        /// This GET request requires the SelfAssessmentID as an input and it gets the
        /// basic details of the delegate and associated self assessment.
        /// </remarks>
        /// <param name="selfAssessmentId">The self assessment identifier.</param>
        /// <returns>The requested self assessment as JSON.</returns>
        /// <response code="200">The self assessment for the signed in delegate.</response>
        /// <response code="401">The bearer token is missing, invalid or expired, or has no Learning Hub auth ID.</response>
        /// <response code="403">The Learning Hub account is not linked to a DLS user.</response>
        /// <response code="404">The delegate is not enrolled on a self assessment with this ID.</response>
        [HttpGet("{selfAssessmentId:int}")]
        [ProducesResponseType(typeof(Result<CurrentSelfAssessment>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<Result<CurrentSelfAssessment>> GetSelfAssessment(int selfAssessmentId)
        {
            // Get the learningHubAuthId from the claims in the validated bearer token
            // (the same claim the Web project reads in Startup.OnTicketReceived).
            var learningHubAuthId = User.GetLearningHubAuthId();
            if (learningHubAuthId == null)
            {
                return Unauthorized(Result.Fail<CurrentSelfAssessment>("The bearer token is missing, invalid or expired, or has no Learning Hub auth ID.", "401"));
            }

            // Map the Learning Hub account to the DLS user, as the Web project does at sign in.
            var candidateUserId = userDataService.GetUserIdFromLearningHubAuthId(learningHubAuthId.Value);
            if (candidateUserId == null)
            {
                // A valid Learning Hub user who has no linked DLS account may not use the DLS API.
                return StatusCode(StatusCodes.Status403Forbidden, Result.Fail<CurrentSelfAssessment>("The Learning Hub account is not linked to a DLS user.", "403"));
            }

                var selfAssessment = selfAssessmentDataService.GetSelfAssessmentForCandidateById(
                    candidateUserId.Value,
                    selfAssessmentId
                );

                return selfAssessment == null ? NotFound(Result.Fail<CurrentSelfAssessment>("The delegate is not enrolled on a self assessment with this ID.", "404")) : Ok(Result<CurrentSelfAssessment>.Ok(selfAssessment));
            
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
