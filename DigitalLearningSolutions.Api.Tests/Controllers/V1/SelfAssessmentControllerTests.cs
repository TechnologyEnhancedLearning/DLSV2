namespace DigitalLearningSolutions.Api.Tests.Controllers.V1
{
    using Asp.Versioning;
    using DigitalLearningSolutions.Api.Common;
    using DigitalLearningSolutions.Api.Controllers.V1;
    using DigitalLearningSolutions.Data.Models.SelfAssessments;
    using DigitalLearningSolutions.Web.Services;
    using DigitalLearningSolutions.Web.ViewModels.LearningPortal.SelfAssessments;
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

        [SetUp]
        public void SetUp()
        {
            selfAssessmentService = A.Fake<ISelfAssessmentService>();
            controller = new SelfAssessmentController(selfAssessmentService);
            SetUser(new Claim(ClaimTypes.NameIdentifier, LearningHubAuthId.ToString()));
        }

        [Test]
        public void GetSelfAssessment_returns_ok_with_self_assessment_details_and_configuration()
        {
            // Given
            var selfAssessment = new SelfAssessment { Id = SelfAssessmentId, Name = "Test assessment" };
            A.CallTo(() => selfAssessmentService.GetSelfAssessmentById(SelfAssessmentId)).Returns(selfAssessment);

            // When
            var result = controller.GetSelfAssessment(SelfAssessmentId);

            // Then
            var okResult = result.Result.Should()
                .BeOkObjectResult()
                .ValueAs<Result<SelfAssessmentViewModel>>();

            okResult.IsSuccess.Should().BeTrue();
            okResult.Value.Should().NotBeNull();
            okResult.Value.Id.Should().Be(SelfAssessmentId);
            okResult.Value.Name.Should().Be("Test assessment");
        }

        [Test]
        public void GetSelfAssessment_returns_not_found_when_self_assessment_does_not_exist()
        {
            // Given
            A.CallTo(() => selfAssessmentService.GetSelfAssessmentById(SelfAssessmentId)).Returns(null);

            // When
            var result = controller.GetSelfAssessment(SelfAssessmentId);

            // Then
            var notFoundResult = result.Result.Should()
        .BeNotFoundObjectResult()
        .ValueAs<Result<SelfAssessmentViewModel>>();

            notFoundResult.IsSuccess.Should().BeFalse();
            notFoundResult.Error.Should().Be("No self-assessment exists with the specified ID."); 
        }

        [Test]
        public void GetSelfAssessment_returns_unauthorized_when_token_has_no_learning_hub_auth_id()
        {
            // Given
            SetUser(new Claim(ClaimTypes.Email, "someone@example.com"));

            // When
            var result = controller.GetSelfAssessment(SelfAssessmentId);

            // Then
            result.Result.Should().BeOfType<UnauthorizedResult>();
            A.CallTo(() => selfAssessmentService.GetSelfAssessmentById(A<int>._))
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
