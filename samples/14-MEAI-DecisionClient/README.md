# Microsoft.Extensions.AI decision client

The Jev provider-neutral adapter can be exposed as the experimental
Microsoft.Extensions.AI `IDecisionClient`. This sample registers the adapter
with dependency injection and logging, then uses a typed definition with
choice and binary questions.

```powershell
dotnet run --project samples\14-MEAI-DecisionClient -- --offline
```

The offline result uses synthetic fixtures, not a model. For live calls,
configure [user secrets](../../docs/configuration.md) and omit `--offline`.
Live Jev compatibility is unverified and calls may be billed. See the
[adapter documentation](../../docs/microsoft-extensions-ai.md#microsoftextensionsai-idecisionclient-experimental)
for supported inputs and limitations.
