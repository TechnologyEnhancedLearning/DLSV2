using DigitalLearningSolutions.Api.Service.Common;
using DigitalLearningSolutions.Data.DataServices.SelfAssessmentDataService;
using DigitalLearningSolutions.Data.DataServices.UserDataService;
using DigitalLearningSolutions.Data.Models.SelfAssessments;

namespace DigitalLearningSolutions.Api.Service.SelfAssessment
{
    public interface ISelfAssessmentService
    {
        Result<CurrentSelfAssessment> GetSelfAssessment(int selfAssessmentId, int learningHubAuthId);
    }
    public class SelfAssessmentService : ISelfAssessmentService
    {
        private readonly ISelfAssessmentDataService selfAssessmentDataService;
        private readonly IUserDataService userDataService;

        public SelfAssessmentService(
            ISelfAssessmentDataService selfAssessmentDataService,
            IUserDataService userDataService
        )
        {
            this.selfAssessmentDataService = selfAssessmentDataService;
            this.userDataService = userDataService;
        }
        public Result<CurrentSelfAssessment> GetSelfAssessment(int selfAssessmentId, int learningHubAuthId)
        {
            // Map the Learning Hub account to the DLS user, as the Web project does at sign in.
            var candidateUserId = userDataService.GetUserIdFromLearningHubAuthId(learningHubAuthId);
            if (candidateUserId == null)
            {
                // A valid Learning Hub user who has no linked DLS account may not use the DLS API.
                return Result.Fail<CurrentSelfAssessment>("The Learning Hub account is not linked to a DLS user.", "403");
              
            }

            var selfAssessment = selfAssessmentDataService.GetSelfAssessmentForCandidateById(
                 candidateUserId.Value,
                 selfAssessmentId
             );
            if (selfAssessment == null)
            {
                return Result.Fail<CurrentSelfAssessment>("The delegate is not enrolled on a self assessment with this ID.", "404");
            }
            return Result<CurrentSelfAssessment>.Ok(selfAssessment);
        }
    }
}
