_Further reading:_
* _[[Choosing Compiler Engine|Choosing Compiler Engine]]_

# Hosted script execution

CS-Script can be hosted by any CLR application. The best way to bring scripting into your application is to add the corresponding [NuGet package](https://www.nuget.org/packages/CS-Script/) to your Visual Studio project :

```
Install-Package CS-Script
```

The package contains `CSScriptLib.dll` assembly, which is compiled for _.NET Standard 2.0_ target framework. Meaning it can be hosted on both .NET Framework and .NET Core CLR.

**_It is highly recommended that you analyse the samples first as they demonstrate the intended use:_**

- Combined sample file: [samples.cs](https://github.com/oleg-shilo/cs-script/blob/master/src/CSScriptLib/src/CSScriptLib/samples.cs)
- VS projects for script [hosting client applications](https://github.com/oleg-shilo/cs-script/tree/master/src/CSScriptLib/src) targeting different .NET platforms.

***

#### _Setting up Evaluator_

Any application hosting CS-Script engine can execute C# code containing either fully defined types or code fragments (e.g. methods). It is important to note that CS-Script is neither a compiler nor an interpreter/evaluator. It is rather a runtime environment that relies on the code compilation by the standard compiling toolset available with any .NET installation. The first compiling service CS-Script was integrated with is CodeDom. It is the very original compiler-as-service that was available starting from the first release of .NET Framework.

While many may not consider CodeDom as a true 'compiler-as-service', it actually is. The problem with CodeDom API is that it's inconvenient and require a great deal of manual runtime configuration. And it is exactly what CS-Script is addressing.

Later, some alternative proprietary compiler-as-service solutions became available. First Mono Evaluator and then Roslyn. Both demonstrated a completely different approach and understanding of what a good scripting API should look like.

Thus, all three scripting platforms were inconsistent with respect to each other and only partially overlapping functionality-wise. And this is where CS-Script comes to the rescue. It provides one unified generic interface transparent to the underlying compiler technology.

**_With the latest development in the .NET ecosystem, CodeDom and Mono have been discontinued. Thus, CS-Script implements its own equivalent of CodeDom ([read more](https://github.com/oleg-shilo/cs-script/wiki/Choosing-Compiler-Engine))._**

You can have your script code executed by one of three supported compilers without affecting your hosting code.

The code below demonstrates creating a scripted method.

```C#
dynamic script = CSScript.Evaluator
                         .LoadMethod(@"int Multiply(int a, int b)
                                       {
                                           return a * b;
                                       }");

int result = script.Multiply(3, 2);
```

By default, `CSScript.Evaluator` references the Roslyn compiler. However, you can change this behaviour globally by re-configuring the default compiler:

```C#
CSScript.EvaluatorConfig.Engine = EvaluatorEngine.Roslyn;
CSScript.EvaluatorConfig.Engine = EvaluatorEngine.CodeDom;
```

Alternatively, you can access the corresponding compiler via a dedicated member property:

```C#
CSScript.RoslynEvaluator.LoadMethod(...
CSScript.CodeDomEvaluator.LoadMethod(...
```

You may want to choose one or another engine depending on the scripting scenario. In most cases, `Roslyn` engine (default) is a good choice, as it does not require any other dependencies on the hosting environment except .NET 5 runtime (and the CS-Script package itself). Whereas `CodeDom` is more flexible but requires .NET SDK ([read more](https://github.com/oleg-shilo/cs-script/wiki/Choosing-Compiler-Engine#compiler-technology-comparison)).

Every time a `CSScript.*Evaluator` property is accessed, a new instance of the corresponding evaluator is created and returned to the caller. Though this can be changed by re-configuring the evaluator access type to return the reference to the global evaluator object:

```C#
CSScript.EvaluatorConfig.Access = EvaluatorAccess.Singleton;
```

#### Evaluator API Naming Convention

| Name |Action| Key Points| 
|:---|:---|:---|
|`Compile*`|**compiles** script content into an assembly, loads the assembly into `AppDomain.Current` and returns the `Assembly` object.| Compiles script and returns the loaded Assembly object.|   
|`Load*`| compiles script content into an assembly, loads the assembly into `AppDomain.Current`,  **loads** (instantiates) the script type, returns script object.| Compiles script and returns the loaded script object (the instance of the type defined in the script assembly)| 
|`*File`|takes the script content as an ordinary C# file (file path)|The input is a C# code specified by the file path| 
|`*Code`|takes the script content as an ordinary C# code (string)|The input is a C# code specified as a runtime string| 
|`*Method`|takes the script content fragment (e.g. method body) of C# code (string)|The input is a C# fragment of a standard C# code class definition|
|`CompileAssemblyFromCode`|takes the script content as an ordinary C# code (string), compiles it and returns the path to the compiled assembly| Compiles C# content **without loading the assembly** into the AppDomain and returns the assembly file path. Useful for ahead-compilation (caching) of the scripts by the host application. Or anything that requires the script to exist as an external file that is not (immediately) loaded into the application process.|   
|`CompileAssemblyFromFile`|takes the script content as an ordinary C# file (file path) compiles it and returns the path to the compiled assembly |Compiles C# content **without loading the assembly** into the AppDomain and returns the assembly file path. Useful for ahead-compilation (caching) of the scripts by the host application.Or anything that requires the script to exist as an external file that is not (immediately) loaded into the application process.|   

#### Debugging

If you want to debug your script, you will need to indicate that the script needs to be compiled with debug info available. You can do it via `EvaluatorConfig.DebugBuild`:

```C#
CSScript.EvaluatorConfig.DebugBuild = true;

dynamic script = CSScript.RoslynEvaluator
                         .LoadMethod(@"public (int, int) func()
                                       {
                                           return (0,5);
                                       }");

(int, int) result = script.func(); // put the breakpoint at the start of this line, and when it breaks, you just "step in" (e.g. F11).
```  

#### _Executing scripts_

##### _Creating objects_

The evaluator allows executing code containing the definition of a type (or multiple types):

```C#
Assembly printer = CSScript.Evaluator
                           .LoadCode(@"using System;
                                       public class Printer
                                       {
                                           public void Print() =>
                                               Console.WriteLine(""Printing..."");
                                       }");
```

Alternatively, you can compile code containing only method(s). In this case, Evaluator will wrap the method code into a class definition (with class name `DynamicClass`):

```C#
Assembly calc = CSScript.Evaluator
                        .CompileMethod(@"int Multiply(int a, int b)
                                         {
                                             return a * b;
                                         }");
```

Using raw script assembly is possible (e.g. via Reflection) but not very convenient. Thus, access to the script members can be simplified by using `Evaluator.Load*`, which compiles the code and returns the instance of the first class in the compiled assembly (for almost every `Compile*()` there is an equivalent `Load*()`):

```C#
dynamic calc = CSScript.Evaluator
                       .LoadMethod(@"int Multiply(int a, int b)
                                     {
                                         return a * b;
                                     }");

int result = calc.Multiply(3, 2);
```

Note that in the code above, the method `Multiply` is invoked with the 'dynamic' keyword, meaning that the host application cannot do any compile-time checking in the host code. In many case,s it is OK, though sometimes it is desirable that the script object is strongly typed. The easiest way to achieve this is to use interfaces:

```C#
public interface ICalc
{
    int Add(int a, int b);
}
...
ICalc script = (ICalc)CSScript.Evaluator
                              .LoadCode(@"using System;
                                          public class Script : ICalc
                                          {
                                              public int Add(int a, int b)
                                              {
                                                  return a + b;
                                              }
                                          }");
int result = script.Add(1, 2);
```

Note that you can also use an _interface alignment_ (duck-typing) technique, which allows 'aligning' the script object to the interface even if the script defines only the interface methods but not the whole class. It is achieved by the evaluator wrapping the script object into a dynamically generated proxy of the interface (e.g. `ICalc`) type:

```C#
ICalc calc = new_evaluator.LoadMethod<ICalc>("int Add(int a, int b) => a + b;");
var result = calc.Add(7, 3);
```

When it comes to the execution of simple C# expressions, then `Eval` is arguably the best approach:

```C#
int sum = CSScript.Evaluator.Eval("6 + 3");
```

Though you can use this method even for more comprehensive scenarios: 

```C#
var calc = CSScript.Evaluator
                   .Eval(@"using System;
                           public class Script
                           {
                               public int Sum(int a, int b)
                               {
                                   return a+b;
                               }
                           }
                           return new Script();");

int sum = calc.Sum(1, 2);
```

**Note**
The v4.8.3 release supports scripting from applications published with PublishSingleFile (Roslyn [defect #50719](https://github.com/dotnet/roslyn/issues/50719)). Thanks to the workaround described [here](https://github.com/andersstorhaug/SingleFileScripting), CS-Script provides a transparent way for supporting this deployment scenario. Thus, the following code will work just fine regardless of how you built/published your application:

The complete sample can be found [here](https://github.com/oleg-shilo/cs-script/blob/master/src/CSScriptLib/src/Client.SingleFileBuild/Program.cs).


#### Creating delegates

Evaluator also allows compiling method scripts into class-less delegates:

```C#
 var add = new_evaluator.CreateDelegate(@"int Add(int a, int b)
                                              => a + b;");

 int result = (int)add(7, 3);
```

In the code above, `CreateDelegate` returns `MethodDelegate<T>`, which is semi-dynamic by nature. It is strongly typed by a return type and dynamically typed (thanks to 'params') by method parameters:

```C#
public delegate T MethodDelegate<T>(params object[] parameters);
```

Note, when using `CreateDelegate`, CLR cannot distinguish between arguments of type `params object[]` and any other array (e.g. `string[]`). You may need to do one extra step to pass array args. You will need to wrap them as an object array:

```C#
var getFirst = CSScript.Evaluator
                       .CreateDelegate<string>(@"string GetFirst(string[] values)
                                                 {
                                                     return values[0];
                                                 }");

string[] values = "aa,bb,cc".Split(',');

// cannot pass values directly
string first = getFirst(new object[] { values });
```

Though if a strongly typed delegate is preferred, then you can use `LoadDelegate` instead:

```C#
Func<string[], string> getFirst = CSScript.Evaluator
                                       .LoadDelegate<Func<string[], string>>(
                                               @"string GetFirst(string[] values)
                                                 {
                                                     return values[0];
                                                 }");
                                                 
string[] values = "aa,bb,cc".Split(',');

string result = getFirst(values);
```

##### _Referencing assemblies_

The script can automatically access all types of the host application without any restrictions, but according to the type's visibility (public vs. private). Thus, the evaluator references (by default) all loaded assemblies of the current AppDomain. Meaning that from the script, you can access all the assemblies of the current `AppDomain` of your host application.

Additionally, you can also reference any custom assembly:

```C#
IEvaluator evaluator = CSScript.Evaluator;
string code = "<some C# code>"; // IE ICalc implementation

evaluator.Reset(false); // clear all ref assemblies

dynamic script = evaluator
    .ReferenceAssembliesFromCode(code)
    .ReferenceAssembly(Assembly.GetExecutingAssembly())
    .ReferenceAssembly(Assembly.GetExecutingAssembly().Location)
    .ReferenceAssemblyByName("System")
    .ReferenceAssemblyByNamespace("System.Xml")
    .TryReferenceAssemblyByNamespace("Fake.Namespace", out var resolved)
    .ReferenceAssemblyOf(this)
    .ReferenceAssemblyOf<XDocument>()
    .ReferenceDomainAssemblies()
    .LoadCode<ICalc>(code);

int result = script.Add(13, 2);

```

##### _Referencing other dependencies_

While you can reference the assemblies from the hosting code (recommended approach), an alternative mechanism for referencing dependencies (excluding NuGet packages) from the script itself is also available. This method is the only dependency definition mechanism available for CS-Script CLI execution since there is no hosting code.

This referencing approach is based on the CS-Script special in-script directives `//css_*`. These directives are placed directly in the code and allow:
- Referencing assemblies with [//css_reference](https://github.com/oleg-shilo/cs-script/wiki/Script-Syntax#directive-css_reference)
- Importing other scripts with [//css_include](https://github.com/oleg-shilo/cs-script/wiki/Script-Syntax#directive-css_include)<br>
  This directive is a lighter version of [//css_import](https://github.com/oleg-shilo/cs-script/wiki/Script-Syntax#directive-css_inmport). `//css_include` is a preferred option in most cases, as you only need to use `//css_import` if you are importing a script that already has _static main_ colliding with the _static main_ of your primary script in CLI scenarios.<br>
  _While CodeDom engine supports `//css_include` fully, Roslyn engine does it with [limitations](https://github.com/oleg-shilo/cs-script/wiki/Choosing-Compiler-Engine#pros-and-cons).
  Thus, Roslyn API does not allow multi-module scripting. Meaning that when importing the scripts, CS-Script simply merges imported scripts with the primary script into a single combined script. And this in turn can potentially lead to C# syntax errors (e.g. namespaces collisions)._

If, for whatever reason, you want to disable referencing assemblies and importing other scripts and referencing assemblies from your script code. You can disable it as below:

```c#
CSScript.Evaluator
        .With(eval => eval.DisableReferencingFromCode = true)
        .CompileCode(...)
```

All scripts being executed by Evaluator are processed the same way as any other scripts executed via CLI (with only a few minor exceptions). For example, you can use the [//css_precompiler](https://github.com/oleg-shilo/cs-script/wiki/Script-Syntax#directive-css_precompiler) directive with your hosted script. However, in the hosted scenario, you do not have to have the precompiler as an external file (.cs/.dll). Since, as opposed to CLI, you have the power of defining behaviour in the host application, you can add script precompilation (preprocessing) as a lambda expression of your evaluator call:

```c#
dynamic script = CSScript.Evaluator
    .WithPrecompiler(script =>
                     {
                         script.Content = "#define MY_DEFINE" + NewLine + script.Content;
                         return true;
                     })
    .LoadMethod("""
        string foo()
        {
            #if MY_DEFINE
            return "MY_DEFINE is defined";
            #else
            return "MY_DEFINE is not defined";
            #endif
        }
        """);

var result = script.foo();
``` 

_Note: this feature is available in v4.14.13 and higher._

##### _Referencing NuGet packages_

In any language that supports package management, provisioning the runtime execution of a routine from the package requires two logical steps:

1. Installing the package on the runtime environment. 
   This is done outside of the script being executed.
2. Importing/referencing the package routine.
   This is done from the script (e.g. `using <package namespace>;`).

Executing hosted scripts with CS-Script follows the very same paradigm.
The host application is responsible for preparing the script dependencies (ensuring the availability of NuGet packages and assemblies). That's why if you have `//css_nuget <package-name>` in your hosted script, it will be ignored. 

_Note, this is very different to the [CLI script execution](https://github.com/oleg-shilo/cs-script/wiki/CLI-Script-Execution), which takes care of the whole dependency deployment business._

***

##### _**Script unloading - avoiding memory leaks**_

Prior .NET Core 3.0, CLR had a fundamental by-design constraint/flaw that was preventing loaded assemblies from being unloaded. This, in turn, had a dramatic usability impact on scripting, as the script being executed must be loaded in a caller AppDomain as an assembly.

> Thus, once the script (as in fact any assembly) is loaded, it cannot be unloaded. This leads to the situation when the AppDomain is stuffed with abandoned assemblies, and a new one is added every single time a new script is executed. This behaviour is a well-known design flaw in the CLR architecture. It has been reported, acknowledged by Microsoft as a problem, and ... eventually dismissed as "hard to fix". Instead of fixing it, MS offered a workaround - "a dynamically loaded assembly should be loaded into a remote temporary AppDomain, which can be unloaded after the assembly routine execution".<br>
A convenient script unloading based on "Remote AppDomain" workaround was available in CS-Script from the first release - class `AsmHelper`. Though it's no longer distributed with CS-Script as "Remote AppDomain" workaround is no longer recommended due to the native CLR support for assembly unloading in the latest .NET Core releases. Though if you are interested, you can find it [here](https://github.com/oleg-shilo/cs-script.net-framework/blob/245bcb58db8be9f2ff47fffcd77240d971c7b978/Source/CSScriptLibrary/AsmHelper.cs).


Eventually, after 17 years of delay, the assembly unloading became available with the introduction of the `AssemblyLoadingContext.IsCollectible`. CS-Script offers a convenient extension method `Assembly.Unload()` for that:

```C#
dynamic script = CSScript.Evaluator
                         .With(eval => eval.IsAssemblyUnloadingEnabled = true)
                         .LoadMethod(@"public object Func()
                                       {
                                           return new[] {0,5};
                                       }");

var result = script.Func();

var scriptAssemblyType = (Type)script.GetType();

scriptAssemblyType.Assembly.Unload();

```

Note that assembly unloading needs to be enabled first by setting `IEvaluator.IsAssemblyUnloadingEnabled = true`. It is disabled by default because this .NET feature comes with some limitations. **_One of them is that collectible (unloadable) assemblies cannot be referenced from any dynamically loaded assembly (e.g. scripts)._**
Due to this limitation, even though minor, you should enable unloading only if it is truly required.

#### Publish a single-file app

_.NET Documentation: [single file deployment](https://learn.microsoft.com/en-us/dotnet/core/deploying/single-file/overview?tabs=cli#publish-a-single-file-app)_

Publishing a single file requires special mention. 
The whole concept of a single-file deployment is based on the idea that the application does not have any dependency on external files. Thus, when hosting CS-Script in such applications, the script engine cannot use any external compilers (dotnet.exe or csc.exe). This means that the only compiler that cand be used for that is Roslyn.

However, Roslyn has the problem of this scenario, as it cannot reference the assemblies that are not loaded from the file, like the host application. 
Fortunately, there is Roslin's special scripting format that allows implementing single-file scenarios: `SharpParseOptions.kind = SourceCodeKind.Script`.
The [sample included](https://github.com/oleg-shilo/cs-script/issues/src/CSScriptLib/src/Client.SingleFileBuild/Program.cs) in the repository.

There is a caveat, though. The sample shows how one can host the scripting engine directly in the host application. However, such a sample only works for publishing with `--self-contained false` switch. "Is it a Roslyn bug or a designer feature?" is not clear.

However, during the work on the support issue, it has been discovered that the `--self-contained true` switch works OK if the script engine is hosted in a class library (assembly) that is referenced by the host application. Ironically, his shooting change breaks `--self-contained false` switch.

While choosing a specific hosting model can help you with single-file app, it cannot be considered elegant. 

The cause of such behaviour is unknown and lies in the depths of the Roslyn implementation. 

You can find the whole discussion here: https://github.com/oleg-shilo/cs-script/issues/343#issuecomment-2841878623


##### _**Tips and Hints**_

- When running on Windows, you may need to initiate your host application to the specific Apartment Threading Model (STA vs. MTA). This is needed, for example, when you display a file selection dialogue from your script. Since Apartment Thread cannot be changed after the process starts, you have to make the decision about Apartment threading when you compile your host application (not the script) and place `STAThread`/`MTAThread` attribute in your static main of the host application.

- When it comes to the interaction between the script and the host application, it makes sense to consider it as the interaction of an application and the assemblies it loads at runtime. Thus, all public types of the host application are visible from the referenced assemblies. You can still pass even the types that are unknown to this assembly, but in this case, the type needs to be "downgraded" to a more generic one (e.g. `object`).  

- Another important point is that all the limitations of the CLR still need to be dealt with when you are implementing scripted scenarios. Thus, assembly unloading or memory leaks triggered by the .NET default event notification implementation will need to be addressed in one way or another (see an interesting discussion on the topic [here](https://github.com/oleg-shilo/cs-script/issues/109#issuecomment-372925006)).

- Error handling can be tricky with scripting. The errors that are the result of the script's business logic are trivial to handle with a canonical exception handling technique. But the errors that are the result of the script definition mistake (e.g. syntax errors) require extra attention. Thus, any script syntax error will throw a special type of exception - `CompilerException`:<br>
![](https://raw.githubusercontent.com/wiki/oleg-shilo/cs-script/res/compiler_ex.png)

- When building a self-contained host application, you need to take special care of how you structure and build your application.
This thread provides a complete breakdown of the problem and the working samples: [issue#343-comment](https://github.com/oleg-shilo/cs-script/issues/343#issuecomment-2841878623)

***

_**Conclusion**_

This article briefly described the hosting API, but you will find more samples [here](https://github.com/oleg-shilo/cs-script/blob/master/src/CSScriptLib/src/CSScriptLib/samples.cs).

The hosting API itself is made the compiler transparent so in terms of development effort, it doesn't matter which compiler you use. However, it doesn't mean that both compilers are offering the same functionality. The next article [[Choosing Compiler Engine|Choosing Compiler Engine]] will help you to choose the compiler most suitable for your task.
