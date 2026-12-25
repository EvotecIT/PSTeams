# MessageX roadmap

This roadmap tracks the next release, not the history of the migration. Completed migration notes belong in Git and pull requests rather than an ever-growing checklist.

## Release objective

Release `0.2.0` of the MessageX package set together with the first MessageX PowerShell module, proven against the supported providers from clean environments.

The `0.1.0` NuGet packages were published on 10 December 2026, before the live checks below were completed. The PowerShell module, tag, and GitHub release were not published. The gates below apply to `0.2.0`.

## Next steps

- [x] One shared card, named destinations, and `Send-Message` for Teams, Slack, and Discord.
- [x] One client per provider, typed Teams options, and replies, updates, and deletion for shared cards.
- [x] Teams tables and show/toggle actions, and a retry when a provider limits the rate.
- [x] Modern provider content: Teams charts, gauges, code blocks, and badges; Slack charts, Markdown, menus, and pickers; Discord layouts, server menus, and forum posts.
- [x] Mentions, tables, files, and ready-made alert, report, and release cards on every provider.
- [x] Everyday messaging: Slack direct messages by email address, scheduled messages, and messages for one member; Discord polls, threads, and silent messages.
- [x] Teams bot: channel threads, direct messages, replies, updates, deletion, input fields, and approvals.
- [x] Approvals on shared cards for every provider, and a digest card.
- [x] Reference images for all ready-made cards.
- [ ] Live verification and the coordinated `0.2.0` release.
- [ ] Use MessageX in DomainDetective, then TestimoX, through `IMessageDestination`.
- [ ] Final PSTeams and PSDiscord releases that point to MessageX.

## Implemented

- Shared `MessageCard` with a renderer in each provider package, `IMessageDestination`, and `MessageBroadcaster`.
- Approval buttons on shared cards with one decision type for Teams, Slack, and Discord, and ready-made alert, report, release, and digest cards.
- Provider-neutral delivery results, references, capabilities, error classification, HTTP configuration, and bounded provider data.
- Teams Workflow delivery and typed Adaptive Card composition with tables, charts, gauges, code blocks, badges, links, show/hide, and nested cards.
- Teams bot messages to channels, chats, and people, with replies, updates, deletion, input fields, and card refresh.
- Verified Teams app HTTP activities and Adaptive Card action dispatch through durable hosting contracts.
- Slack incoming-webhook and bot Web API send, reply, update, delete, reactions, and conversation resolution.
- Slack Block Kit sections, dividers, headers, context, tables, charts, Markdown, actions, buttons, menus, date pickers, inputs, and `views.open`.
- Slack user lookup by email address, scheduled messages, and messages for one channel member.
- Slack external file upload through `files.getUploadURLExternal` and `files.completeUploadExternal`.
- Verified Slack Events API, commands, block actions, shortcuts, and view submissions.
- Safe transient Slack response URL handling that is excluded from durable storage.
- Discord incoming-webhook and bot REST send, replies, reads, updates, deletes, reactions, embeds, and attachments.
- Discord polls with results, threads, and silent messages.
- Discord layouts (Components V2) and forum posts through bots and webhooks.
- Discord buttons, string and server menus, modal text inputs, commands, components, autocomplete, and modal submissions.
- Discord interaction follow-up, original-response update/delete, and follow-up lifecycle with explicit token expiry.
- Shared routing, acknowledgement deadlines, bounded synchronous dispatch, deduplication, retries, dead-letter behavior, health state, and DbaClientX persistence.
- Compiled PowerShell cmdlets and provider-native builders over the C# libraries.
- .NET Framework 4.7.2 and .NET 8 module builds; .NET 10 remains on justified library targets.

## Verified candidate baseline

