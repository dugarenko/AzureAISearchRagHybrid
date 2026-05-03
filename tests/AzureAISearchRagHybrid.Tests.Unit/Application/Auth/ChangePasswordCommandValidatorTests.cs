using AzureAISearchRagHybrid.Application.Auth.Commands;
using AzureAISearchRagHybrid.Localization.Resources;
using Microsoft.Extensions.Localization;
using Moq;

namespace AzureAISearchRagHybrid.Tests.Unit.Application.Auth;

public partial class ChangePasswordCommandValidatorTests
{
	private readonly ChangePasswordCommandValidator _validator;

	public ChangePasswordCommandValidatorTests()
	{
		var localizerMock = new Mock<IStringLocalizer<ValidationMessages>>();
		localizerMock
			.Setup(l => l[It.IsAny<string>()])
			.Returns((string name) => new LocalizedString(name, name));
		localizerMock
			.Setup(l => l[It.IsAny<string>(), It.IsAny<object[]>()])
			.Returns((string name, object[] _) => new LocalizedString(name, name));

		_validator = new ChangePasswordCommandValidator(localizerMock.Object);
	}

	private static ChangePasswordCommand Build(
		string current = "OldPass1",
		string newPass = "NewPass1") =>
		new(UserId: 1, CurrentPassword: current, NewPassword: newPass);
}
