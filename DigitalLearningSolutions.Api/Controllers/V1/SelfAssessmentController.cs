namespace DigitalLearningSolutions.Api.Controllers.V1
{
    using Asp.Versioning;
    using DigitalLearningSolutions.Api.Authentication;
     using DigitalLearningSolutions.Data.Models.SelfAssessments;
    using DigitalLearningSolutions.Api.Service.Common;
    using DigitalLearningSolutions.Api.Service.SelfAssessment;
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
    [Route("api/v{version:apiVersion}/[controller]")]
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
                return Unauthorized();
            }

            var selfAssessment = selfAssessmentService.GetSelfAssessment(
                    selfAssessmentId,
                    learningHubAuthId.Value
              );

            if (selfAssessment.IsSuccess)
            {
                return Ok(selfAssessment);
            }
            else if (selfAssessment.ErrorCode == "403")
            {
                return StatusCode(StatusCodes.Status403Forbidden, selfAssessment);
            }
            else if (selfAssessment.ErrorCode == "404")
            {
                return NotFound(selfAssessment);
            }
            else
            {
                // Unexpected error code from the service.
                return StatusCode(StatusCodes.Status500InternalServerError);
            }

        }
    }
}