- The provider libraries, hosting packages, persistence adapter, and compiled PowerShell surface are merged on `main` with exact-head CI and review feedback settled.
- Release builds and the complete contract suites pass on the supported Windows, Linux, .NET, and PowerShell lanes.
- All NuGet packages and the MessageX module have been built into isolated staging locations with publication and signing disabled.
- Package metadata, contents, dependencies, generated command documentation, clean C# consumers, and representative PowerShell commands have been validated from staged artifacts.
- Security, public API, dependency, package-content, and independent code reviews are complete for the merged candidate.
- Trim/Native AOT analysis is documented as a supported-boundary limitation until provider serialization uses source-generated JSON metadata.

## Prove delivery before enabling automation

Complete the supported provider and package proof before enabling release announcements. Start with a small test project or one narrowly scoped PSPublishModule release event. Broader monitoring consumers follow after this pilot.

- [ ] Complete local provider regressions, staged-package consumers, module imports, and supported-runtime tests.
- [ ] Complete the designated live provider matrix below using disposable test destinations.
- [ ] Select the pilot repository and record its release event, destination IDs, credential references, and owner.
- [ ] Implement the pilot using staged MessageX packages. Keep release readiness in PowerForge, transport in MessageX, and persistence through DbaClientX.
- [ ] Prove duplicate suppression, provider backoff, restart, ambiguous delivery, correction/edit behavior, and partial destination failure before enabling announcements.
- [ ] Settle the MessageX and pilot changes through their CI and review gates without publishing packages.

## Freeze the signed verification candidate

Complete the release decisions and freeze the exact candidate before mandatory verification begins. Every subsequent gate applies to this signed candidate, not an earlier staging build.

- [x] Use `MessageX.*` provider packages and a separate `MessageX` PowerShell module; do not add PSTeams or PSDiscord compatibility wrappers.
- [x] Name the GitHub repository `MessageX`. Links to `EvotecIT/PSTeams` redirect to it.
- [ ] Set the version to `0.2.0` and confirm that it is available on NuGet.org and PowerShell Gallery.
- [ ] Freeze accepted exact MessageX and selected pilot commits for the complete verification and release operation.
- [ ] Rebuild the complete NuGet and PowerShell candidate from the frozen MessageX commit using the intended public three-part PowerForge/PSPublishModule version.
- [ ] Enable signing only with the intended release certificate; verify signatures, package contents, repository metadata, and SHA-256 hashes.
- [ ] Create one content-addressed verification manifest that binds all frozen commits, public versions, package files, module files, signatures, hashes, build-tool versions, and the exact configuration used to produce them.
- [ ] Give the manifest a candidate ID derived from its digest. Record every CI, review, live, clean-consumer, and downstream evidence item against that candidate ID and its exact test inputs.
- [ ] Configure publication to fail when a target NuGet version, PowerShell Gallery version, Git tag, or GitHub release already exists; unconditional duplicate skipping or tag replacement is not allowed for a coordinated release.
- [ ] Replace the independent or timestamp-based GitHub publisher paths with one dry-run coordinated plan whose version-derived tag targets the frozen MessageX commit and whose single release contains only the manifest-authorized NuGet and MessageX artifacts. Keep every upload and GitHub publication switch disabled while building and verifying the candidate.

The verification manifest is immutable after it is generated. Any source, dependency, build, signing, package-content, deployment-configuration, manifest-input, or pilot source change creates a new candidate ID and invalidates all prior mandatory evidence. Freeze, sign, and record the replacement candidate in a new manifest, then rerun every mandatory CI, review, live, clean-consumer, and downstream verification gate. Evidence is never copied or reassigned between candidate IDs.

## Mandatory live verification before publication

These checks are release blockers and must exercise the exact signed verification candidate. Run them only against the designated test installations with credentials supplied through approved secret storage. Missing credentials or an unavailable test environment keeps the candidate unpublished; it does not turn live verification into an optional gate.

