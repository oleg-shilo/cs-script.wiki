<table style="font-size: 0.7em;font-style: italic;">
<tr > <td colspan="2" style="background: #FFE3C6;">Since porting CS-Script on .NET 5 the documentation is still in the process of being refined and cleared from the legacy content. <br>Thus it may contain some minor inaccuracies until  both statuses below are set to full and complete or this disclaimer is removed.</td> </tr>
<tr> <td>.NET 5 accuracy status: </td> <td><span style="color: red;">partial</span></td> </tr>
<tr> <td>Review/update status: </td> <td><span style="color: red;">pending</span></td> </tr>
</table>

---
_Note this page describes how to enable C# 7 (and above) support for standalone script execution (CLI)._ 

## Usage
Starting from v3.25.0 CS-Script does support execution of C# 7.0 scripts. 

You can enable C#7 syntax support by setting CSSCodeProvider.v4.6.dll (or CSSRoslynProvider.dll in later releases) as your CS-Script code provider. You can do this globally via command line interface (CLI) or via configuration console:

_CLI_

```
cscs.exe -config:set:UseAlternativeCompiler=%CSSCRIPT_DIR%\lib\CSSRoslynProvider.dll
```
In later releases you can use simplified command:
```
cscs.exe -config:set:roslyn
```

_Config Console_

![image](http://download-codeplex.sec.s-msft.com/Download?ProjectName=csscriptsource&DownloadId=1478966)

Alternatively you can indicate using C# 7 syntax directly in script code:
```C#
//css_args -provider:%CSSCRIPT_DIR%\lib\CSSRoslynProvider.dll
//css_ref %CSSCRIPT_DIR%\lib\Bin\Roslyn\System.ValueTuple.dll
using System;

class Script
{
    static public void Main()
    {
```

***

Unfortunately the default .NET compilers only provide support for C# 5. Both C# 6 and C# 7 syntax flavors are only supported via external compiling services Roslyn. 

The default CS-Script distribution includes Roslyn services but they are not activated by default. You can enable them by activating CS-Script wrapper for Roslyn services `CSSRoslynProvider.dll`. The activation instructions are above in this section.   

Another puzzling C# 7 deployment decision Microsoft has made is about support for tuples. Even with Visual Studio 2017 tuples syntax is no available by default. You need to activate it by importing [NuGet ValueTuple](https://www.nuget.org/packages/System.ValueTuple/) package in every Visual Studio project that uses tuple syntax. Of course you can follow this approach and include the same NuGet package or the direct reference to the `System.ValueTuple.dll` in every script you execute. However arguably a better approach is to configure CS-Script to include reference `System.ValueTuple.dll` automatically for all scripts: 
_CLI_
```
cscs.exe -config:set:DefaultRefAssemblies="System.Core;System.Linq;System.ValueTuple.dll;"
cscs.exe -config:set:SearchDirs="%CSSCRIPT_DIR%\lib;%CSSCRIPT_INC%;%CSSCRIPT_DIR%\lib\Bin\Roslyn;"
```
First command above adds `System.ValueTuple.dll` to the already defined auto referenced assemblies (System.Core and System.Linq). And second one ensures `System.ValueTuple.dll` can be found by adding it's location (`%CSSCRIPT_DIR%\lib\Bin\Roslyn`) to the probing directory. 