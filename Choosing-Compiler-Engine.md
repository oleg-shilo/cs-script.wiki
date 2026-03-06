# Compiler technology overview

CS-Script is not a true interpreter like Python nor a compiler like C++. CS-Script is a hybrid script engine that uses .NET stock compilers to compile scripts on-fly and deliver true scripting experience without losing type safety and performance of the compiled execution.

Thus, CS-Script is heavily dependent on the .NET compiling tools. These tools were always available starting from the very first release of NET. As well as the corresponding API CodeDom. And this is exactly what CS-Script was using in the early versions.

> _Despite the common belief, Roslyn is not the first release of compiler-as-service of .NET, CodeDom is. Though it is the first implementation that delivers complete in-process hosting.
Interestingly enough, Mono has released its own version of compiler-as-service even before Roslyn, but now is obsolete._

Prior .NET 5 release CS-Script allowed the users to select any desired compiling engine supported by .NET Framework: CodeDom, Mono or Roslyn. But with the release of .NET 5 which is effectively .NET Core all other compilers became completely obsolete so the only available engine out of box was Roslyn. 

Note, Roslyn as a dependency package was quite forgiving as it was distributed compiled for `netstandard2.0`. Thus if you are hosting CS-Script NuGet package v4.8.1 and earlier then you can host it in both .NET Framework and .NET (Core). But since then  Roslyn has gained some breaking changes incompatible with .NET Framework. That's why later versions of the CS-Script nuget package only work on .NET runtime but not .NET Framework. 

However, even Roslyn was not well-suited for comprehensive scripting since it has a few serious practical limitations. That's why the first release of CS-Script for .NET 5 used `dotnet.exe` as an out-of-process compiler-as-service compiling engine.

This engine is the most versatile engine that can be. It is capable of running scripts implementing WPF, ASP.NET, WinForms and any app type that .NET supports.

However..., it is only available with .NET 5 SDK. Meaning that in order to run scripts, having .NET 5 runtime installed is not enough, and you need to deploy .NET SDK as well. If you prefer not to install a complete SDK, you can bring only the required tools as NuGet packages by executing CS-Script own CLI command: `css -deploy-csc`. 


Thus, in order to overcome these limitations and after the initial feedback from users, CS-Script v4.0.3 was extended with support for extra new compiling engines: in-process Roslyn and `csc.exe` compiling services.

---

Note, depending on the scripting model being CLI or Hosted, you may find that your choice of the compiler engine needs to be based on different criteria. That is why this page describes these criteria in separate independent sections, "CS-Script CLI" and "Hosting CS-Script". 

---

## Compiling engines summary

Engine Name                      | dotnet     | csc       | roslyn
:------------------------------- | :--------- | :-------- | :---------
Available for CS-Script CLI      | yes        | yes       | yes
Available for CS-Script Hosted   | no         | yes       | yes
File                             | dotnet.exe | csc.exe   | Microsoft.CodeAnalysis.CSharp.Scripting.dll
Prerequisite                     | .NET SDK   | .NET SDK  | .NET Runtime
Performance (first run)          | poor       | very good | very good
Performance (consecutive runs)   | perfect    | perfect   | perfect
Multi-module scripts             | yes        | yes       | yes (conditional)
Support XAML compilation (WPF)   | yes        | no        | no
Namespace declarations allowed   | yes        | yes       | no