- [ ] Teams Workflow notifications with webhook-supported Adaptive Cards in the designated test tenant. Verify both HTTP acceptance and the resulting Workflow run and channel message. Legacy Office 365 connector URLs are retired and are outside live support.
- [ ] Authenticated Teams app HTTP activity and Adaptive Card action through the real test installation, endpoint route, request verification, routing, and action dispatch path.
- [ ] Slack incoming-webhook notification plus bot send, reply, update, delete, reaction, conversation resolution, external file upload, button response, and modal open in the designated test workspace.
- [ ] Verified Slack Events API event, slash command, block action, shortcut, and view submission through request verification, acknowledgement, routing, and dispatch.
- [ ] Discord incoming-webhook notification plus bot send, reply, read, update, delete, reaction, attachment, and follow-up lifecycle in the designated test guild.
- [ ] Verified Discord command, component, autocomplete, and modal submission through request verification, acknowledgement, routing, and dispatch.
- [ ] Provider content: Teams charts, gauges, code blocks, and badges through a Workflow; Slack charts and Markdown through a webhook and a bot; Discord layouts and forum posts through both, including whether webhooks accept files in a layout.
- [ ] Everyday messaging: Slack user lookup, direct messages, scheduled messages with listing and cancellation by listed identifier, and messages for one member; Discord polls through a bot and a webhook, poll closing and results, silent messages, and threads with and without a message.
- [ ] Teams bot: a new channel message, a reply in its thread, a direct message, an update, and deletion; card refresh; and the error when the Teams app is not installed.
- [ ] Approvals: a shared card in Teams, Slack, and Discord, the update shown to everyone, and the answer shown to the person in Teams; in Slack, that the comment arrives together with the button.
- [ ] Verify negative authentication, scope/permission, expiry, replay, and rate-limit behavior without exposing response bodies or secrets.
- [ ] Clean all test messages, files, views, and other artifacts that the provider allows us to remove.

## Mandatory clean-consumer verification before publication

Use clean environments with no repository-relative source, shared MessageX package cache, or previously installed candidate module. Restore into isolated package locations with cache reuse disabled, and install the module into an isolated module path.

- [ ] Restore and build representative C# notification and hosting consumers using only the signed staged NuGet feed.
- [ ] Run those consumers for every supported C# runtime family; verify host startup, actual loaded assembly locations, versions, and hashes, plus one provider-neutral dispatch path.
- [ ] Install the signed staged MessageX module and import it in Windows PowerShell 5.1 and supported PowerShell 7 environments.
- [ ] Exercise representative Teams, Slack, and Discord composition and delivery commands through the installed signed module.
- [ ] Confirm the consumers and module resolve only the frozen package/module versions recorded in the artifact manifest.

## Mandatory downstream verification before publication

The selected announcement pilot must consume the signed verification packages from the staged feed, never repository-relative source shortcuts. The pilot proves that the public boundaries work for real consumers before the first release.

- [ ] Validate incident, recovery, aggregation, suppression, restart, backpressure, and duplicate-delivery behavior.
- [ ] Validate burst handling, cancellation, throttling, restart, and partial multi-target failure.
- [ ] Rebuild the frozen selected pilot commits from clean environments using only the signed staged package feed.
- [ ] Confirm the pilot resolves the exact MessageX versions and hashes recorded in the artifact manifest.

Keep the pilot source commits frozen. During coordinated publication, rebuild them with an isolated restore configuration, empty package cache, and package location that expose only NuGet.org and the exact authorized versions. Persist normal public-feed configuration in downstream branches only after the coordinated release completes.

## Publication authorization

The 29 October 2026 MessageX brief authorizes the later release operation once the exact signed candidate passes every mandatory gate above. Wave 1 does not publish anything.

- [ ] Confirm the artifact manifest's frozen commits, versions, signatures, and hashes match every signed staged artifact and completed mandatory gate.
- [ ] Confirm NuGet, PowerShell Gallery, and GitHub credentials and produce a dry-run publication plan without uploading anything.
- [ ] Obtain explicit authorization for this exact commit, version set, artifact manifest, and coordinated release operation.

## Coordinated publication

