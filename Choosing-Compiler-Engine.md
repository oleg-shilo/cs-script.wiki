<table style="font-size: 0.7em;font-style: italic;">
<tr > <td colspan="2" style="background: #FFE3C6;">Since porting CS-Script on .NET 5 the documentation is still in the process of being refined and cleared from the legacy content. <br>Thus it may contain some minor inaccuracies until  both statuses below are set to full and complete or this disclaimer is removed.</td> </tr>
<tr> <td>.NET 5 accuracy status: </td> <td><span style="color: red;">partial</span></td> </tr>
<tr> <td>Review/update status: </td> <td><span style="color: red;">pending</span></td> </tr>
</table>

---


# Compiler technology comparison

_CS-Script_ allows hosting/executing the scripts being compiled by any of the three supported compilers: CodeDom, Mono and Roslyn. Thanks to generic interface _CS-Script_ offers identical developer experience for all these three compilers. However the compilers themselves are not entirely identical. The choice of the underlying compiler technology my affect runtime behaviour and maintainability of the hosting solution.

The initial _CS-Script_ hosting model was based on CodeDom compilation and support for Mono and Roslyn was added much later when these technologies became available. Naturally the CodeDom based API is not 100% aligned with the Mono and Roslyn native API. In fact the native API of the all three compilers are extremely inconsistent. They are so inconsistent that it was quite a challenge to define a common interface that can reconcile all the differences. 

This challenge has bee answered and today the main hosting interface can be accessed via CSScript.Evaluator property (e.g. ```CSScript.Evaluator.LoadCode(..)```). It is the entry point for the all three compilers and this is the API that you should rely on in most of the cases. This common interface referred through all the documentation as CSScript.Evaluator.

The original native CodeDom-only interface is still available. And it can be accessed via direct members of the CSScript class (e.g. ```CSScript.LoadCode(..)```). This CodeDom specific interface referred through all the documentation as CSScript.Native. This interface is provided for legacy reasons and to allow the access to the CodeDom specific functionality no available with CSScript.Evaluator. 

## CSScript.Native
CSScript.Native and CSScript.Evaluator share a great deal of similarities though you need to remember CSScript.Evaluator is the later arrival and as such it represents the result of a more thought through design. Meaning that by default you should use CSScript.Evaluator and CSScript.Native should be reserved for the cases when CSScript.Evaluator functionality is insufficient.

The following is an example of creating a delegate object from a method definition code with CSScript.Native: 

```C#
var sayHello = CSScript.LoadDelegate<Action<string>>(
                                    @"void SayHello(string greeting)
                                      {
                                          Console.WriteLine(greeting);
                                      }");

sayHello("Hello World!");
```

And this is the similar task done with CSScript.Evaluator:

```C#
var product = CSScript.Evaluator
                      .LoadDelegate<Func<int, int, int>>(
                                  @"int Product(int a, int b)
                                    {
                                        return a * b;
                                    }");

int result = product(3, 2);
```
 
## CSScript.Evaluator
CSScript.Evaluator exposes the scripting functionality, which is common for all supported compilers. The section below will explain certain runtime differences between the compilers.  

This page is dedicated to the detailed analysis of the all aspects of hosting major compilers (via CS-Script). But a very concise summary of the comparative analysis of the compilers is presented in the table below.   

|Features            | CodeDom            | Mono          | Roslyn         |
|--- | --- | --- | --- |
| Performance (remote) | good                | very good      | poor<sup>1</sup>       |
| Performance (local)  | good/excellent<sup>2</sup> | very good      | very good<sup>3</sup>  |
| Debugging            | yes                 | no             | yes              |
| C# 6 (and above) support         | yes<sup>4</sup>            | no             | yes             |
| CS-Script directives | yes                 | no<sup>5</sup>        | no<sup>5</sup>         |
| Unloading support    | full                | partial<sup>6</sup>   | partial<sup>6</sup>    |

<sub>1 - may improve in future Roslyn releases<br/></sub>
<sub>2 - if caching is triggered may the performance is 100% identical to a fully compiled (non scripted) code<br/></sub>
<sub>3 - significant *initial* loading overhead once per AppDomain; may improve in future Roslyn releases<br/></sub>
<sub>4 - supported by reconfiguring CS-Script to utilize Roslyn compilers<br/></sub>
<sub>5 - supported only assembly referencing and probing directories but no any other directives (no multi file scripting)<br/></sub>
<sub>6 - supported via IEvaluator Extension methods<br/></sub> 
        
_Note, when debugging with eavaluators, you need to enable generation of debug symbols explicitly:_<br>
`CSScript.EvaluatorConfig.DebugBuild = true;`
            
### CodeDom compiler
```C#
CSScript.EvaluatorConfig.Engine = EvaluatorEngine.CodeDom;
```

