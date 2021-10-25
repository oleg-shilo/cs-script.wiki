<table style="font-size: 0.7em;font-style: italic;">
<tr > <td colspan="2" style="background: #FFE3C6;">Since porting CS-Script on .NET 5 the documentation is still in the process of being refined and cleared from the legacy content. <br>Thus, it may contain some minor inaccuracies until  both statuses below are set to full and complete or this disclaimer is removed.</td> </tr>
<tr> <td>.NET 5 accuracy status: </td> <td><span style="color: red;">partial</span></td> </tr>
<tr> <td>Review/update status: </td> <td><span style="color: red;">pending</span></td> </tr>
</table>

---
### CS-Script.Core
This is the minimal package for hosting the script engine in .NET Core applications. 

It is the only package that you need to have CS-Script running on any .NET Core application. The scripts are always executed with Roslyn. It is the only compilation engine available under .NET Core.

**Content:**<br/> 
&nbsp;&nbsp;&nbsp;&nbsp;CSScriprLib.dll<br/>

**Dependency packages:**<br/> 
&nbsp;&nbsp;&nbsp;&nbsp;System.Runtime.Loader<br/>
&nbsp;&nbsp;&nbsp;&nbsp;Microsoft.CodeAnalysis.Scripting.Common<br/>
&nbsp;&nbsp;&nbsp;&nbsp;Microsoft.CodeAnalysis.CSharp.Scripting<br/>
&nbsp;&nbsp;&nbsp;&nbsp;Microsoft.Extensions.DependencyModel<br/> 

---

### CS-Script.lib.Roslyn
This is the minimal package for hosting the script engine in .NET (full) applications. 

It is the only package that you need to have CS-Script _Roslyn-engine_ running on any .NET (full) application. While this package also allows script execution with _CodeDom-engine_, using Roslyn is essential for executing scripts of the C# 7.0 syntax.


**Content:**<br/> 
&nbsp;&nbsp;&nbsp;&nbsp;none<br/>

**Dependency packages:**<br/> 
&nbsp;&nbsp;&nbsp;&nbsp;Microsoft.CodeAnalysis.CSharp.Scripting<br/>
&nbsp;&nbsp;&nbsp;&nbsp;CS-Script.lib<br/>

---

### CS-Script

This is the complete package for hosting the script engine in .NET (full) applications. It also contains the samples demonstrating how to use all three available compilation engines (Roslyn,  Mono and CodeDom) as well as the CS-Script legacy native interface.

**Content:**<br/> 
&nbsp;&nbsp;&nbsp;&nbsp;Scripting.native.cs<br/>
&nbsp;&nbsp;&nbsp;&nbsp;Scripting.evaluator.cs<br/>
&nbsp;&nbsp;&nbsp;&nbsp;Scripting.Extensions.cs<br/>

**Dependency packages:**<br/> 
&nbsp;&nbsp;&nbsp;&nbsp;CS-Script.bin <br/>

----

### CS-Script.bin

This is the complete package containing all binaries for hosting the script engine in .NET (full) applications. 

It is the package that you need to have CS-Script with all three compilation engines enabled:
- Roslyn
- Mono
- CodeDom

**Content:**<br/> 
&nbsp;&nbsp;&nbsp;&nbsp;CSScriptLibrary.dll<br/>

**Dependency packages:**<br/> 
&nbsp;&nbsp;&nbsp;&nbsp;Microsoft.CodeAnalysis.CSharp.Scripting<br/>
&nbsp;&nbsp;&nbsp;&nbsp;Mono.CSharp.dll<br/>

----

### CS-Script.RoslynProvider

This is the complete package for hosting the script engine in .NET (full) applications. Apart from having all binaries required for the all three available compilation engines (Roslyn,  Mono and CodeDom) it also contains the integration module (`CSSRoslynProvider.dll`) that allows _CodeDom_ compilation engine and the CS-Script legacy native interface to process C# 7.0 syntax.

**Content:**<br/> 

&nbsp;&nbsp;&nbsp;&nbsp;CSSRoslynProvider.dll<br/>
&nbsp;&nbsp;&nbsp;&nbsp;Scripting.native.Roslyn.cs<br/>

**Dependency:**<br/> 
&nbsp;&nbsp;&nbsp;&nbsp;CS-Script.bin<br/>
&nbsp;&nbsp;&nbsp;&nbsp;Microsoft.Net.Compilers<br/>

----

### CS-Script.lib
This is the minimal package for referencing CS-Script engine from .NET (full) applications. It contains only the CS-Script class library `CSScriptLibrary.dll`.


**Content:**<br/> 
&nbsp;&nbsp;&nbsp;&nbsp;CSScriptLibrary.dll<br/>

**Dependency:**<br/> 
&nbsp;&nbsp;&nbsp;&nbsp;none<br/>