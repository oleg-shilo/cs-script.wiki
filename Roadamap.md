<table style="font-size: 0.7em;font-style: italic;">
<tr > <td colspan="2" style="background: #FFE3C6;">Since porting CS-Script on .NET 5 the documentation is still in the process of being refined and cleared from the legacy content. <br>Thus it may contain some minor inaccuracies until  both statuses below are set to full and complete or this disclaimer is removed.</td> </tr>
<tr> <td>.NET 5 accuracy status: </td> <td><span style="color: red;">full</span></td> </tr>
<tr> <td>Review/update status: </td> <td><span style="color: red;">pending</span></td> </tr>
</table>

---
# Support for .NET 5

_First .NET5 release: https://github.com/oleg-shilo/cs-script.core/releases/tag/v2.0.0.0_

## History

From the beginning of .NET it every release was distributed with the full set of compilers included in deployment of the runtime. The only exception from that was _.NET for Compact Framework_ (if anyone remembers what it is 😄).

The idea was very clean and simple: release lifecycle of tools (SDK), runtime (CLR) and specification (C# and .NET editions) were perfectly synchronized and the variety deployments was limited to two forms: .NET SDK and .NET Runtime. And... as usual, the idyll started its slow erosion.

The biggest impact was the the release of C# 6 (2015) that signified dramatic syntactic improvements over previous versions. The problem was that MS has stopped distributing a new syntax compilers with .NET and only included them with the only IDE (Visual Studio).

This has fundamentally complicated integrating C# 6 and higher syntax with any solution that uses dynamic code execution. CS-Script has solved this problem. But the solution was not elegant nor even convenient. For CLI Roslyn package was embedded in the solution distro. And for the hosted scenarios (class library) CS-Script user had to import Roslyn NuGet package. Without all this tricks CS-Script could only facilitate script execution for the syntax of C# 5 and below as it was the only syntax supported by .NET runtime out of box.  

Fortunately in 2014 an alternative .NET effort has started - .NET Core. And with .NET Core the old model of bundling the runtime with the compiling services has been resurrected. CS-Script has made the matching move and has bee additionally released in the CS-Script.Core flavor.

All good but, maintaining two independent streams targeting .NET FX and .NET Core eventually became a close to impossible task. And it is not only CS-Script but the whole .NET movement has came to the same realization. Thus in November 2020 .NET 5 has been released. It is a significant conceptual change in the .NET model. To put it simple, .NET 5 is a new name for .NET Core. And .NET FX has been effectively discontinued. While of course some maintenance releases will be published in future.

However .NET 5 did not just outlawed .NET FX. Instead it has provided the bridge for executing platform dependant .NET FX libraries. Thus .NET 5 can still run WinForms and WPF. Basically the old technologies and experiences are still allowed but they are accessible through the new modern facade.

This also means that CS-Script needs to make the matching move again. Thus in 2020 CS-Script (.NET 5 preview) has been released. The completion of the migration is planned for early 2021.

![_](https://raw.githubusercontent.com/wiki/oleg-shilo/cs-script/res/roadmap.png)

## _What is going to change_

Similarly to .NET the CS-Script will effectively stop evolving its .NET FX editing and provide access to the most valuable old functionality via the current _Evaluator_ interface that was introduced in CS-Script.Core. This means that CS-Script will support script execution on both target platforms .NET Core and .NET FX through the same codebase and the same binaries (curtesy of .NET 5 bridging).

Thus the NuGet packages for "CS-Script.Core" will be renamed in "CS-Script" and recompiled for .NET Standard so they can be hosted in both .NET 5 and legacy .NET FX applications.

The current CS-Script codebase is to be preserved in a new repository (https://github.com/oleg-shilo/cs-script.net-framework) so if required some maintenance releases can be published. And the very current `.NET5_preview` branch of 'cs-script.core' will be moved to 'cs-script' repository while 'cs-script.core' repository will be decommissioned.

The development of a new converged codebase will allow CS-Script to loose some weight. It has grew quite a few features that are no longer relevant or never grew over the experimental status.

- All scripts are compiled with debug symbols generated. This has no practical impact on user experience though.
- No surrogate process support (//css_host) for x86 vs. x64 execution The CPU-specific engine host executable must be used.
- No support for deprecated settings:
  - Settings.DefaultApartmentState
  - Settings.UsePostProcessor
  - Settings.TargetFramework
  - Settings.CleanupShellCommand
  - Settings.DoCleanupAfterNumberOfRuns
- No automatic elevation via arg '-elevate'. Elevation must be done via shell.
- . . .
  
But the most significant interface change is that [CSScript.Native](https://github.com/oleg-shilo/cs-script/wiki/Choosing-Compiler-Engine#csscriptnative) will no longer be available and you will have to use _CSScript.Evaluator_ instead. This move is consistent with the message of promoting the _CSScript.Evaluator_ as the only long term interface that is by far more beneficial than old fashioned _CSScript.Native_.

_CSScript.Evaluator_ is now more than 2 years old and it is mature enough to replace the old interface.

Of course his can impact your products/solutions. And if you do not care about C# syntax higher than C#5 you can still use the latest release of CS-Script that targets .NET FX. Otherwise you are much better off to switch to _CSScript.Evaluator_ interface of CS-Script for .NET 5.

**IMPORTANT: Please make no mistake of assuming that dropping decommissioning CS-Script direct support for .NET FX is a pure CS-Script decision. It's not. Simply if the whole .NET movement decided to drom .NET FX and focus on more beneficial development direction, the CS-Script has no choice but to follow the move. Which is a very beneficial move anyway.**  

The majority of development for .NET 5 is done and the most impactful side-effect of relying on Roslyn compilers (performance) has been already fully addressed. The further release candidates will become available ~Jan 2021.  


## _.NET 5 support release phases_

_**RC-1 - Core features**_
  Status: [Released Aug 22, 2020](https://github.com/oleg-shilo/cs-script.core/releases/tag/v1.4.1.0-preview)

- [x] Build for .NET 5.0.100-preview.7.20366.6
  
---

_**RC-2 - Extended features**_
  Status: [Released Oct 19, 2020](https://github.com/oleg-shilo/cs-script.core/releases/tag/v1.4.2.0)

- [x] Build for .NET5 5.0.100-rc.2.20479.15
- _CLI_
  - [x] Implemented `//css_winapp` for WinForm and WPF applications
  - [x] Added `-new:toplevel` CLI parameter
  - [x] Added support for `-vscode` switch to open script in visual studio
  - [x] Added support for `-vs` switch to open script folder in visual studio code
  - [x] Added support for top-level statements (new classless script approach)
  - [x] Added CLI switch `-profile` for testing script loading performance
  - [x] Added CLI `-speed` for compiler performance testing
  - [x] Extended CLI switch `-new` to cover all .NET application types.

---

_**RC-3 - CodeDOM support for CLI and CSScriptLib**_
  Status: [Released 6 Jan, 2021](https://github.com/oleg-shilo/cs-script.core/releases/tag/v1.4.3.0-.NET5-RC3)

- [x] Build for .NET 5.0.101 (public release)
- _CLI_
  - [x] `LoadFrom` is globally replaced with `LoadFile` (to avoid CLR-backed asm memory caching)
  - [x] Implemented hot-loading for csc engine in standalone mode. First cut
  - [x] Normalized all `\n` and `\r\n` CLI output by using `Environment.NewLine`  
  - [x] Add config setting for using of csc builder
  - [x] Added reporting using of incompatible csc compiler for scripts requiring XAML compilation
  - [x] implemented deployment of build server
- _CSScriptLib_
  - [x] Completed `CSScript.Evaluator.CodeDom` interface.
  - [x] Implemented transparent hosting of CSScriptLib in .NET-Framework and .NET-Core
  - [x] Removed dependency on Roslyn for pure CodeDom evaluator use-case
  - [x] added sample with downloading the latest C# compiler
  - [x] added passing compiler options
  - [x] Implemented probing for default C#5 compiler when hosted on .NET Framework.
  - [x] Extending u-testing to cover new `Evaluator` features (CSScriptLib.dll)
---

_**RC-4 - Stabilization release**_
  Status: [Released 10 Jan 2021](https://github.com/oleg-shilo/cs-script.core/releases/tag/v1.4.4-NET5-RC4)

- [x] Extending u-testing to cover new features
- [x] Complete code inline documentation
- [x] Linux hosting verification
- [x] Misc new features

---

_**Public release**_
  Status: [Released (as CS-Script.Core) 28 Feb 2021](https://github.com/oleg-shilo/cs-script.core/releases/tag/v2.0.0.0)
_**Public re-release as CS-Script**_
Status: _pending_

[ ] Moving hosting from https://github.com/oleg-shilo/cs-script.core to https://github.com/oleg-shilo/cs-script
[ ] Republishing `CS-Script.Core v2.0.0.0` as `CS-Script v4.0.0.0`


_**Extending distro samples**_
- [x] Choco release hosting
- [x] Linux deployment

_**Codebase maturing Release**_
  Status: _planing_

- [ ] Major code refactoring
- [ ] Extend CSSCRIPT_INC content with .NET 5 compatible samples and templates:
  - [ ] cmd.cs
  - [ ] envar.cs
  - [ ] webapi.cs
  - [ ] tray_app.cs
  - [ ] . . .



_**SDK release**_
  Status: _planing_

- [x] VSCode extension
- [ ] Notepad++ plugin
- [ ] Sublime Text 3 plugin
- [ ] Visual Studio plugin

_**Product Infrastructure**_
  Status: _planing_

- [x] Preserve legacy codebase (`cs-script`)
- [x] Preserve legacy codebase (`cs-script.core`)
- [ ] Move repositories `cs-script.core` `->` `cs-script`
- [ ] Update `cs-script` WIKI
  - [ ] Tutorials
  - [ ] Samples
  - [ ] Arch-details

## _Runtime and deployment architecture_

### CS-Script CLI

_Platform: .NET FX_
The right version of _csc.exe_ needs to be deployed outside of .NET Runtime deployment by bringing Roslyn packed tools (_csc.exe_). Possible, but very challenging.

Though when achieved the compilation is very fast due to the fact that Roslyn team provided csc.exe hot-loading (pre-loading) solution via _VBCSCompiler.exe_.

![ ](res/distro_cli_structure.net-framework.png)

---
_Platform: .NET Core_
A very easy convenient approach. Relying on the _dotnet.exe_ provides ultimate flexibility and power. The downside is that there is no any hot-loading solution for _dotnet.exe_ thus **the first** compilation of a script can take anything between 5-10 seconds depending on a PC spec.

Deployment wise, it's an excellent approach as _dotnet.exe_ is deployed with every distribution of .NET Core.

![ ](res/distro_cli_structure.net-core.png)

---
_Platform: .NET 5_
Combines both _csc.exe_ and _dotnet.exe_ configurable compilers. 

DotNet engine comes unchanged from CS-Script.Core solution. However implementing CodeDOM is a challenge as hot-loading for _csc.exe_ is not in .NET 5. It is quite frustrating as the hot-loading infrastructure (_VBCSCompiler.exe_) is still there but it just either disabled or broken. Thus CS-Script comes with its own _csc.exe_ hot-loading equivalent (_build.dll_).

![ ](res/distro_cli_structure.net-5.png)

---

### Hosting CS-Script (class library)

_Platform: .NET FX_
CS-Script for .NET FX provides two API interfaces: _CSScript.Native_ and _CSScript.Evaluator_:

![ ](https://raw.githubusercontent.com/wiki/oleg-shilo/cs-script/res/distro_structure.net-framework.png)

---

_Platform: .NET Core_
CS-Script.Core for .NET Core relies only on Roslyn compilation engine:
![ ](https://raw.githubusercontent.com/wiki/oleg-shilo/cs-script/res/distro_structure.net-core.png)

---

_Platform: .NET 5_
And CS-Script NET 5 will drop _CSScript.Native_ but extends _CSScript.Evaluator_ with CodeDOM engine.
![ ](https://raw.githubusercontent.com/wiki/oleg-shilo/cs-script/res/distro_structure.net-5.png)

Note, Mono engine is no longer supported as Mono team has not released .NET 5 (.NET Core) compatible version of their scripting interface.