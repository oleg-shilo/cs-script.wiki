<table style="font-size: 0.7em;font-style: italic;">
<tr > <td colspan="2" style="background: #FFE3C6;">Since porting CS-Script on .NET 5 the documentation is still in the process of being refined and cleared from the legacy content. <br>Thus, it may contain some minor inaccuracies until  both statuses below are set to full and complete or this disclaimer is removed.</td> </tr>
<tr> <td>.NET 5 accuracy status: </td> <td><span style="color: red;">partial</span></td> </tr>
<tr> <td>Review/update status: </td> <td><span style="color: red;">pending</span></td> </tr>
</table>

---
_The content of this page is preliminary and is not applicable to any available release._

Adding CS-Script engine and Roslyn integration to the application.

Add package (.NET Core)
```
dotnet add package CS-Script.Core 
```
Get package (.NET)
```
Install-Package CS-Script.lib.Roslyn
```
Executing the scripts. Selecting the engine is an optional step that is only required for _.NET (full)_ but not for _.NET Core_:
```C#
// Next line isn't needed on .NET Core as Roslyn is the only engine available for it. 
CSScript.EvaluatorConfig.Engine = EvaluatorEngine.Roslyn; 
                
dynamic script = CSScript.Evaluator
                         .LoadCode(@"using System;
                                     public class Script
                                     {
                                         public int Sum(int a, int b)
                                         {
                                             return a+b;
                                         }
                                     }");

var result = script.Sum(7, 3);
```

Debugging scripts is now possible for both .NET and .NET Core runtimes. You can use either VS "Step into (F11)" or place a breakpoint into the script.

```C#
CSScript.EvaluatorConfig.DebugBuild = true;
                
var product = CSScript.Evaluator
                      .CreateDelegate<int>(@"int Product(int a, int b)
                                             {
                                                 System.Diagnostics.Debugger.Break();
                                                 return a * b;
                                             }");

int result = product(3, 2);
```