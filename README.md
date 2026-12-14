# Pattern Recognition

Recovers distorted 10×10 patterns with a Hopfield network and zero-temperature Metropolis sweeps.

> Work in progress: the recognition library is ready; the desktop interface is next.

| Folder | Contents |
|---|---|
| `src/PatternRecognition.Core` | The recognition algorithm |
| `tests/PatternRecognition.Tests` | Automated tests, including a comparison with the original application |
| `tools/LegacyRecorder` | Records reference results from the original code |
| `legacy` | The original Windows Forms application |

## Build and test

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```
dotnet test -c Release
```