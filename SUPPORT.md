# MessageX support policy

## Candidate support matrix

| Surface | Supported in the current source |
| --- | --- |
| Windows PowerShell | 5.1 through .NET Framework 4.7.2 binary cmdlets |
| PowerShell | Supported PowerShell 7 runtimes on Windows, Linux, and macOS through modern binaries |
| .NET | .NET Framework 4.7.2, .NET 8, and .NET 10 where declared by the package |
| Trimming / Native AOT | Not supported in `0.x`; use the standard JIT runtime |
| Teams notification | Power Automate / Teams Workflow URLs, send-only Adaptive Cards with link, show/hide, and nested-card buttons |
| Shared card | `Send-Message` and `MessageCard` through every supported Teams, Slack, and Discord send route |
| Teams application receive | Verified ASP.NET Core activity/card-action endpoint |
| Slack notification | Official incoming webhook and bot Web API |
| Slack receive | Signed HTTP Events API and Interactivity requests |
| Discord notification | Official incoming webhook and bot REST API v10 |
| Discord receive | Signed HTTP interactions |

Published packages can lag behind the source. See the release status in [README.md](README.md).

Native AOT toolchain smoke tests pass, but a provider-serialization consumer emits trim/AOT warnings and fails when reflection-based JSON serialization is disabled. MessageX will not set `IsTrimmable` or `IsAotCompatible` until source-generated JSON metadata and an executable consumer test pass.

## Required credentials and permissions

- Treat every webhook URL as a credential even when it looks like an ordinary URI.
- Slack bot file upload requires `files:write`; message and interaction permissions depend on the operations enabled for the installation.
- Discord bot permissions and intents are installation-specific. HTTP interactions do not require a Gateway connection.
- Teams Workflow capabilities depend on how the flow was configured. The URL itself remains send-only; channel file upload, message replies, and interactive card submissions are unsupported in the first release.

Use the least privilege that satisfies the selected feature. Keep credentials in a secret store or process environment and rotate any value that was disclosed in logs, scripts, issues, or commits.

## Supported receive transports

Verified HTTP receive is the supported preview transport. Slack Socket Mode and the Discord Gateway are deferred until reconnect, heartbeat, resume, shutdown, and health behavior have dedicated tests and operational proof.

## Security reports

Do not open a public issue containing tokens, webhook URLs, private keys, raw authorization headers, or exploitable tenant data. Use the repository's private security-reporting channel when available.

## Bug reports

Useful reports include:

- the MessageX package or module version and its source;
- runtime and operating system;
- provider operation and safe target type;
- classified error, HTTP status, provider code, correlation ID, and retry delay;
- a minimal redacted request model or reproduction;
- whether the behavior occurs in source, staged artifact, public package, or installed module.

Do not include raw response bodies unless they have been reviewed and redacted.

## Compatibility

Provider identifiers and durable message references are opaque. Do not parse them in consumers. Public breaking changes may occur during `0.x` previews and will be documented. MessageX has no PSTeams or PSDiscord compatibility aliases or wrappers. Legacy Office 365 connector URLs are retired by Microsoft and are not a supported send transport.
