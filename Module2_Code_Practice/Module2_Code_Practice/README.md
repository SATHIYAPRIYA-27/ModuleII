# HCL .NET Full Stack – Module 2 Code Practice

This folder collects the practical code examples covered so far in Module 2.

## Topics included
1. LINQ – Student marks filtering and projection
2. Asynchronous programming – `async`, `await`, `Task`, and `Task<T>`
3. Extension methods and method chaining
4. .NET CLI and project structure notes
5. NuGet and `.csproj` dependency example
6. Assemblies and using a class-library project from another project
7. File handling – write, read, append, exists, delete
8. FileStream – writing and reading bytes
9. JSON serialization and deserialization

## How to practise
- Each folder contains small examples. They are learning snippets, not one single application.
- Create a Console App in Visual Studio or with `dotnet new console`.
- Copy the relevant example into `Program.cs`.
- For examples with a separate model or library, keep the files in the shown separate projects.
- Check the target framework already installed on your computer. Do not change it blindly.

## Useful commands
```bash
dotnet --version
dotnet --list-sdks
dotnet --list-runtimes
dotnet new console -n MyApp
dotnet build
dotnet run
dotnet restore
dotnet clean
dotnet add package Newtonsoft.Json
dotnet list package
dotnet remove package Newtonsoft.Json
```

## Important
The examples use `System.Text.Json`, which is included in modern .NET. The JSON example does not require installing Newtonsoft.Json.
