# Pattern Recognition

A small neural network that repairs damaged pictures. It stores five 10×10 patterns (B, H, C, A and a robot), takes a distorted copy of one, and recovers the original step by step while you watch.

**[Try it in your browser](https://atifali-developer.github.io/PatternRecognition/)** (works on phones too)

[![Build and test](https://github.com/AtifAli-developer/PatternRecognition/actions/workflows/ci.yml/badge.svg)](https://github.com/AtifAli-developer/PatternRecognition/actions/workflows/ci.yml)

It is a [Hopfield network](https://en.wikipedia.org/wiki/Hopfield_network) that uses Metropolis sweeps, written in C# and .NET 10. There is a Windows desktop app and a web app that also works on phones. Both use the same recognition library.

![The desktop app after recovering a distorted letter A](docs/images/desktop.png)

<p>
  <img src="docs/images/phone.png" width="260" alt="The web app on a phone in light mode">
  <img src="docs/images/phone-dark.png" width="260" alt="The web app on a phone in dark mode">
</p>

## How it works

1. **Store.** Every pair of cells gets a weight that records whether the two cells match in the stored patterns.
2. **Distort.** Randomly chosen cells get a random value.
3. **Recover.** A sweep tries to flip each cell once and keeps a flip only if it lowers the network's energy. The stored patterns have low energy, so the picture is pulled back towards one of them.
4. **Identify.** The result is compared with all five stored patterns.

Only flips that lower the energy are kept, so this is the Metropolis algorithm at zero temperature. Most patterns settle in the first sweep.

## Accuracy

Averages over 5,000 runs per row (1,000 for each pattern) with three sweeps. "Noise" is the number of random picks; a picked cell may keep its old value.

| Noise | Wrong cells before | Wrong cells after | Fully recovered | Identified after recovery | Identified directly |
|---:|---:|---:|---:|---:|---:|
| 10 | 4.8 | 0.3 | 85% | 100.0% | 100.0% |
| 20 | 9.0 | 0.8 | 71% | 100.0% | 100.0% |
| 40 | 16.5 | 2.1 | 46% | 100.0% | 100.0% |
| 60 | 22.5 | 4.0 | 28% | 99.5% | 99.9% |
| 80 | 27.5 | 7.0 | 15% | 97.1% | 99.5% |
| 100 | 31.6 | 10.7 | 8% | 91.6% | 97.0% |

The network's strength is repairing the picture. If you only need the name of the pattern, comparing the distorted picture directly with the stored ones (last column) works slightly better at high noise.

## Run it

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download), then:

```
# Web app: open http://localhost:5223
dotnet run -c Release --project src/PatternRecognition.Web

# Desktop app (Windows only)
dotnet run -c Release --project src/PatternRecognition.App

# Tests
dotnet test tests/PatternRecognition.Tests -c Release

# Accuracy table
dotnet run -c Release --project tools/AccuracyReport
```

## Project structure

| Folder | Contents |
|---|---|
| `src/PatternRecognition.Core` | The recognition algorithm, with no user interface code |
| `src/PatternRecognition.ViewModels` | Screen logic shared by both apps |
| `src/PatternRecognition.App` | Windows desktop app (WPF) |
| `src/PatternRecognition.Web` | Web app (Blazor WebAssembly) |
| `tests/PatternRecognition.Tests` | Automated tests |
| `tools/AccuracyReport` | Prints the accuracy table above |
| `tools/LegacyRecorder` | Records reference results from the original program |
| `legacy` | The original Windows Forms program |

## From the original to this version

This project began in 2019 as a Windows Forms program, which is kept unchanged in [`legacy`](legacy). To modernize it without changing its behavior, I recorded 240 runs of the original code with fixed random seeds. The tests check that the new library reproduces every weight, cell and energy value in them.

## License

[MIT](LICENSE)
