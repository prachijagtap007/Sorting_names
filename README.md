# Dye & Durham Name Sorter

A .NET 8 name sorter that orders names by surname, then by each given name. It accepts one to three given names, ignores blank lines, and compares name parts case-insensitively using ordinal comparison.

## Command line

From the repository root, provide a text file with one name per line:

```powershell
dotnet run --project src/NameSorter -- .\src\NameSorter\unsorted-names-list.txt
```

The sorted names are printed to the console and written to (or overwrite) `sorted-names-list.txt` in the current working directory. Invalid names or unreadable files produce an error message and a non-zero exit code.

## Tests

```powershell
dotnet test tests/NameSorter.Tests
```

The GitHub Actions workflow restores, builds, and tests the solution on pushes and pull requests.
