# MessageX.Core

MessageX.Core contains the small provider-neutral contracts shared by MessageX provider packages. It does not install Teams, Slack, Discord, hosting, or persistence clients.

Use it for:

- safe-to-persist message and conversation references;
- provider capability flags;
- shared delivery-result state;
- classified provider and transport errors;
- focused typed sender contracts;
- an HTTP client that waits and tries again when a provider limits the rate;
- `MessageCard`, a simple card that every provider can render, with optional approval buttons;
- `MessageAlert`, `MessageReport`, `MessageRelease`, and `MessageDigest`, which create ready-made cards;
- `IMessageDestination` and `MessageBroadcaster`, for sending one card to several providers and replying to, updating, or deleting it later.

Provider-native message bodies, targets, authentication, and protocol behavior stay in provider packages such as `MessageX.Teams`.
