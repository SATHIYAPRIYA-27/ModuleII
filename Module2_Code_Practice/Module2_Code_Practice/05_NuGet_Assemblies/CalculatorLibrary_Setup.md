# Use a class library from another project

1. Create a **Class Library** project named `CalculatorLibrary`.
2. Add `Calculator.cs` to it.
3. Build the class library. Its compiled DLL is produced under `bin/Debug/<target-framework>/`.
4. Create a Console App named `CalculatorApp`.
5. In the same solution, right-click CalculatorApp → Add → Project Reference → select CalculatorLibrary.
6. Add the `using CalculatorLibrary;` statement and use the public `Calculator` class.

A Project Reference is usually easiest when both projects are in the same solution. A DLL reference is useful when you only have the compiled DLL.
