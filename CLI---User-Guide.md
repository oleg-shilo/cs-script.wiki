<table style="font-size: 0.7em;font-style: italic;">
<tr > <td colspan="2" style="background: #FFE3C6;">Since porting CS-Script on .NET 5 the documentation is still in the process of being refined and cleared from the legacy content. <br>Thus, it may contain some minor inaccuracies until  both statuses below are set to full and complete or this disclaimer is removed.</td> </tr>
<tr> <td>.NET 5 accuracy status: </td> <td><span style="color: red;">full</span></td> </tr>
<tr> <td>Review/update status: </td> <td><span style="color: red;">complete</span></td> </tr>
</table>

---
## Deployment

As many other tools CS-Script provides an intensive command line interface that can be used from shell/terminal (e.g. Bash, PowerShell, command-prompt). This interface is particularly useful for environments like Linux, where working from terminal is a predominate development approach.

CS-Script deployment model is based on two distinctive distribution approaches:
* __*Manual*__ 

  Applicable for Windows, Linux, Mac. Basically it is an XCopy approach when you can bring on the target system CS-Script binaries that you need. Typically, it is the script engine executables and some dependency assemblies. All the required files are can be found on the [Releases page](https://github.com/oleg-shilo/cs-script/releases) in the `cs-script.win.v*.7z` or `cs-script.linux.v*.7z` files.
  <br>

* __*Automated*__

  You can use either an automated deployment on Windows (Choco) or a simple terminal command on Linux. The details can be found [here](https://github.com/oleg-shilo/cs-script/wiki/CLI-Script-Execution#installing-cs-script).
  
## Quick Start

#### _Creating and executing sample script_

  * `css -new sample.cs` - creates a sample _sample.cs_ script file. 
  * `css sample.cs` - execute _sample.cs_ script

Note, the content of the sample file may vary depending on the CS-Script version). Thus, in the sample below an older version of the script engine uses `-s` ("print sample") command to generate the scripts.

_Produced sample.cs file:_
```C#
using System;
using System.Windows.Forms;

class Script
{
    static void Main(string[] args)
    {
        for (int i = 0; i < args.Length; i++)
            Console.WriteLine(args[i]);

        MessageBox.Show("Just a test!");
    }
}
```  

  ![](res/sample.gif)

#### _Hints and tips_

- You can print the list of all supported commands with `cscs -cmd`
- You can access help for a specific command by typing `?` after the command name (e.g. `cscs -syntax -?`)
- You can print the whole overview of CS-Script specific C# directives with `cscs -syntax`

- The most common/useful CS-Script directives that you can specify directly in the script are:
  - `//css_ref *` - [reference assembly](https://github.com/oleg-shilo/cs-script/wiki/Script-Syntax#directive-css_reference)
  - `//css_inc *` - [include/import another script](https://github.com/oleg-shilo/cs-script/wiki/Script-Syntax#directive-css_include)
  - `//css_nuget *` - [reference nuget package](https://github.com/oleg-shilo/cs-script/wiki/Script-Syntax#directive-css_include)

- When referencing external files with `//css_` directives (e.g. `//css_inc`) it is important to be aware about the way CS-Script resolves relative paths. 

  If a relative file path is specified with a single-dot prefix it will be automatically converted into an absolute
path with respect to the location of the file containing the directive being resolved. Otherwise, it will be resolved with respect to the process _current directory_.

   If for whatever reason it is preferred to always resolve path expression with respect to the parent script location you can configure the script engine to do it with the following command:
   ```
   css -config:set:ResolveRelativeFromParentScriptLocation=true
   ```  

- With the `-pc` switch you can define a _[precompiler script](https://www.cs-script.net/cs-script/help-legacy/precompilers.html)_ that allows pre-processing the primary script content prior its execution. Precompilation allows achieving pretty advanced functionality usually available in some advanced AOP framework. For example code decoration, macros unfolding etc.

- Instead of passing arguments from the command line, you specify them directly in the script code with `//css_args` [directive](https://www.cs-script.net/cs-script/help-legacy/Embedded_Arguments.html).

- The most frequently used command line arguments can be specified in the global configuration so they will be automatically added during the execution for all scripts (e.g. suppressing warnings).

- On Windows/.NET you can pass `//x` as the very last argument of the script and this will trigger a _Debug.Assert_ on entering the script code. This way you can attach system wide debugger and debug the script:
  ```
  css print.cs "Hello World!" //x
  ``` 

## Command Line Interface
_Note, this section does not cover the whole CLI but only highlights its most important elements. The whole CLI documentation can be generated with `cscs -?` command. You can also access its latest copy [here](https://github.com/oleg-shilo/cs-script/blob/master/help.txt)._

Below are only a few cod commands samples: 

----

#### Command: _**"version"**_

Syntax: `css -ver` (or just `css`)

Description: Prints full information about the current CS-Script environment.

![](res/ver.gif)

----

#### Command: _**"commands"**_ 

_Syntax:_ `css -cmd` 

_Description:_ Prints list of supported commands (arguments).

_Syntax:_ `css -cmd ?` 

_Description:_ Prints description of an individual command.

![](res/cmd.gif)

----
#### Command: _**"build executable - EXE"**_ 
_Syntax:_ `css -e <script_file>`

Description: Compiles script into an application executable.

![](res/exe.gif)

#### Command: _**"build class library - DLL"**_ 
_Syntax:_ `css -cd <script_file>`

Description: Compiles script into a class library assembly.

![](res/dll.gif)


----
#### Command: _**"compiler options"**_ 
_Syntax:_ `css -co:<options> <script_file>`

_Description:_ Passes user specified options into C# compiler. 

The sample below demonstrates how to compile unsafe code. Any unsafe code requires passing `/unsafe` parameter to the C# compiler:

```C#
using System;
using static dbg;

unsafe void main()
{
    int i = 25;
    SquarePtrParam(&i);
    print(i);
}

unsafe void SquarePtrParam(int* p)
{
    *p *= *p;
}
```

![](res/unsafe.gif)

---

#### Command: _**"auto-class"**_

_Syntax:_ `css -ac[:<0|1|2|out>] <script_file>`

_Description:_ Decorates classless C# script code with a class definition prior the execution.

NOTE, this is working but an obsolete API and it is recommenced that you use .NET native feature "top-level statement" instead:

```txt
css -new:toplevel script.cs`.
```

The content of `script.cs` script:

```C#
using System;
using System.IO;
using System.Diagnostics;
using static dbg; // for print() extension
using static System.Environment;

print("Script: ", GetEnvironmentVariable("EntryScript"));

@".\".list_files();

static class extensions
{
    public static void list_files(this string path)
        => Directory
               .GetFiles(path)
               .print();
}
```

And when executed:

```txt
D:\dev\>css sample.cs
Script:  D:\dev\sample.cs
{string[]} - Length: 15 items
  [0]: ".\-code.header"
  [1]: ".\cscs.deps.json"
  [2]: ".\cscs.dll"
  [3]: ".\cscs.exe"
  [4]: ".\cscs.runtimeconfig.json"
  [5]: ".\css.cs"
  [6]: ".\csws.deps.json"
  [7]: ".\csws.dll"
  [8]: ".\csws.exe"
  [9]: ".\csws.runtimeconfig.json"
  [10]: ".\Microsoft.CodeAnalysis.CSharp.dll"
  [11]: ".\Microsoft.CodeAnalysis.CSharp.Scripting.dll"
  [12]: ".\Microsoft.CodeAnalysis.dll"
  [13]: ".\Microsoft.CodeAnalysis.Scripting.dll"
  [14]: ".\ttt.cs"
```

---

#### Command: _**"pre-compiler"**_ 
_Syntax:_ `cscs -pc:<precompiler_file> <script_file>`

_Description:_ Specifies custom precompiler. This can be either script or assembly an file.
(see https://www.cs-script.net/cs-script/help-legacy/precompilers.html)

```
-pc           - If no file specified it prints the code template for the custom precompiler.
-pc:print     - Prints the code template for the custom precompiler.
-pc:nodefault - Prevents loading any built-in precompilers. 
                (E.g. The one for removing shebang before the execution. Auto-class precompiler 
                - classless script decorator)
-pc:<file 1>[,<file N>]
              - Precompiles the script with the specified precompiler(s).
```

Script recompilation is a powerful mechanism somewhat similar to the C++ precompilation. It gives user an unrestricted ability to massage (modify) the source code just before it's fed to the compiler. The feature can be extremely valuable for adding language features that are not directly available in C#. Anything from executing encrypted scripts to advanced DSL features.

The following is a script sample that uses [heshdef.cs](https://github.com/oleg-shilo/cs-script.net-framework/blob/master/Source/deployment/samples/Precompilers/AdvancedSamples/Precompilers/hashdef.cs) precompiler to support C++ style `#define` macros for C#:

_Note, the sample uses `//css_pc` directive directly in the script C# code. This directive is a full equivalent of `-pc` CLI command._

```C#
//css_pc hashdef
using System;

#define PRINT Console.WriteLine
#define USER Environment.UserName.GetHashCode()
#define GRITTING $"Hello {USER}!"

class Script
{
    static public void Main()
    {
        PRINT(GRITTING);
    }
}
```
![](res/pre.gif) 