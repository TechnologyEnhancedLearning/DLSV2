namespace DigitalLearningSolutions.Api.Tests.Controllers.V1
{
    using Asp.Versioning;
    using DigitalLearningSolutions.Api.Common;
    using DigitalLearningSolutions.Api.Controllers.V1;
    using DigitalLearningSolutions.Api.Models;
    using DigitalLearningSolutions.Data.DataServices.SelfAssessmentDataService;
    using DigitalLearningSolutions.Data.DataServices.UserDataService;
    using DigitalLearningSolutions.Data.Models.SelfAssessments;
    using DigitalLearningSolutions.Web.Services;
    using FakeItEasy;
    using FluentAssertions;
    using FluentAssertions.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using NUnit.Framework;
    using System.Linq;
    using System.Reflection;
    using System.Security.Claims;

    public class SelfAssessmentControllerTests
    {
        private const int LearningHubAuthId = 1234;
        private const int DelegateUserId = 56;
        private const int SelfAssessmentId = 7;

        private SelfAssessmentController controller = null!;
        private ISelfAssessmentService selfAssessmentService = null!;
        private ISelfAssessmentDataService selfAssessmentDataService = null!;
        private IUserDataService userDataService = null!;

        [SetUp]
        public void SetUp()
        {
            selfAssessmentService = A.Fake<ISelfAssessmentService>();
            selfAssessmentDataService = A.Fake<ISelfAssessmentDataService>();
            userDataService = A.Fake<IUserDataService>();
            controller = new SelfAssessmentController(selfAssessmentService, selfAssessmentDataService, userDataService);
            SetUser(new Claim(ClaimTypes.NameIdentifier, LearningHubAuthId.ToString()));
        }

        [Test]
        public void GetSelfAssessment_returns_ok_with_self_assessment_for_linked_user()
        {
            // Given
            var selfAssessment = new CurrentSelfAssessment { Id = SelfAssessmentId, Name = "Test assessment" };
            A.CallTo(() => userDataService.GetUserIdFromLearningHubAuthId(LearningHubAuthId)).Returns(DelegateUserId);
            A.CallTo(() => selfAssessmentDataService.GetSelfAssessmentForCandidateById(DelegateUserId, SelfAssessmentId))
                .Returns(selfAssessment);

            // When
            var result = controller.GetSelfAssessment(SelfAssessmentId);

            // Then
            var okResult = result.Result.Should().BeOkObjectResult().ValueAs<Result<CurrentSelfAssessment>>();
            okResult.IsSuccess.Should().BeTrue();
            okResult.Value.Should().Be(selfAssessment);
        }

        [Test]
        public void GetSelfAssessment_returns_not_found_when_self_assessment_does_not_exist_for_user()
        {
            // Given
            A.CallTo(() => userDataService.GetUserIdFromLearningHubAuthId(LearningHubAuthId)).Returns(DelegateUserId);
            A.CallTo(() => selfAssessmentDataService.GetSelfAssessmentForCandidateById(DelegateUserId, SelfAssessmentId))
                .Returns(null);

            // When
            var result = controller.GetSelfAssessment(SelfAssessmentId);

            // Then
            result.Result.Should().BeOfType<NotFoundObjectResult>();
        }

        [Test]
        public void GetSelfAssessment_returns_forbidden_when_learning_hub_user_is_not_linked_to_dls()
        {
            // Given
            A.CallTo(() => userDataService.GetUserIdFromLearningHubAuthId(LearningHubAuthId)).Returns(null);

            // When
            var result = controller.GetSelfAssessment(SelfAssessmentId);

            // Then
            result.Result.Should().BeOfType<ObjectResult>()
        .Which.StatusCode.Should().Be(StatusCodes.Status403Forbidden);

            A.CallTo(() => selfAssessmentDataService.GetSelfAssessmentForCandidateById(A<int>._, A<int>._))
                .MustNotHaveHappened();
        }

        [Test]
        public void GetSelfAssessment_returns_unauthorized_when_token_has_no_learning_hub_auth_id()
        {
            // Given
            SetUser(new Claim(ClaimTypes.Email, "someone@example.com"));

            // When
            var result = controller.GetSelfAssessment(SelfAssessmentId);

            // Then
            var unauthorizedResult = result.Result.Should().BeOfType<UnauthorizedObjectResult>().Subject;
            var error = unauthorizedResult.Value.Should().BeOfType<Result<CurrentSelfAssessment>>().Subject;
            error.IsSuccess.Should().BeFalse();
            error.ErrorCode.Should().Be("401");
            A.CallTo(() => userDataService.GetUserIdFromLearningHubAuthId(A<int>._)).MustNotHaveHappened();
            A.CallTo(() => selfAssessmentDataService.GetSelfAssessmentForCandidateById(A<int>._, A<int>._))
                .MustNotHaveHappened();
        }

        [Test]
        public void SelfAssessmentController_requires_authorization()
        {
            // Then
            typeof(SelfAssessmentController).GetCustomAttribute<AuthorizeAttribute>().Should().NotBeNull();
            typeof(SelfAssessmentController).GetMethod(nameof(SelfAssessmentController.GetSelfAssessment))!
                .GetCustomAttribute<AllowAnonymousAttribute>().Should().BeNull();
        }

        [Test]
        public void SelfAssessmentController_is_version_1()
        {
            // When
            var versions = typeof(SelfAssessmentController)
                .GetCustomAttributes<ApiVersionAttribute>()
                .SelectMany(a => a.Versions);

            // Then
            versions.Should().BeEquivalentTo(new[] { new ApiVersion(1, 0) });
        }

        [Test]
        public void GetSelfAssessments_uses_defaults_and_returns_items_and_total_count()
        {
            // Given
            var items = new[] { new SelfAssessmentListItem { Id = SelfAssessmentId, Name = "Assessment" } };
            A.CallTo(() => userDataService.GetUserIdFromLearningHubAuthId(LearningHubAuthId)).Returns(DelegateUserId);
            A.CallTo(() => selfAssessmentService.GetAllSelfAssessments(
                    null, null, null, null, null, null, null, null, 0, 10, "Name", "Ascending"))
                .Returns((items, 23));

            // When
            var result = controller.GetSelfAssessments();

            // Then
            var response = result.Result.Should().BeOkObjectResult()
                .ValueAs<PagedResponse<SelfAssessmentListItem>>();
            response.Items.Should().BeEquivalentTo(items);
            response.TotalRecords.Should().Be(23);
            response.PageNumber.Should().Be(1);
            response.PageSize.Should().Be(10);
        }

        [Test]
        public void GetSelfAssessments_passes_filters_sorting_and_page_offset_to_service()
        {
            // Given
            A.CallTo(() => userDataService.GetUserIdFromLearningHubAuthId(LearningHubAuthId)).Returns(DelegateUserId);
            A.CallTo(() => selfAssessmentService.GetAllSelfAssessments(
                    "care", 4, true, 2, false, true, 7, false, 20, 10, "CreatedDate", "Descending"))
                .Returns((Enumerable.Empty<SelfAssessmentListItem>(), 31));

            // When
            var result = controller.GetSelfAssessments(
                "care", 4, true, 2, false, true, 7, false, "CreatedDate", "Descending", 3, 10);

            // Then
            var response = result.Result.Should().BeOkObjectResult()
                .ValueAs<PagedResponse<SelfAssessmentListItem>>();
            response.TotalRecords.Should().Be(31);
            response.PageNumber.Should().Be(3);
            response.PageSize.Should().Be(10);
            A.CallTo(() => selfAssessmentService.GetAllSelfAssessments(
                    "care", 4, true, 2, false, true, 7, false, 20, 10, "CreatedDate", "Descending"))
                .MustHaveHappenedOnceExactly();
        }

        [Test]
        public void GetSelfAssessments_returns_unauthorized_without_learning_hub_auth_id()
        {
            // Given
            SetUser(new Claim(ClaimTypes.Email, "someone@example.com"));

            // When
            var result = controller.GetSelfAssessments();

            // Then
            result.Result.Should().BeOfType<UnauthorizedResult>();
            A.CallTo(() => selfAssessmentService.GetAllSelfAssessments(
                    A<string?>._, A<int?>._, A<bool?>._, A<int?>._, A<bool?>._, A<bool?>._,
                    A<int?>._, A<bool?>._, A<int>._, A<int>._, A<string?>._, A<string?>._))
                .MustNotHaveHappened();
        }

        [Test]
        public void GetSelfAssessments_returns_forbidden_when_user_is_not_linked()
        {
            // Given
            A.CallTo(() => userDataService.GetUserIdFromLearningHubAuthId(LearningHubAuthId)).Returns(null);

            // When
            var result = controller.GetSelfAssessments();

            // Then
            result.Result.Should().BeOfType<ForbidResult>();
            A.CallTo(() => selfAssessmentService.GetAllSelfAssessments(
                    A<string?>._, A<int?>._, A<bool?>._, A<int?>._, A<bool?>._, A<bool?>._,
                    A<int?>._, A<bool?>._, A<int>._, A<int>._, A<string?>._, A<string?>._))
                .MustNotHaveHappened();
        }

        private void SetUser(params Claim[] claims)
        {
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(claims, "Bearer")),
                },
            };
        }
    }
}