A more detailed comparative review of the engines in the specific scenarios is provided in the [Compiler technology comparison](https://github.com/oleg-shilo/cs-script/wiki/Choosing-Compiler-Engine#compiler-technology-comparison) section of this article. This is because some of the limitations are imposed not by the engine itself but by the hosting model chosen.

Note, when using CodeDomEvaluator you will need to take special steps for distributing runtime dependencies. Read [more here](https://github.com/oleg-shilo/cs-script/blob/master/src/docs/CodeDom-Evaluator-Dependencies.md).

## Configuring compiling engine

### CS-Script CLI

When using CS-Script CLI `css.exe` you can choose your desired compiling engine (`dotnet`, `csc`, `roslyn`) either per-script execution or system-wide.

#### _Per-execution_

From command line:
```txt
css -engine:csc <script file>
or
css -ng:csc <script file>
```

From script code:

```C#
//css_engine roslyn
or
//css_ng roslyn
```

#### _Global_

```txt
css -config:set:DefaultCompilerEngine=dotnet
```

The default engine is `dotnet` for Windows and `csc` for all other OS.

### Hosting CS-Script (CSScriptLib.dll)

When hosting CS-Script `CSScriptLib.dll` you have to choose the desired compiling engines: `EvaluatorEngine.Roslyn` and `EvaluatorEngine.CodeDom`.
Note, the _CodeDom_ engine redirects the compiling requests to the out-of-process `csc.exe` compiler and _Roslyn_ (default) redirects the requests to the in-process Roslyn compiling service.

#### _Per-evaluator instance_

```C#
dynamic script = CSScript.RoslynEvaluator
                         .LoadMethod(@"public int add(int a, int b)
                                    {
                                        return a + b;
                                    }");
```

#### _Per-process instance_

```C#
CSScript.EvaluatorConfig.Engine = EvaluatorEngine.CodeDom;
. . .
dynamic script = CSScript.Evaluator
                         .LoadMethod(@"public int add(int a, int b)
                                    {
                                        return a + b;
                                    }");
```

## Compiler technology comparison

This section contains a detailed analysis of the aspects of compiler engine selection. But a very concise summary of the comparative analysis in the table below.

### CS-Script CLI

![](res/engines.cli.png)

| Features                                       | dotnet (default on Windows)  | csc (default on non-Windows)| roslyn                |
| ---------------------------------------------- | ---------------------------- | ----------------------------| --------------------- |
| Performance<br>(first execution)<sup>1</sup>   | poor                         | excellent<sup>2</sup>       | very good<sup>3</sup> |
| Performance<br>(next execution)<sup>4</sup>    | perfect                      | perfect                     | perfect               |
| Need SDK installed  <sup>6</sup>               | yes                          | yes                         | no                    |
| Namespace declarations allowed <sup>7</sup>                | yes                          | yes                         | no                    |
| Support XAML compilation (WPF)                 | yes                          | no                          | yes                   |
| WinForms                                       | yes                          | yes                         | yes                   |
| Support for NuGet packages                     | full                         | full                        | no                    |
| Support for `//css_include` and `//css_import` | full                         | full                        | partial<sup>5</sup>   |

_<sub>1 - The execution of the script that was just created or modified.<br></sub>_
_<sub>2 - The `csc.exe` based compiling service needs to be running. It is started automatically if it is not already running. Service runs on socket port 17001 (can be overwritten via environment variable CSS_BUILDSERVER_CSC_PORT)<br></sub>_
_<sub>3 - The Roslyn-based compiling service needs to be running. It is started automatically if it is not already running. Service runs on socket port 17002 (can be overwritten via environment variable CSS_BUILDSERVER_ROSLYN_PORT)<br></sub>_
_<sub>4 - Any execution that is not "first execution" while CS-Script caching is enabled (see CLI `-c`). It's enabled by default.<br></sub>_
_<sub>5 - Roslyn API does not allow multi-module (e.g. multi-file) scripting thus CS-Script merges multiple scripts into a single script. This can potentially lead to C# syntax errors (e.g. namespace collisions).<br>Multi-module scripting is the use case when a script code is loaded into the script engine, and the engine detects that some other fragments of C# code need to be pulled into the compilation (e.g. via `/css_import` directive).<br></sub>_
_<sub>6 - Deployment of SDK is beyond this article scope. Visit [.NET Download](https://dotnet.microsoft.com/en-us/download/dotnet) for details.<br>Alternatively, you can bring only the required tools as NuGet packages by executing CS-Script own CLI command: `css -deploy-csc`.<br></sub>_
_<sub>7 - Roslyn design limitation.<br></sub>_

### Hosting CS-Script (CSScriptLib.dll)

![](res/engines.hosting.png)

| Features                                       | EvaluatorEngine.CodeDom/csc | EvaluatorEngine.Roslyn/roslyn (default) |
| ---------------------------------------------- | --------------------------- | -------------------------------- |
| Performance (first execution)                  | very good                   | excellent                        |
| Performance (next execution)<sup>1</sup>       | perfect                     | perfect                          |
| Need SDK or Microsoft.Net.Compilers NuGet package <sup>2</sup>               | yes                              | no   |
| Namespace declarations allowed                 | yes                         | no                               |
| Support XAML compilation (WPF)                 | no                          | no                               |
| WinForms <sup>3</sup>                          | n/a                         | n/a                              |
| Support for NuGet packages <sup>4</sup>        | n/a                         | n/a                              |
| Support for `//css_include` and `//css_import` | full                        | partial<sup>5</sup>              |


_<sub>1 - If your scripting scenario involves executing the same script(s) again and again ("next execution" o the same script) you can improve performance up to the level of the compiled assembly by enabling caching. Caching is disabled by default.
<br></sub>_
```C#
CSScript.Evaluator
        .With(eval => eval.IsCachingEnabled = true)
        .LoadMethod(<script code>);
```

_<sub>2 - Deployment of SDK is beyond this article scope. Visit [.NET Download](https://dotnet.microsoft.com/en-us/download/dotnet) for details.<br> The SDK comes with the C# CLI compiler that is used by CS-Script engine at runtime in this mode. If installing the SDK is not desirable, then the host application can get the compilers as NuGet packages. See [this sample](https://github.com/oleg-shilo/cs-script/blob/8119e58cdd7991e62b707e03d34143e4369c8465/src/CSScriptLib/src/Client.NET472/Program.cs#L16)<br></sub>_
_<sub>3 - CS-Script WinForms support is about being able to start the scripted app without the console window attached. So it is not applicable to the hosted script execution as the application startup is completely managed by the host application.<br></sub>_
_<sub>4 - Dynamic downloading of the dependency packages is not applicable to the script engine as it is the responsibility of the host application. This approach is consistent with the majority of the scripting frameworks (e.g. Python).
<br></sub>_
_<sub>5 - Roslyn API does not allow multi-module scripting thus CS-Script merges multiple scripts into a single script. This can potentially lead to C# syntax errors (e.g. namespace collisions).<br></sub>_

### Pros and Cons

#### DotNet

_Pros_

- It is the most flexible engine. It is tunnelling the script compilation to the .NET application builder (`dotnet.exe`). Meaning that the script can be defined the same way as any application type supported by .NET 5 and higher. It can even be a WPF application implemented as a script.

_Cons_

- Slow to start up. Caching solves the problem but if your script is frequently changed then the startup penalty will be paid every time you change something in your script.
- Requires .NET 5 SDK to be installed on the target system.

#### csc / CodeDom

_Pros_

- It is quite flexible as it is tunnelling the script compilation to the C# compiler `csc.exe`.
- It is very fast to load.

  Note: Requires _csc_ out-of-process compiling service running.
  It starts on the first execution of a script and remains active till the OS restarts. It is CS-Script own equivalent of `VBCSCompiler.exe` (hot-start `csc.exe` launcher) that was available in .NET Framework but sadly is broken in .NET5.

_Cons_

- Cannot compile XAML (WPF scripts).
- Requires .NET 5 SDK to be installed on the target system.

#### Roslyn

_Pros_

- It is the only engine that does not require SDK installed. .NET runtime is fully sufficient to run the scripts.
- It is very fast to load the scripts.

  Note: Requires _roslyn_ out-of-process compiling service running.
  It starts on the first execution of a script and remains active till the OS restarts. It is conceptually similar to `VBCSCompiler.exe` as it simply ensures hot-start launching `cscs.exe` (another instance of CS-Script process) that uses Roslyn compiler to compile the scripts into assemblies.

_Cons_

- Cannot reference Nuget packages.
- Requires special considerations when importing other scripts into the master script as they are simply merged together. This may lead to the collisions of the `using <namespace>;` statements.
- Declaring namespaces is prohibited by the underlying Roslyn compiler.
