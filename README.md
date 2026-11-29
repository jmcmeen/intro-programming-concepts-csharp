# Introductory Programming Concepts in C#

[![CI](https://github.com/jmcmeen/intro-programming-concepts-csharp/actions/workflows/ci.yml/badge.svg)](https://github.com/jmcmeen/intro-programming-concepts-csharp/actions/workflows/ci.yml)

Hello World! Here you will find a set of C# projects covering introductory topics in computer
science and programming using C#. These examples were developed for a college/university introductory
course. Many of the examples have comments to guide your thoughts as you learn!

## Topics

Each folder is one small project, numbered in the order the course covers them.

| Folders | Topic |
| --- | --- |
| 01 | Hello World and your first program |
| 02 | Data types |
| 03 | Operators, console input and order of operations |
| 04 | Selection statements |
| 05, 06 | Methods, static classes and the path of execution |
| 07 | Loops and input loops |
| 08, 09 | Arrays, `foreach`, indices and ranges, command-line arguments, random numbers, multidimensional arrays |
| 10, 11 | Using and defining objects, namespaces, reference types and enumerated types |
| 12 | Data modelling and arrays of objects |
| 13 | Exceptions, string efficiency, resizing arrays, string methods and formatting output |
| 14 | NuGet packages |
| 15 | Looking ahead: `List<T>`, a collection that grows |

`LabUtils` holds shared classes the examples use.

## Getting started

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download). To work in an IDE, use
[Visual Studio 2026](https://visualstudio.microsoft.com/) or later (Visual Studio 2022 can't open
.NET 10 projects), or [VS Code](https://code.visualstudio.com/) with the C# Dev Kit extension.

Run any example from the repository folder:

```
dotnet run --project 07-1-Loops
```

Or open `intro-concepts.sln` in Visual Studio, right-click a project and choose
**Set as Startup Project**, then run it.

## Notes

- Examples that play tones with `Console.Beep(frequency, duration)` skip the sound on systems
  other than Windows.
- The NAudio examples (`14-1-NuGetPackages`, `14-2-ToxicNAudio`) target Windows and only run there.
- To open the class diagram (`.cd`) files in Visual Studio, install the **Class Designer** component
  (Tools, Get Tools and Features, Individual components).

## Helpful links

- [C# language documentation](https://learn.microsoft.com/en-us/dotnet/csharp/)
- [Microsoft Learn](https://learn.microsoft.com/)
- [W3Schools C# tutorial](https://www.w3schools.com/cs/index.php)

If you have any suggestions for additions or changes, please contact me
[here](mailto:johnmcmeen@gmail.com).

## Releases

Merges to `main` are released as patch versions. See
[CHANGELOG.md](CHANGELOG.md) and the [releases](https://github.com/jmcmeen/intro-programming-concepts-csharp/releases).

## License

[MIT](LICENSE). Use these examples however you like, in class or anywhere else.