The MessageX NuGet packages, rebuilt MessageX module, exact-commit tag, and GitHub release are one release unit. Dependency order is internal sequencing, not permission to leave a partial release as the supported state. Do not begin this section until every candidate-freeze, mandatory-verification, and authorization item above is complete.

- [ ] Reconfirm the accepted commits, candidate ID, manifest digest, signatures, hashes, target-version absence, credentials, and explicit release authorization immediately before upload.
- [ ] Use only the files named in the authorized manifest as publisher inputs; abort if any local file hash or signer differs.
- [ ] Publish the complete MessageX NuGet set in dependency order with duplicate skipping disabled. Download every package from NuGet.org, verify the author and repository signatures, compare the immutable payload entries, dependencies, and repository commit with the authorized manifest, and record the repository-signed archive digest separately; do not compare the rewritten public `.nupkg` byte-for-byte with its pre-upload archive hash.
- [ ] Rebuild and run the clean C# consumers and frozen downstream pilots using only NuGet.org and the exact public MessageX versions. Confirm their resolved payload identities match the authorized manifest before publishing the PowerShell module or GitHub release.
- [ ] Publish the matching MessageX module to PowerShell Gallery in that same guarded release operation. Download it into clean Windows PowerShell 5.1 and PowerShell 7 environments, then verify its file hashes, manifest metadata, Authenticode signer, import, and representative commands against the authorized manifest.
- [ ] Only after both public-feed verification gates pass, create the exact-commit tag and visible GitHub prerelease with generated release notes and the verified release artifacts. Do not enable the GitHub publication step earlier in the operation.
- [ ] Record the final versions, frozen commits, candidate payload hashes, author signatures, public archive digests and repository signatures, feed URLs, and verification results in the GitHub release.

If any upload or public verification fails, stop the release operation, record the partial public state outside a visible GitHub release, and resolve it before announcing the release. Never overwrite, delete, or reuse an already-public version as recovery; create a new version, candidate ID, manifest, and complete verification run when replacement artifacts are required. NuGet and PowerShell Gallery publication is not transactionally atomic, so the guarded operation and post-upload verification are the fail-closed boundary.

GitHub Releases and generated release notes are the release-history source of truth. Before declaring that history complete, backfill the missing `0.1.0` through `0.6.0` notes from Git history under explicit release authorization. This repository does not maintain a duplicate changelog file.

## Deferred platform work

The packages intentionally use verified HTTP receive paths. These items require their own transport lifecycle and operational evidence:

- [ ] Slack Socket Mode: rotating URLs, envelope acknowledgement, reconnect overlap, health, and backpressure.
- [ ] Discord Gateway: discovery, intents, identify, heartbeat, sequence tracking, resume, invalid sessions, and graceful shutdown.
- [ ] Teams bot installation events, so that applications learn where the bot was added or removed.
- [ ] Multi-tenant Slack OAuth installation and token-rotation service contracts.
- [ ] Additional Block Kit and Discord Components V2 elements driven by real consumers, such as Slack cards and Discord modal choices.
- [ ] A thin `MessageX.Teams.Graph` adapter after GraphEssentialsX is packaged and a consumer needs it.
- [ ] Source-generated provider JSON contexts plus runnable trimmed and Native AOT consumers before setting `IsTrimmable` or `IsAotCompatible`.

Realtime transports are optional packages or opt-in host features. They must not become hidden background behavior in the basic notification clients.

## Definition of done

The candidate is ready to request publication only when the staged NuGet and PowerShell artifacts are reproducible and signed, clean consumers and downstream pilots pass, mandatory live-provider verification passes, the supported runtime matrix is truthful, security/API/package review is settled, exact-head CI is green, and every first-preview gap is complete. Items under deferred platform work remain outside the first preview only when public documentation states that boundary clearly.

Publication readiness is not publication authority. After the candidate reaches this definition of done, obtain explicit authorization and execute the NuGet, PowerShell Gallery, tag, and GitHub release steps as one coordinated release operation.