CodeDom is all about dynamically emitting the assemblies defined by collection of the runtime objects (code DOM objects) and only small part of CodeDom is dedicated for building assemblies defined by the _text_ (code). Only this part is used by _CS-Script_. CodeDom is very well suitable for dealing with larger pieces of code representing a complete task/job (file or collection of files). Thus it naturally fits the role of a script compiler. 

<u>_***Advantages***_</u>

* It is mature. It is in fact the most utilized and tested over the years compiling platform of _CS-Script_.
* The most important one: CodeDom emits file-based assemblies. Meaning that it also generates debug symbols. This in turn allows debugging the scripts.
* By being native part of the _CS-Script_ engine CodeDom supports all _CS-Script_ code directives (e.g. //css_include). 
* The compiled scripts assemblies can be referenced by other scripts (thanks to the file-based assemblies).
* Compiler loading is subject of _CS-Script_ dependency-injection policy thus you can take advantage of the '[Alternative Compiler](https://www.cs-script.net/cs-script/help-legacy/Alternative_Compilers.html)' feature. Meaning that it is possible to evaluate the script written in non-C# syntax (e.g. VB). 
* All scripts are automatically subject of _CS-Script_ caching. This prevents script code being compiled more than once. Doesn't matter how many times you execute the script a given unique script code will always be evaluated only once. This in turn leads to an enormous performance bust. But of course it is the case only if the scripts are being executed multiple times are not changed between executions.   

<u>_***Disdvantages***_</u>

* C# script syntax out of box is only available as C# 5. It is hard to believe but Microsoft does not ship latest compilers with .NET. Though the work around is relatively simple. You just need to provide the path to the custom compiler for C# 5+. If you have _CS-Script_ present then it is only a few lines of code: 
  
  See [C# 7 support (hosted)](https://github.com/oleg-shilo/cs-script/wiki/C%23-7-support-%28hosted%29) for details.
 
  ```C#
  static void SetupRoslyn()
  {
      var localDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

      CSScript.GlobalSettings.UseAlternativeCompiler = Path.Combine(localDir, "CSSRoslynProvider.dll");
      CSScript.GlobalSettings.RoslynDir = Environment.ExpandEnvironmentVariables(@"%USERPROFILE%\.nuget\packages\Microsoft.Net.Compilers\2.2.0\tools");
  }
  ```
* CodeDom provides a compiler-as-service experience but under the hood it does create some temporary files and these IO operations do not go unnoticed for the  performance. This makes CodeDom the slowest of all three compilers. Automatic caching partially compensates the performance loses.

### Mono compiler
```C#
CSScript.EvaluatorConfig.Engine = EvaluatorEngine.Mono; 
```

Mono is a true in-memory compiler. Fast, mature, reliable. The native interface of Mono Evaluator is a little unorthodox but because it is accessed via CSScript generic interface there is no any usability impact.

<u>_***Advantages***_</u>

* It is mature. 
* It is fast. Much faster than CodeDom as all operations are in-memory tasks.
* It is light. Just a single dll (included in _CS-Script_ distro). 

<u>_***Disadvantages***_</u>
* Mono evaluator supports only a single source code module thus CS-Script code directives `//css_include` and `//css_import` have no effect on script execution.
* Mono Evaluator doesn't support C# 6 syntax (at least v4.0.0.0). There is no any work around.

### Roslyn compiler
```C#
CSScript.EvaluatorConfig.Engine = EvaluatorEngine.Roslyn; 
```

Roslyn is another true in-memory compiler. It is fast (code evaluation only) and has a reasonably comfortable native interface, which is anyway normalized by the common CSScript.Evaluator. 

<u>_***Advantages***_</u>

* It is fast. Practically as fast as Mono.
* Support C# 7+ syntax straight out of box.
* It is the only compiler available on .NET5/Core runtime. 

<u>_***Disadvantages***_</u>

* It is heavy. 
  * The very first call to can take up to 5 seconds to initialize the compiler infrastructure.
  * You need to reference 6.5M of 8 assemblies in total(included in _CS-Script_ distro).
  * Compiling time is heavily affected by number of ref assemblies (Mono doesn't exhibit such a behavior)
* The compiled scripts are in-memory assemblies. Meaning that they cannot be debugged. There is no any work around.
* Roslyn evaluator supports only a single source code module thus CS-Script code directives `//css_include` and `//css_import` have no effect on script execution.
* Script cannot have namespaces. There is no any work around.
* The compiled scripts cannot be referenced by other scripts. The only work around it to reuse the same evaluator instance. 
* All script types are compiled as nested classes.
* Everything (e.g. class code) is compiled as a nested class with the parent class name "Submission#N" and the number-sign makes it extremely difficult to reference the type from other scripts

Read this [discussion](https://github.com/oleg-shilo/cs-script/issues/91), which can give you ideas for the scripting performance considerations. 
