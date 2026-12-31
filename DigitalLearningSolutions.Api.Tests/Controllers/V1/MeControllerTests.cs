namespace DigitalLearningSolutions.Api.Tests.Controllers.V1
{
    using Asp.Versioning;
    using DigitalLearningSolutions.Api.Common;
    using DigitalLearningSolutions.Api.Controllers.V1;
    using DigitalLearningSolutions.Api.Models;
    using DigitalLearningSolutions.Data.DataServices.UserDataService;
    using DigitalLearningSolutions.Data.Models.SelfAssessments;
    using DigitalLearningSolutions.Web.Services;
    using DigitalLearningSolutions.Web.ViewModels.LearningPortal.Current;
    using DocumentFormat.OpenXml.Spreadsheet;
    using FakeItEasy;
    using FluentAssertions;
    using FluentAssertions.AspNetCore.Mvc;
    using FreshdeskApi.Client.CommonModels;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using System.Security.Claims;

    public class MeControllerTests
    {
        private const int LearningHubAuthId = 1234;
        private const int DelegateUserId = 56;
        private const int CentreId = 10;

        private MeController controller = null!;
        private ISelfAssessmentService selfAssessmentService = null!;
        private IUserDataService userDataService = null!;

        [SetUp]
        public void SetUp()
        {
            selfAssessmentService = A.Fake<ISelfAssessmentService>();
            userDataService = A.Fake<IUserDataService>();

            controller = new MeController(
                selfAssessmentService,
                userDataService);

            SetUser(new Claim(
                ClaimTypes.NameIdentifier,
                LearningHubAuthId.ToString()));
        }

        [Test]
        public void GetSelfAssessment_returns_ok_with_paginated_assessments_for_linked_user()
        {
            // Given
            var assessments = new List<CurrentSelfAssessment>
             {
             new() { Id = 1, Name = "Assessment 1" },
             new() { Id = 2, Name = "Assessment 2" }
             };

            A.CallTo(() => userDataService.GetUserIdFromLearningHubAuthId(LearningHubAuthId))
                .Returns(DelegateUserId);

            A.CallTo(() => selfAssessmentService.GetSelfAssessmentsForCandidate(
                    DelegateUserId,
                    CentreId,
                    null,
                    null,
                    "LastAccessed",
                    "Ascending"))
                .Returns(assessments);

            // When
            var result = controller.GetSelfAssessment(CentreId);

            // Then
            var response = result.Result.Should()
                .BeOkObjectResult()
                .ValueAs<PagedResponse<CurrentSelfAssessmentViewModel>>();

            response.Should().NotBeNull();
            response.Items.Should().BeEquivalentTo(
                assessments,
                options => options.ExcludingMissingMembers());

            response.TotalRecords.Should().Be(2);
            response.PageNumber.Should().Be(1);
            response.PageSize.Should().Be(10);
        }

        [Test]
        public void GetSelfAssessment_returns_unauthorized_when_token_has_no_learning_hub_auth_id()
        {
            // Given
            SetUser(new Claim(ClaimTypes.Email, "someone@example.com"));

            // When
            var result = controller.GetSelfAssessment(CentreId);

            // Then
            result.Result.Should().BeOfType<UnauthorizedResult>();

            A.CallTo(() =>
                userDataService.GetUserIdFromLearningHubAuthId(A<int>._))
                .MustNotHaveHappened();

            A.CallTo(() =>
                selfAssessmentService.GetSelfAssessmentsForCandidate(
                    A<int>._,
                    A<int>._,
                    A<int?>._,
                    A<string?>._,
                    A<string>.Ignored,
                    A<string>.Ignored))
                .MustNotHaveHappened();
        }


        [Test]
        public void GetSelfAssessment_returns_forbidden_when_learning_hub_user_is_not_linked_to_dls()
        {
            // Given
            A.CallTo(() => userDataService.GetUserIdFromLearningHubAuthId(LearningHubAuthId))
                .Returns(null);

            // When
            var result = controller.GetSelfAssessment(CentreId);

            // Then
            result.Result.Should().BeOfType<ForbidResult>();

            A.CallTo(() => selfAssessmentService.GetSelfAssessmentsForCandidate(
                    A<int>._,
                    A<int>._,
                    A<int?>._,
                    A<string?>._,
                    A<string>.Ignored,
                    A<string>.Ignored))
                .MustNotHaveHappened();
        }

        [Test]
        public void GetSelfAssessment_returns_not_found_when_no_assessments_exist()
        {
            // Given
            A.CallTo(() => userDataService.GetUserIdFromLearningHubAuthId(LearningHubAuthId))
                .Returns(DelegateUserId);

            A.CallTo(() => selfAssessmentService.GetSelfAssessmentsForCandidate(
                    DelegateUserId,
                    CentreId,
                    null,
                    null,
                    "LastAccessed",
                    "Ascending"))
                .Returns(new List<CurrentSelfAssessment>());

            // When
            var result = controller.GetSelfAssessment(CentreId);

            // Then
            result.Result.Should().BeOfType<NotFoundResult>();

            A.CallTo(() => selfAssessmentService.GetSelfAssessmentsForCandidate(
                    DelegateUserId,
                    CentreId,
                    null,
                    null,
                    "LastAccessed",
                    "Ascending"))
                .MustHaveHappenedOnceExactly();
        }

        [Test]
        public void GetSelfAssessment_returns_paginated_results_using_supplied_pagination_values()
        {
            // Given
            var assessments = Enumerable.Range(1, 5)
                .Select(id => new CurrentSelfAssessment
                {
                    Id = id,
                    Name = $"Assessment {id}"
                })
                .ToList();

            A.CallTo(() =>
                userDataService.GetUserIdFromLearningHubAuthId(LearningHubAuthId))
                .Returns(DelegateUserId);

            A.CallTo(() =>
                selfAssessmentService.GetSelfAssessmentsForCandidate(
                    DelegateUserId,
                    CentreId,
                    null,
                    null,
                    "LastAccessed",
                    "Ascending"))
                .Returns(assessments);

            // When
            var result = controller.GetSelfAssessment(
                CentreId,
                page: 2,
                itemsPerPage: 2);

            // Then
            var pagedResponse = result.Result.Should()
         .BeOkObjectResult()
         .ValueAs<PagedResponse<CurrentSelfAssessmentViewModel>>();

            pagedResponse.Should().NotBeNull();
            pagedResponse.TotalRecords.Should().Be(5);
            pagedResponse.PageNumber.Should().Be(2);
            pagedResponse.PageSize.Should().Be(2);
            pagedResponse.Items.Should().HaveCount(2);
        }

        [Test]
        public void MeController_requires_authorization()
        {
            // Then
            typeof(MeController)
                .GetCustomAttribute<AuthorizeAttribute>()
                .Should().NotBeNull();

            typeof(MeController)
                .GetMethod(nameof(MeController.GetSelfAssessment))!
                .GetCustomAttribute<AllowAnonymousAttribute>()
                .Should().BeNull();
        }

        [Test]
        public void MeController_is_version_1()
        {
            // When
            var versions = typeof(MeController)
                .GetCustomAttributes<ApiVersionAttribute>()
                .SelectMany(a => a.Versions);

            // Then
            versions.Should()
                .BeEquivalentTo(new[] { new ApiVersion(1, 0) });
        }

        private void SetUser(params Claim[] claims)
        {
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(
                        new ClaimsIdentity(claims, "Bearer")),
                },
            };
        }
    }
}
