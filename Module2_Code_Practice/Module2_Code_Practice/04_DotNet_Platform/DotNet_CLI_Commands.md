# .NET platform and CLI commands

```bash
dotnet --version
dotnet --list-sdks
dotnet --list-runtimes

dotnet new console -n StudentManagement
cd StudentManagement
dotnet build
dotnet run
dotnet restore
dotnet clean
```

- SDK: tools used to create, build, and develop .NET applications.
- Runtime: environment required to run a .NET application.
- CLR: execution engine that manages execution, memory, garbage collection, and exceptions.
- `dotnet new`: creates a project.
- `dotnet build`: compiles the project.
- `dotnet run`: builds if needed and runs the application.
- `dotnet restore`: restores dependencies.
- `dotnet clean`: cleans known build outputs.
