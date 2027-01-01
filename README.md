# Double Slit Experiment

A desktop application that shows why light behaves both as a **wave** and as a **particle**.
The user changes the light and the slits and sees the result on the screen in real time.

| | |
|---|---|
| **Course** | Advanced Methods for Solving Computer Science Problems |
| **Professor** | Lect. Mircea Ioan Gabriel |
| **Student** | Haiduc Andrei Ioan |
| **Assignment** | 0 |
| **Technologies** | C#, Windows Forms, .NET Framework 4.7.2, MSTest |
| **Documentation** | [Documentation and user manual (PDF)](docs/Double_Slit_Documentation.pdf) |
| **Download** | [Ready-to-run application](https://github.com/andreihaiduc/advanced-problem-solving-double-slit/releases/latest) |

| | 2 slits | 3 slits |
|---|---|---|
| **Waves** | ![Waves, 2 slits](docs/screenshots/waves_2_slits.png) | ![Waves, 3 slits](docs/screenshots/waves_3_slits.png) |
| **Particles** | ![Particles, 2 slits](docs/screenshots/particles_2_slits.png) | ![Particles, 3 slits](docs/screenshots/particles_3_slits.png) |

## Contents

1. [Features](#features)
2. [How it works](#how-it-works)
3. [Architecture](#architecture)
4. [Project structure](#project-structure)
5. [Validation](#validation)
6. [Installation](#installation)
7. [How to use](#how-to-use)
8. [Tests](#tests)
9. [Code coverage](#code-coverage)
10. [Documentation](#documentation)
11. [Project status](#project-status)

## Features

- **Wave mode:** light waves pass through 2 or 3 slits and interfere.
- **Particle mode:** photons are sent one by one and slowly build the same fringes.
- **Intensity graph:** shows the light on the screen, or the counted photons compared with the wave.
- **Technical data:** wavelength, slit sizes, fringe spacing and number of bright fringes.

| Parameter | Values |
|---|---|
| Number of slits | 2 or 3 |
| Wavelength | 380 - 750 nm |
| Slit width | 10 - 60 px |
| Slit distance | 80 - 160 px |
| Speed | 0.2 - 3 periods/s, or 8 - 120 photons/s |

## How it works

**Waves.** Each slit is replaced by 8 small light sources (Huygens' principle).
For every pixel, the waves from all the sources are added as complex numbers.
The light on the screen is the squared magnitude of this sum.

**Photons.** Each photon lands in a single point. The place is random, but rows with more light
have a bigger chance. After many photons, the fringes appear.

**Fringe spacing.** The value in the technical data is `λ · L / d`, where `λ` is the wavelength,
`L` the distance from the slits to the screen and `d` the distance between the slits.
The wavelength is scaled to pixels, so that the waves are visible.

## Architecture

The application has 3 layers. Each layer uses only the layers below it.

| Layer | Responsibility |
|---|---|
| **UI** | reads the buttons and sliders, draws the image and the graph |
| **Services** | checks the parameters, computes the waves and the photons |
| **Maths** | our own mathematical functions |

What happens when a slider is moved:

```text
Form1 reads the value
  -> Services check it and compute the waves, using our own Maths
  -> the renderers draw the result
```

Each class has a single responsibility. For example, `Form1` only reacts to the user,
`SimulationRenderer` only draws the experiment and `WaveSimulation` only computes the waves.
The Services layer does not know anything about windows, buttons or colors.

The maths layer is written from scratch:

| Class | Content |
|---|---|
| `Maths` | sin (Taylor series), cos, square root (Newton's method), abs, min, max |
| `Complex` | complex numbers: addition, multiplication, division, polar form |
| `RandomGenerator` | random numbers (linear congruential generator) |

## Project structure

```text
Double_Slit_Experiment.slnx
├── Double_Slit_Experiment
│   ├── Program.cs                     starts the application
│   ├── UI
│   │   ├── Form1.cs                   window, buttons and sliders
│   │   ├── SimulationRenderer.cs      draws the waves and the photons
│   │   ├── GraphRenderer.cs           draws the intensity graph
│   │   ├── LightColor.cs              wavelength to color
│   │   └── Themes.cs                  colors and fonts of the window
│   ├── Services
│   │   ├── WaveSimulation.cs          waves and interference
│   │   ├── ParticleSimulation.cs      photons sent one by one
│   │   ├── Photon.cs                  data of one photon
│   │   ├── LightConverter.cs          wavelength to pixels
│   │   └── Validation.cs              allowed values for all parameters
│   └── Maths
│       ├── Maths.cs
│       ├── Complex.cs
│       └── RandomGenerator.cs
├── DoubleSlit.Tests                   one test file for each logic class
├── coverage.runsettings               settings for the code coverage
└── docs
    ├── Double_Slit_Documentation.pdf  documentation and user manual
    ├── coverage                       code coverage report
    └── screenshots
```

## Validation

Wrong values are stopped in 3 places:

1. **Sliders:** the user can only choose values between the allowed limits.
2. **Services and Maths:** the values received from outside are checked. A wrong value is refused
   with a clear message and the simulation keeps the old values.
3. **Window:** an unexpected error is shown in a message box and the application stays open.

The sliders and the simulation use the same limits, written in a single file, `Validation.cs`.

## Installation

### Run the application without Visual Studio

1. Download `Double_Slit_Experiment.zip` from the [latest release](https://github.com/andreihaiduc/advanced-problem-solving-double-slit/releases/latest).
2. Right click the ZIP > **Properties** > **Unblock** (if it appears) > **OK**, then extract it.
3. Double click `Double_Slit_Experiment.exe`. If Windows shows a warning, press **More info > Run anyway**.

It needs Windows 10 or 11 and .NET Framework 4.7.2 or newer, which is usually already installed.

### Build it from the source code

**Requirements**

- Windows 10 or 11
- Visual Studio 2026 with the **.NET desktop development** workload
- .NET Framework 4.7.2 targeting pack (in Visual Studio Installer > Individual components)
- internet connection for the first build (the test packages are downloaded)

**Steps**

1. On the GitHub page press **Code > Download ZIP**.
2. **Before extracting**, right click the ZIP > **Properties** > tick **Unblock** > **OK**. Then extract it.
3. Open `Double_Slit_Experiment.slnx` in Visual Studio. If it asks, press **Trust and Continue**.
4. In Solution Explorer, right click the `Double_Slit_Experiment` project > **Set as Startup Project**.
5. Press **F5**.

If the build fails with *"Couldn't process file ... mark of the web"*, the ZIP was not unblocked.
Delete the extracted folder and repeat step 2.

## How to use

1. Press the red **OFF** button on the light generator. It turns green and the light starts.
2. Choose 2 or 3 slits.
3. Move the sliders with the mouse, the arrow keys or the mouse wheel.
   When a slider is dragged, the new value is applied when the mouse is released.
4. Tick **Particles** to see single photons.
5. **Colors** changes the color of the light, **Reset** starts the experiment again.

The full user manual, with screenshots for each step, is in the [documentation](docs/Double_Slit_Documentation.pdf).

## Tests

The project has 85 tests, written with MSTest: 81 unit tests and 4 integration tests.

| File | Tests | What it checks |
|---|---|---|
| `MathsTests` | 17 | sin, cos, square root, abs, min, max |
| `ComplexTests` | 9 | operations with complex numbers |
| `RandomGeneratorTests` | 3 | the random numbers are between 0 and 1 and evenly spread |
| `ValidationTests` | 24 | wrong values are refused by the Services and Maths classes |
| `LightConverterTests` | 3 | wavelength in nm to pixels |
| `WaveSimulationTests` | 16 | position of the slits, bright and dark fringes, moving light |
| `ParticleSimulationTests` | 9 | all the photons reach the screen and are counted |
| `IntegrationTests` | 4 | the photons draw the same fringes as the waves |

To run them: **Test > Run All Tests** in Visual Studio.

## Code coverage

The coverage is measured on the logic of the application: the **Services** and **Maths** layers.
The window and the drawing (the UI folder) are not included.

| Measure | Result |
|---|---|
| Lines executed by the tests | 427 of 427 (100%) |
| Result shown by Visual Studio (blocks and lines) | 99.5% |

Visual Studio shows a smaller value because it also counts the lines that were only partially executed.

![Code coverage](docs/coverage/coverage.png)

The full report is in `docs/coverage/html/index.html`. Download the project and open it in a browser
to see every line of code.

To measure it again:

1. **Test > Configure Run Settings > Select Solution Wide runsettings File** and choose `coverage.runsettings`.
2. **Test > Analyze Code Coverage for All Tests**.

## Documentation

The full documentation is in [Double_Slit_Documentation.pdf](docs/Double_Slit_Documentation.pdf). It contains:

- the user manual, step by step, with screenshots
- how the simulation works and the formulas behind it
- the architecture, the validation and the tests
- the description of all the functions

## Project status

- [x] Wave simulation
- [x] Particle mode
- [x] Separate layers
- [x] Drawing separated from the window
- [x] Validation of all input data
- [x] Unit and integration tests
- [x] Code coverage report
- [x] Function documentation and user manual
- [x] Release with the ready-to-run application