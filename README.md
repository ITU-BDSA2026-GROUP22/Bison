## 1. What this branch is:
This is the retired CLI version of Bison from weeks 1-4, kept on the bison_cli branch as week 5 task 2.a asks. The current version of the application is on the main branch.

## 2: What this branch contains:
- src/Bison.CLI/ (the client)
- src/Bison.CSVDBService/ (the CSV webservice)
- src/Database/ (SimpleDB)
- test/ (the tests)

## 3: How to run it:
It takes two terminals because the CLI talks to the webservice:

Terminal 1:
```bash
dotnet run --project src/Bison.CSVDBService
```

Terminal 2:
```bash
dotnet run --project src/Bison.CLI -- observe "Duck" "Copenhagen"
dotnet run --project src/Bison.CLI -- read
dotnet run --project src/Bison.CLI -- read "Copenhagen"
dotnet run --project src/Bison.CLI -- comment "Very cool" 1
dotnet run --project src/Bison.CLI -- discussion 1
```

## 4: How to test it:
```bash
dotnet test Bison.sln
```

the tests start the webservice themselves

## 5: Changes made after the branch was retired:
This branch was created from commit 6edc3fe (September 23rd), the last commit
before work on the razor application started. At that commit, every CLI command
crashed and 10 out of the 11 tests in test/Bison.CLI.Tests/ failed.

We then made three commits to fix it:

- 71fbb5f: deleted the old stale src/Bison.CSVDBService/observations.csv, since it 
  was missing the location column which made every command crash. Also made it so 
  AddObservation sends the location to the webservice
- 0963786: made the CLI read the webservice address from the environment
  variable BISON_SERVICE_URL and made the end to end tests use the same file
  name as the webservice
- 914bc79: added test/Bison.CLI.Tests/WebServiceFixture.cs so that the tests
  start the webservice themselves and run one at a time

We were in doubt if this branch was meant to be a true untouched snapshot of the state of the project at the end of week 4, or if this was meant to be a working version (sadly we did not consider this now till right before the have to hand in, so it is too late to get into contact with a TA)

So we decided to fix it so it is now a working version and so that the tests pass. It is still the retired CLI branch, but now it actually works. If you'd like to view the project at the time, you can view the state of the project from commit 6edc3fe
 

## 6. AI use
In Commit 914bc79, Claude was used to help diagnose the failing tests and write test/Bison.CLI.Tests/WebServiceFixture.cs

We manually validated the AI's findings and read up on how WebServiceFixture.cs works and how it fixes the failing tests, and by checking that all the tests pass both locally and in GitHub Actions