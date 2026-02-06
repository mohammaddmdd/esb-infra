using Microsoft.AspNetCore.Authentication;
// usingها
using System.Text.Encodings.Web;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.Handlers;
// Handler
public class MultiAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
	public MultiAuthHandler(
		IOptionsMonitor<AuthenticationSchemeOptions> options,
		ILoggerFactory logger,
		UrlEncoder encoder,
		ISystemClock clock) : base(options, logger, encoder, clock)
	{
	}

	protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
	{
		var schemesToTry = new[] { "SSOJwt", "LocalJwt" };

		foreach (var scheme in schemesToTry)
		{
			var result = await Context.AuthenticateAsync(scheme);
			if (result?.Succeeded == true)
				return AuthenticateResult.Success(result.Ticket);
		}

		return AuthenticateResult.Fail("No valid JWT found.");
	}

	protected override Task HandleChallengeAsync(AuthenticationProperties properties)
	{
		return Context.ChallengeAsync("LocalJwt", properties);
	}

	protected override Task HandleForbiddenAsync(AuthenticationProperties properties)
	{
		return Context.ForbidAsync("LocalJwt", properties);
	}
}
