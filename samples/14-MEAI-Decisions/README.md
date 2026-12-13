# Microsoft.Extensions.AI typed decisions

This example adapts a shared decision client to the experimental
Microsoft.Extensions.AI `IDecisionClient`, registers it with dependency
injection and logging, and returns a typed result with Choice, Assess, and Score.

## Run offline

```powershell
dotnet run --project samples\14-MEAI-Decisions -- --offline
```

Offline results are synthetic and do not call a model or network service.

## Run with Ollama

Start Ollama v0.35.0 or later and install a System One decision model:

```powershell
ollama pull nimble
dotnet run --project samples\14-MEAI-Decisions -- --model nimble --endpoint http://localhost:11434/
```

The application sends the synthetic sample ticket to the configured endpoint.
Real results depend on the model. The adapter sends one native request per
question, sequentially. The score is an expected zero-based level index, not
a guarantee of correctness.

The `MEAI001` warning is suppressed only in this sample because the
Microsoft.Extensions.AI decision API is experimental. See the
[integration guide](../../docs/microsoft-extensions-ai.md#microsoftextensionsai-idecisionclient-experimental)
for supported inputs, ownership, and limitations.
