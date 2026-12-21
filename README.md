# CI/CD Unit Test Learning Projects

This repository contains five independent .NET 10 console applications and five matching MSTest projects. It is designed for classroom practice with unit testing, integration testing, Visual Studio, and manual Git workflows.

There is intentionally no GitHub Actions workflow in this repository. The build and test commands are kept simple so students can use them locally and create their own CI workflow later.

## Solution structure

```text
CiCdUnitTest.slnx
├── src/
│   ├── Calculator/
│   ├── SchoolManagement/
│   ├── ShoppingCart/
│   ├── BankAccount/
│   └── InventoryManagement/
└── tests/
    ├── Calculator.Tests/
    ├── SchoolManagement.Tests/
    ├── ShoppingCart.Tests/
    ├── BankAccount.Tests/
    └── InventoryManagement.Tests/
```

Each application has a matching test project:

| Application project | Test project |
|---|---|
| `Calculator` | `Calculator.Tests` |
| `SchoolManagement` | `SchoolManagement.Tests` |
| `ShoppingCart` | `ShoppingCart.Tests` |
| `BankAccount` | `BankAccount.Tests` |
| `InventoryManagement` | `InventoryManagement.Tests` |

The `src` and `tests` entries in `CiCdUnitTest.slnx` are solution folders. The same folders also exist physically on disk.

## Requirements

- .NET 10 SDK
- MSTest packages, restored automatically by the project files
- Visual Studio on Windows, or a C#-compatible editor on macOS
- Git, if the project will be pushed to GitHub

Verify the SDK from a terminal:

```bash
dotnet --version
```

The result should be a .NET 10 SDK version.

## Applications

### Calculator

Provides addition, subtraction, multiplication, division, remainder calculation, and calculation history. The console menu is in `Program.cs`; the calculation and history logic are in separate public classes.

```bash
dotnet run --project src/Calculator/Calculator.csproj
```

### SchoolManagement

Stores students, calculates grades, reports pass/fail status, calculates class averages, and supports student searching and removal.

| Marks | Grade | Status |
|---|---|---|
| 80–100 | A | Pass |
| 70–79 | B | Pass |
| 60–69 | C | Pass |
| 50–59 | D | Pass |
| Below 50 | F | Fail |

```bash
dotnet run --project src/SchoolManagement/SchoolManagement.csproj
```

### ShoppingCart

Stores products and cart items, calculates subtotals, applies discounts, updates quantities, removes products, and clears the cart.

```bash
dotnet run --project src/ShoppingCart/ShoppingCart.csproj
```

### BankAccount

Models deposits, withdrawals, transfers, balances, and transaction history. It rejects invalid amounts, overdrafts, and transfers to the same account.

```bash
dotnet run --project src/BankAccount/BankAccount.csproj
```

### InventoryManagement

Stores inventory items, supports stock increases and sales, calculates inventory value, identifies low-stock items, and removes or clears inventory.

```bash
dotnet run --project src/InventoryManagement/InventoryManagement.csproj
```

## Build and test the complete solution

Run these commands from the folder containing `CiCdUnitTest.slnx`:

```bash
dotnet restore CiCdUnitTest.slnx
dotnet build CiCdUnitTest.slnx
dotnet test CiCdUnitTest.slnx
```

Run one test project only:

```bash
dotnet test tests/Calculator.Tests/Calculator.Tests.csproj
```

The current test projects contain both unit tests and integration tests. Integration test classes use the `IntegrationTests` suffix.

## Visual Studio workflow

### Windows

1. Open `CiCdUnitTest.slnx` in Visual Studio.
2. Allow Visual Studio to restore the NuGet packages.
3. Select `Build`, then `Build Solution`.
4. Open `Test`, then `Test Explorer`.
5. Select `Run All`.
6. Use Test Explorer filters to run one project, class, or method.

### macOS

Visual Studio for Mac was retired on August 31, 2024 and is no longer supported. Microsoft recommends Visual Studio Code with the C# Dev Kit on macOS. See the [Microsoft lifecycle notice](https://learn.microsoft.com/en-us/lifecycle/announcements/visual-studio-mac-end-of-servicing).

The solution can be built and tested on macOS with the .NET CLI:

```bash
dotnet restore CiCdUnitTest.slnx
dotnet build CiCdUnitTest.slnx
dotnet test CiCdUnitTest.slnx
```

Students may also use Visual Studio Code with C# Dev Kit or another supported C# IDE to edit the solution and source files.

## Git workflow for students

The repository is intentionally not connected to a student GitHub repository. Each student can create their own repository and push the project manually.

From the repository root:

```bash
git init
git add .
git commit -m "Add learning projects and tests"
git branch -M main
git remote add origin https://github.com/<github-user>/<repository-name>.git
git push -u origin main
```

Before committing, check the files that will be included:

```bash
git status
```

Build output under `bin` and `obj` is excluded by `.gitignore` and should not be committed.

## Preparing for a future CI workflow

No CI configuration is included. The following commands are the complete sequence a future CI workflow needs to run:

```bash
dotnet restore CiCdUnitTest.slnx
dotnet build CiCdUnitTest.slnx --configuration Release --no-restore
dotnet test CiCdUnitTest.slnx --configuration Release --no-build
```

Keeping these commands stable makes the solution easy to use with GitHub Actions or another CI platform later.
