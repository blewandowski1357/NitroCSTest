# Rectangle intersection finding software

This project is my submission to Nitro C# proficiency test
This Readme file will help you, the reviewer, understand how to build, run & test the project

Disclosure: This code was written by me only, however one commit is contributed with the use of Claude AI - to generate additional tests to the existing test base. More on that later on.

## Quickstart Guide

To quickly build the code, you should run the following commands

```bash
# Navigate to the proper directory
cd NitroCSharpTest-Bartosz

# Restore dotnet libraries
dotnet restore

# Build the code
dotnet build
```

From now on you can run the application. I included several test case files for your convenience

```bash
# Navigate to the proper directory
cd NitroCSharpTest-Bartosz

# General command to run the project
dotnet run --project src/NitroRectangles <json-test-path>

# Sample case
dotnet run --project src/NitroRectangles tests/NitroRectangles.Tests/test_data/simple_two_rectangles.json

# More advanced case
dotnet run --project src/NitroRectangles tests/NitroRectangles.Tests/test_data/simple_three_rectangles.json

# Complex case
dotnet run --project src/NitroRectangles tests/NitroRectangles.Tests/test_data/complex_grid.json

# An interesting edge case
dotnet run --project src/NitroRectangles tests/NitroRectangles.Tests/test_data/edge_one_pixel_overlap.json

# A very interesting edge case
dotnet run --project src/NitroRectangles tests/NitroRectangles.Tests/test_data/edge_touching_no_overlap.json
```

If you want, you can run unit tests that will run all the tests files

```bash
# Navigate to the proper directory
cd NitroCSharpTest-Bartosz

# Run tests
dotnet test
```

## Project structure

To help you understand the project structure of the project better, here is the breakdown of it (with most important files listed):

```
NitroCSharpTest-Bartosz
\__Readme.md
\__NitroRectangles.sln
\__src                              # Main source code
...\__NitroRectangles               # Console application
...\__NitroRectangles.Core          # Class library that contains main logic of the solution
......\__InputData                  # Input classes
......\__Models                     # Model classes like Rectangle or Intersection
......\__RectangleProcessor.cs      # Main intersection processing file
\__tests                            
...\__NitroRectangles.Tests         # Test files & Unit tests
......\__test_data                  # Test data directory containing some interesting test cases
```

## Development history

If you run `git log` or `gitk --all` (assuming you have git installed) you will see the commit history. For your convenience I listed it here as well

```
* e6663b2 - (HEAD -> master) mOVE files to reflect the proper folder structure. (21 minutes ago) <Bartosz Lewandowski>
* 980818e - Console application. (28 minutes ago) <Bartosz Lewandowski>
* 9e40153 - Claude AI Commit: Add integration tests (simple and edge cases). Fixed one test to include rectangle ID & fixed nullable warning in JsonStructure.cs (37 minutes ago) <Bartosz Lewandowski>
* 5870e72 - Fix unit test - The test was adding rectangles with width and height of 10, but in asserts it was assuming width and height were decreasing. (52 minutes ago) <Bartosz Lewandowski>
* b388c58 - Add intersection finding logic. (57 minutes ago) <Bartosz Lewandowski>
* 484cc31 - aDD Basic structure and first test for TDD. (2 hours ago) <Bartosz Lewandowski>
* 9250aa8 - Initial Commit. (5 days ago) <Bartosz Lewandowski>
```

As you may noticed, during the development of this project I decided to use GenAI tools (Github Copilot with Claude model) to generate additional test cases that I might've missed & prepare some edge cases to test the application. As a developer, I care about promoting responsible use of AI tools in software development. I believe such tools can be a force multiplier, but it needs to be used with caution - human should always be in the loop in AI assisted software development.

For this reason I decided to separate an AI commit for the reviewer clarity on what was written by me, and what did I write with the use of AI.