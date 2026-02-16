# Objective
The script engine is a small runtime environment, and as such, it has some characteristics, which may be accessed/analysed at runtime from the script code itself (reflection). The most important aspects are the name/location of the script file itself and the compiled script assembly. While it may seem to be a trivial task in some cases, it can be challenging. For example, `Assembly.GetExecutingAssembly().Location` will always be `null` if the script is executed as _in-memory_ assembly (setting in css_config.xml).

The information about the location of the script can be vital for scenarios that require deterministic knowledge about the location of the modules being executed. For example, a script running a web server may need to service static web content located in the same directory where the script is. Thus, the webserver needs to map the physical location to the virtual path.

Another example is a complicated custom assembly probing that needs to be done from script. In such case it's important to know the exact location of the script assembly even if it's not loaded as a memory copy.

CS-Script stores the information about script-related locations in environment variables, assembly metadata and global CLR object `CSSEnvironment`. Over the years of intensive use, it became apparent that the low-dependency approaches (envvars and metadata) are more practical, easier to use and in fact more accurate. Though if you are interested in learning about `CSSEnvironment` class, you can find more details on this legacy documentation [page](https://www.cs-script.net/cs-script/help-legacy/Environment.html). But this article will only describe the most common scenarios involving the use of environment variables and metadata.

# Solution
## Location of script file
The simplest way of finding the file name of the script being executed is by querying the environment variable `EntryScript`:

```C#
string scriptFile = Environment.GetEnvironmentVariable("EntryScript");
```
However, the most accurate approach is to analyse the script assembly metadata. Specifically `AssemblyDescriptionAttribute` attribute, which the script engine embeds into every compiled script.

```C#
static public string GetScriptName(this Assembly assembly)
{
    return assembly.GetCustomAttributes(typeof(AssemblyDescriptionAttribute), false)
                   .Cast<AssemblyDescriptionAttribute>()
                   .FirstOrDefault()?.Description;
}
...
string scriptFile = Assembly.GetExecutingAssembly().GetScriptName();
```
The second approach is more accurate as you can use it when you host the script engine in your application and potentially multiple scripts can be executed during the session.

Note: CS-Script always injects AssemblyDescriptionAttibute with the path of the script provided that all conditions below are met:

1. `Settins.InjectScriptAssemblyAttribute` is set to `true`. _This is the default configuration._
2. The engine is configured to use the embedded CodeProvider. _This is the default configuration._
3. If a custom CodeProvider is enabled (`Settings.UseAlternativeCompiler != ""`) and the script syntax is C# (file has '.cs' file extension).


## Location of the script assembly file
The simplest way of finding the file name of the script being executed is by querying the environment variable `EntryScriptAssembly`:

```C#
string asmFile = Environment.GetEnvironmentVariable("EntryScriptAssembly");
```
However, similarly to the _script name_, the most accurate approach is to analyse the data, which is specific to the assembly being executed. This can also be done via the environment variable. The name of the variable is composed of the fixed common prefix and the hash code that identifies the assembly in the current process:

```C#
string asmFile = Environment.GetEnvironmentVariable("location:" + Assembly.GetExecutingAssembly().GetHashCode());
```
## Information about the script engine

The script engine always sets some environment variables at startup:
* `CSScriptRuntime` - version of the script engine.
* `CSScriptRuntimeLocation` - location of the script engine.
* `css_nuget` - location of the NuGet packages, scripts can load/reference (applicable only for Windows).
* `cscs_exe_dir`            - script engine directory.
***
_For the most accurate list of environment variables, execute `cscs -help`_.

## Choosing hosting CLR

When running C# scripts, you can control, to a degree, which CLR version it is going to run.

### CLI execution (in shell/terminal)

#### Running CLR-specific binaries

CS-Script release contains at least builds targeting the two latest .NET versions. Thus, if you are using the portable version (zip file), you need to download the package targeting your desired runtime.

<img width="679" height="482" alt="image" src="https://github.com/user-attachments/assets/46bf7192-7f6a-49bc-90ff-1f9801a74c65" />

Thus, when you have multiple SDK installed, CS-Script launcher will even be hosted on the most compatible version of CLR.
Below is the test on the environment with both .NET8 and .NET9 installed and .NET9 is the active version:

<img width="464" height="41" alt="image" src="https://github.com/user-attachments/assets/0e62d742-3786-482a-8564-2f2570a7d8ba" />

This is the capture of the script execution on .NET8. Note that cscs.exe belonged to the `cs-script.win.net8.v*.*.*.*.7z` package:

__test.cs__
```c#
using System;
using static dbg;

typeof(System.Threading.Tasks.Task).Assembly.Location.print();
```

<img width="787" height="45" alt="image" src="https://github.com/user-attachments/assets/9a1fdacb-1125-4e88-9b6a-b20abd3643bb" />

If you are installing CS-Script with .NET Tool manager, then both versions will be deployed and configured automatically by the package manager (NuGet). if your latest installed SDK is .NET8 then .NET8 version of CS-Script will be installed.   

If you have multiple SDK installed, the .NET Tool manager installs all builds from the package. But is maps the launcher `css.exe` to the version of the script engine that corresponds to the .NET version configured to be the default on your PC. 

<img width="545" height="242" alt="image" src="https://github.com/user-attachments/assets/e5fbd56b-e2d6-4b36-8da8-0fc662bb6bb1" />

And of course, you can always set a preferred SDV version for .NET globally (not for the CS-script engine). Even though it's a less flexible approach:

#### Running a single script engine on a specific CLR

.NET allows configuring a given managed application on a specific .NET runtime. Thus, CS-Script uses this approach to allow targeting various CLR versions without resorting to the use of multiple builds of the script engine by specifying the desired CLR version in the script engine assembly's `*.runtimeconfig.json` file. Such an approach is somewhat more flexible. You can modify the `*.runtimeconfig.json` or, starting from v4.11.1, you can use CS-Script custom-command to do it:

```txt
css -self-rt
```
<img width="681" height="312" alt="image" src="https://github.com/user-attachments/assets/7bf1e9b4-89eb-4876-934e-d47ceb11bab7" />


### Hosted execution (in .NET application)

When hosting your script engine in .NET application, the choice of the script C# compiler is fully determined by the host application runtime. If you are running the .NET8 application, then your scripts will be compiled and executed by .NET8. 

```c#
using CSScriptLib;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CSScript.EvaluatorConfig.DebugBuild = true;

            System.Console.WriteLine("Host: " + typeof(System.Threading.Tasks.Task).Assembly.Location);

            dynamic script = CSScript
                .Evaluator
                .LoadMethod(@"public void print()
                              {
                                  System.Console.WriteLine(""Script: "" + typeof(System.Threading.Tasks.Task).Assembly.Location);
                              }");

            script.print(); 
        }
    }
}
```

<img width="884" height="97" alt="Image" src="https://github.com/user-attachments/assets/1def8f61-d575-40b5-bbef-8408bf7ddf62" />

And if I change it to .NET9:

<img width="872" height="84" alt="Image" src="https://github.com/user-attachments/assets/aaf6efdf-e934-43b7-8b57-aab1300504d0" />

Hope it helps: 
  

[ConsoleApp3.zip](https://github.com/user-attachments/files/21508550/ConsoleApp3.zip)

### Hosted Execution and shared dependencies

Host application and the script engine may share some dependencies like Microsoft.CodeAnalysis.Common nuget package. In such cases, there can be different dependency expectations - each package consumer may depend on a different version of the dependency package.

.NET offers vstandard mechanizm of resolving such conflicts. The host application should be built and distributed with the package version compatible with all components of teh application. The diagram below illustrates the approach. The application should be distributed with the package v1.2 or higher.

<img width="1382" height="605" alt="image" src="https://github.com/user-attachments/assets/345a28c2-1d3b-4f45-97f8-ccd23d46e93f" />

It can be tempting to try to disassemble the dependency package and distribute only a minimal set of the package components that seem to be required at runtime. Ie, if you want to distribute all that uses CS-Script CodeDom evaluator but not Roslyn, you may assume that you do not need to distribute Microsoft.CodeAnalysis.CSharp.Scripting, which predominantly implements Roslyn. However, CS-Scripts needs other transitive packages that are brought by Microsoft.CodeAnalysis.CSharp.Scripting. Thus, tweaking with Microsoft.CodeAnalysis.CSharp.Scripting will most likely lead to teh runtime problems.

It is strongly recommended to avoid the antipattern of disassembling the NuGet packages as it can lead to unpredictable runtime behaviour. 

The .NET Packaging architecture is based on the concept of the package being a minimal deployable distribution unit that has been tested and guaranteed to bring the required dependencies for the complete functionality of teh product.
