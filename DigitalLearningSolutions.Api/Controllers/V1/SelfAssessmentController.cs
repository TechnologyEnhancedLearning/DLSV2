namespace DigitalLearningSolutions.Api.Controllers.V1
{
    using Asp.Versioning;
    using DigitalLearningSolutions.Api.Authentication;
    using DigitalLearningSolutions.Api.Common;
    using DigitalLearningSolutions.Web.Services;
    using DigitalLearningSolutions.Web.ViewModels.LearningPortal.SelfAssessments;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;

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

        public SelfAssessmentController(
            ISelfAssessmentService selfAssessmentService
        )
        {
            this.selfAssessmentService = selfAssessmentService;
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

    }
}
