## Installing CS-Script

### Installing dependencies

CS-Script requires .NET 5 or higher: https://dotnet.microsoft.com/download/dotnet.
CS-Script relies on .NET tools (compilers) when it executes scrips. Meaning that you will need to ensure a complete .NET suite (that includes SDK) is installed.

Interestingly enough you can use CS-Script on a system that only has .NET Runtime installed but no SDK (.NET tools). This is because one of the supported engines, Roslyn, does not require any extra tools. Though it does have [some limitations](https://github.com/oleg-shilo/cs-script/wiki/Choosing-Compiler-Engine#cs-script-cli-1).

### Installing CS-Script engine

#### Installing as a package on Windows 

The simplest way to start using CS-Script is to install it from Chocolatey, which is a repository for the Windows software packages. Chocolatey it is a Windows version of Linux _apt-get_. CS-Script can be installed with the following command:

```txt
C:\> choco install cs-script
```

#### Installing a package on Linux

If you want to install CS-Script on Linux (e.g. Ubuntu) you can use Debian package included in every release.

You can copy the terminal command for the specific release from the corresponding release page on the [Releases](https://github.com/oleg-shilo/cs-script/releases). Below is an example of the command for installing CS-Script version 4.1.0.0.

```txt
repo=https://github.com/oleg-shilo/cs-script/releases/download/v4.1.0.0/; file=cs-script_4.1-0.deb; rm $file; wget $repo$file; sudo dpkg -i $file
```

#### Generic (manual) install

Just unpack the corresponding 7z file from [Releases](https://github.com/oleg-shilo/cs-script/releases) page and start using the script engine executable cscs.

If you prefer you can build a shim exe css for an easy launch of the script engine process:

```txt
cscs -self-exe
```

The same shim/symbolic link is created if you are installing the CS-Script as a package.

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

- On Windows/.NET you can pass `//x` as the very last argument of the script and this will trigger a _Debug.Assert_ on entering the script code. This way you can attach system-wide debugger and debug the script:
  ```
  css print.cs "Hello World!" //x
  ```

## Command Line Interface

The whole CLI documentation can be generated with the script engine itself by either of the methods below:
- `cscs -? cli` command for printing CLI help as text. 
   You can also access its latest online copy of as text content [here](https://github.com/oleg-shilo/cs-script/blob/master/help.txt). 
- `cscs -? cli:md` command for printing CLI help as markdown. 
   You can also access its latest online copy of as text content [here](https://github.com/oleg-shilo/cs-script/wiki/CS-Script---Command-Line-Interface). 

You can also access CS-Script specific syntax help topics via `cscs -syntax` command.

Note, this page does not cover the [whole CLI](https://github.com/oleg-shilo/cs-script/wiki/CS-Script---Command-Line-Interface) but only highlights its most important elements. Below are only a few commands samples:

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

_Description:_ Passes user-specified options into C# compiler.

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

NOTE, this is working but an obsolete API and it is recommended that you use .NET native feature "top-level statement" instead:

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

_Description:_ Specifies custom precompiler. This can be either script or assembly a file.
(see https://www.cs-script.net/cs-script/help-legacy/precompilers.html)

```
-pc           - If no file is specified it prints the code template for the custom precompiler.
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
