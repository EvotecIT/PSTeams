# MessageX architecture

## Ownership

MessageX is a set of provider-native libraries connected by a small shared operational core.

| Owner | Responsibility | Does not own |
| --- | --- | --- |
| `MessageX.Core` | Shared message card, destination contract, broadcast, results, references, capabilities, errors, bounded data, HTTP policy | Provider payloads or routing |
| `MessageX.Teams` | Workflow messages and Teams Adaptive Cards | Microsoft Graph administration and connector delivery |
| `MessageX.Slack` | Webhooks, Web API, Block Kit, files, interaction continuation | OAuth installation hosting or Socket Mode |
| `MessageX.Discord` | Webhooks, bot REST, embeds, attachments, components, interaction continuation | Gateway sessions |
| `MessageX.Hosting` | Routes, acknowledgements, dispatch, replay, retries, durable records | Provider authentication details |
| Provider hosting packages | Request verification and native-to-shared projection | General queue or persistence engines |
| `MessageX.Persistence.DbaClientX` | MessageX schema and DbaClientX adapter | SQL/SQLite provider infrastructure |
| `MessageX.PowerShell` | Parameters, pipeline behavior, `ShouldProcess`, typed output | Provider protocol behavior |

GraphEssentialsX owns Microsoft Graph authentication, paging, Teams collaboration administration, and governed writes. PowerForge/PSPublishModule owns build, packaging, signing, and publication behavior.

## Data boundaries

Durable records may contain routing coordinates, provider event identifiers, bounded provider data, and non-secret installation identifiers. They must not contain:

- Slack response URLs or trigger IDs;
- Discord interaction tokens;
- Teams, Slack, or Discord webhook URLs;
- bot tokens, signing secrets, private keys, authorization headers, or refresh tokens;
- unbounded raw request or response bodies.

Verified receive adapters create transient contexts for operations that must happen during the current process lifetime. Durable codecs replace those contexts with an explicitly unavailable value.

## Delivery flow

```text
PowerShell / C# consumer
        |
        v
provider-native request and target
        |
        v
TeamsClient, SlackClient, or DiscordClient
        |
        v
bounded HTTP transport -> typed result + durable reference
```

Inbound hosting uses a separate flow:

```text
raw provider request
        |
        v
verify signature/token before dispatch
        |
        v
provider-native event + shared route/envelope
        |
        +--> synchronous response when the provider contract requires it
        |
        `--> bounded queue / durable store / retry / dead letter
```

## Rich-content rule

`MessageCard` in `MessageX.Core` is the one shared content model. It covers what every provider can show well: severity, title, text, facts, links, an image, a footer, and a time. `MessageCard.Prepare` applies one set of limits, and each provider package owns a renderer that turns the prepared card into its native message. All shared text is literal; renderers escape provider markup.

Adaptive Cards, Slack Block Kit, and Discord components evolve independently, so layout and interaction stay in the provider-native types. Add a property to `MessageCard` only when all providers can render it well.

`IMessageDestination` is the extension point for products and for new providers. A provider that implements it works with `MessageBroadcaster` and `Send-Message` without changes to either. `Capabilities` says whether a destination can also reply to, update, or delete a message.

## Client rule

Each provider has one public client for every outbound operation. The classes behind it are internal. A client without a connection can only use webhooks; a client with a connection can also act as the bot. Clients created without options share one HTTP connection pool.

A request is repeated only after HTTP 429, when the provider says how long to wait and the wait fits the timeout. Other failures are returned, because the message may already have been delivered.

## Runtime rule

The PowerShell module targets .NET Framework 4.7.2 for Windows PowerShell 5.1 and .NET 8 for PowerShell 7. Reusable provider libraries also target .NET 10 where their separate consumers need it. ASP.NET Core and persistence packages target modern .NET only. New APIs must compile warning-free on every target declared by their owning project.

The `0.1.0` provider packages are not marked trim-safe or Native AOT compatible. Their provider JSON renderers currently use reflection-based `System.Text.Json` metadata. A source-generated serialization context and a runnable trimmed/AOT consumer are required before either capability can be advertised.

## Dependency rule

Consumers reference the smallest required package. Provider packages do not reference each other. Hosting is split so notification-only consumers do not inherit ASP.NET Core or persistence dependencies. Database-provider behavior routes through DbaClientX.

## Release-state rule

Local source, staged packages, public packages, and installed modules are separate states. A source build does not prove package contents; a staged package does not prove public availability; a public package does not prove a consumer has upgraded.
