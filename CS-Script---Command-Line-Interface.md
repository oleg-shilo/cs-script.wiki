<table style="font-size: 0.7em;font-style: italic;">
<tr > <td colspan="2" style="background: #FFE3C6;">Since porting CS-Script on .NET 5 the documentation is still in the process of being refined and cleared from the legacy content. <br>Thus it may contain some minor inaccuracies until  both statuses below are set to full and complete or this disclaimer is removed.</td> </tr>
<tr> <td>.NET 5 accuracy status: </td> <td><span style="color: red;">partial</span></td> </tr>
<tr> <td>Review/update status: </td> <td><span style="color: red;">pending</span></td> </tr>
</table>

---
# CS-Script - Command Line Interface

As many other tools CS-Script provides an intensive command line interface that can be used from shell/terminal (e.g. Bash, PowerShell, command-prompt). This interface is particularly useful fo environments like Linux, where working from terminal is a predominate development approach.

CS-Script deployment model exist in two distinctive distribution forms:
* __*Simple*__<br> 
Applicable for Windows, Linux, Mac. Basically it is an XCopy approach when yuo can bring on the target system CS-Script binaries that you need. Typically it is the script engine executable (_cscs.exe_). While you may also want to bring CSSRoslynProvider.dll along but strictly speaking _cscs.exe_ is all you need ro run C#  scripts.

* __*Complete*__<br> 
Applicable for Windows only. This model involves much dipper integration with the host OS. It involves bringing the software package (7z archive) from [GitHub Releases folder](https://github.com/oleg-shilo/cs-script/releases) unpacking it and launching the config console (_css_config.exe_), which performs all necessary configuration steps. Alternatively you can perform a single step deployment via the [Chocolatey CS-Script package](https://chocolatey.org/packages/cs-script). The _Complete_ deployment/distro contains much more than CS-Script binaries (_Simple_ distro). It also includes: 
  * Integration with OS: system path, envars, shell-extensions, default editor association  
  * GUI configuration console 
  * NuGet and Wsdl third-party tools
  * Collection of utility scripts
  * Binaries targeting legacy runtimes (e.g. .NET 3.5)
  * Complete set of Roslyn binaries
  * Intensive _Samples_ library 
  * Documentation 

...

----

_Under development_


  