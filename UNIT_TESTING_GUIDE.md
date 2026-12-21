# Unit and Integration Testing Guide

This guide explains how the five MSTest projects are organized and how to run their tests in Visual Studio or from the .NET command line.

## Test project organization

Each test project references exactly one application project:

```text
src/Calculator/Calculator.csproj                    <- tests/Calculator.Tests/
src/SchoolManagement/SchoolManagement.csproj        <- tests/SchoolManagement.Tests/
src/ShoppingCart/ShoppingCart.csproj                <- tests/ShoppingCart.Tests/
src/BankAccount/BankAccount.csproj                  <- tests/BankAccount.Tests/
src/InventoryManagement/InventoryManagement.csproj  <- tests/InventoryManagement.Tests/
```

The test projects use MSTest. A test class has `[TestClass]`, and a test method has `[TestMethod]`.

## Unit tests and integration tests

A unit test checks one class or one method in isolation. Examples include checking a calculator result, a student's grade, a cart item total, a bank account balance, or an inventory item's stock value.

An integration test checks two or more application classes working together. Examples include storing a calculator result in history, using `Student` objects through `GradeManager`, calculating a cart total from products and cart items, transferring money between bank accounts, or calculating inventory value through `InventoryManager`.

Unit tests are normally fast and focused. Integration tests verify that the public classes cooperate correctly.

## MSTest pattern

Each test follows Arrange, Act, and Assert:

1. Arrange the objects and input values.
2. Act by calling the method under test.
3. Assert the returned value, changed state, collection contents, or expected exception.

Common MSTest assertions used in this repository include:

| Purpose | MSTest assertion |
|---|---|
| Compare values | `Assert.AreEqual(expected, actual)` |
| Check a true result | `Assert.IsTrue(value)` |
| Check a false result | `Assert.IsFalse(value)` |
| Check a missing object | `Assert.IsNull(value)` |
| Check an existing object | `Assert.IsNotNull(value)` |
| Check the exact exception type | `Assert.ThrowsExactly<T>(action)` |

## Calculator tests

`CalculatorTests` checks integer and decimal addition, subtraction, multiplication, division, remainder calculation, and division-by-zero behavior.

`CalculatorHistoryTests` checks an empty history, adding results, insertion order, clearing results, retrieving the latest result, and the empty-history exception.

`CalculatorIntegrationTests` checks that calculations and history work together as a single workflow.

## SchoolManagement tests

`StudentTests` checks all grade boundaries, pass/fail status, and invalid marks.

`GradeManagerTests` checks adding, searching, duplicate IDs, removal, averages, and passed/failed student collections.

`SchoolManagementIntegrationTests` checks a complete workflow where students are added, graded, averaged, filtered, and removed through `GradeManager`.

## ShoppingCart tests

`ProductTests` checks product values and negative-price validation.

`CartItemTests` checks item totals, quantity changes, and invalid quantities.

`ShoppingCartTests` checks adding products, combining quantities, updating and removing items, subtotal calculation, discounts, invalid discounts, and clearing the cart.

`ShoppingCartIntegrationTests` checks products, cart items, and the shopping cart working together to calculate totals and update cart state.

## BankAccount tests

`BankAccountTests` checks account details, opening balances, deposits, withdrawals, transaction records, invalid amounts, insufficient funds, and same-account transfers.

`BankAccountIntegrationTests` checks transfers between two accounts and complete deposit, withdrawal, and transfer workflows.

## InventoryManagement tests

`InventoryItemTests` checks item values, stock increases and decreases, stock value, invalid quantities, and insufficient stock.

`InventoryManagerTests` checks adding items, duplicate IDs, restocking, selling, low-stock filtering, total inventory value, removal, and clearing.

`InventoryManagementIntegrationTests` checks inventory changes affecting quantities, total value, low-stock results, and the complete inventory collection.

## Run tests from the command line

From the repository root:

```bash
dotnet restore CiCdUnitTest.slnx
dotnet build CiCdUnitTest.slnx
dotnet test CiCdUnitTest.slnx
```

Run a single test project:

```bash
dotnet test tests/BankAccount.Tests/BankAccount.Tests.csproj
```

Run tests with detailed output:

```bash
dotnet test CiCdUnitTest.slnx --logger "console;verbosity=normal"
```

## Run tests in Visual Studio on Windows

1. Open `CiCdUnitTest.slnx`.
2. Wait for NuGet restore to finish.
3. Select `Build`, then `Build Solution`.
4. Open `Test`, then `Test Explorer`.
5. Select `Run All`.
6. Select individual tests to inspect their output or rerun them.

The `src` projects are application projects. The projects under `tests` are test projects. Test Explorer discovers methods marked with `[TestMethod]`.

## Run tests on macOS

Visual Studio for Mac is retired and no longer supported. Use the .NET CLI, Visual Studio Code with C# Dev Kit, or another supported C# IDE. The commands are the same on Windows and macOS:

```bash
dotnet restore CiCdUnitTest.slnx
dotnet build CiCdUnitTest.slnx
dotnet test CiCdUnitTest.slnx
```

## Manual Git workflow

After the tests pass, students can push their work to their own repository:

```bash
git status
git add .
git commit -m "Complete unit and integration tests"
git branch -M main
git remote add origin https://github.com/<github-user>/<repository-name>.git
git push -u origin main
```

If a remote already exists, use:

```bash
git remote -v
git push
```

No GitHub Actions file is required to build or test this repository locally. The commands in this guide can later be copied into a CI workflow by the student or instructor.
