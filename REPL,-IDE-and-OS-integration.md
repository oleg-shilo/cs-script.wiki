<table style="font-size: 0.7em;font-style: italic;">
<tr > <td colspan="2" style="background: #FFE3C6;">Since porting CS-Script on .NET 5 the documentation is still in the process of being refined and cleared from the legacy content. <br>Thus it may contain some minor inaccuracies until  both statuses below are set to full and complete or this disclaimer is removed.</td> </tr>
<tr> <td>.NET 5 accuracy status: </td> <td><span style="color: red;">partial</span></td> </tr>
<tr> <td>Review/update status: </td> <td><span style="color: red;">pending</span></td> </tr>
</table>

---
## OS integration, IDE and REPL

Interactive environments are essential part of any software development platform. Majority of scripting scripting solutions come with a simple REPL included. While more complex richer IDEs are usually developed by third-parties.

> _A simple [third-party REPL](http://www.codeproject.com/Articles/10212/CSI-A-Simple-C-Interpreter) is included into CS-Script_ _ExtensionPack_ _(cs-script/lib/tools/CSI). However it is rather not as comprehensive as similar products available from other vendors (e.g. Mono)._ 

Instead of developing its own REPL CS-Script makes a strong emphasis on a dedicated rich IDE. The choice of IDE instead or REPL is a recognition of the fact that the complexity of the production level scripting is by far higher then the 'educational' by nature use-case of REPL. Thus an industry standard IDE is a more appropriate choice. 

When developing a stand alone scripts you have two IDEs to choose from:

<u>**Visual Studio**</u>

CS-Script integration with Visual studio comes in two forms. 

_Shell extensions_ 

If you want to be able to open any script file in visual Studio with CS-Script specific shell context menu you can use "Shell-X" for that. Just install it from Choco:
```
choco install shell-x
```
And then configure it to handle *.cs files by copying the content of the `<CS-Scrip>\lib\ShellExtensions\Template` folder to the `C:\Users\<user>\AppData\Roaming\shell-x\cs\01.CS-Script`folder. This will create `CS-Script` menu item in your explorer when you right-click any *.cs file.
 
![image](https://raw.githubusercontent.com/oleg-shilo/cs-script/master/Source/wiki/images/shell_ext.png) 

- _[Shell-X](https://github.com/oleg-shilo/shell-x) was a part of CS-Script installation for quite some time but now it is an individual product for generic Windows Explorer extensions. If you need to delete old version of shell extensions (installed with the old version of CS-Script) then you can do it by executing `<CS-Scrip>\lib\ShellExtensions\Template\CS-Script\uninstall.bat` file_

The script file will not be just loaded in VS but the appropriate project infrastructure will be created on the fly. Thus you will be able to take advantage of the full power of VS and edit, execute and debug your script as any other C# code.

_Visual Studio 'CS-Script Tools' extension_

This extension delivers the same experience as provided by shell extensions but without leaving Visual Sudio.
See [Visual Studio Gallery page](https://marketplace.visualstudio.com/items?itemName=OlegShilo.CS-ScriptToolsVS2017) for more details. 

<u>**Notepad++**</u>

While arguably nothing can compete with the power of Visual Studio in many cases the 'peoples editor' Notepad++ is a more attractive and practical alternative. 

CS-Script products family include a powerful '[CS-Script (Intellisense)](http://csscriptnpp.codeplex.com/)' Notepad++ plugin. While editing (with true Intellisence), executing and even debugging the scripts you can also benefit from lightning fast nature and rich functionality of Notepad++. 

The plugin also offers an interesting deployment opportunities. It includes a copy of the CS-Script engine thus the only thing you need to work with CS-Script C# scripts on any Windows with .NET (v4.0{"+"}) installed is a copy of Notepad++ with this plugin enabled. The plugin also allows you to package yours scripts so they can be brought and executed on other systems without the need for CS-Script to be installed.

The plugin home page contains plenty details about the product but to put it simple "the plugin brings true VS experiences in Notepad". 

<u>_Project support_</u>:

![image](https://raw.githubusercontent.com/oleg-shilo/cs-script.npp/master/wiki//npp_project_view.png)

<u>_Intellisense_</u>:

![image](https://raw.githubusercontent.com/oleg-shilo/cs-script.npp/master/wiki/css_npp.gif)

<u>**Sublime Text 3**</u>

Another great and light weight option is the [CS-Script extension for _Sublime Text_ editor](https://github.com/oleg-shilo/cs-script-sublime). The user experience is very similar to _Notepad++_: 

![](https://github.com/oleg-shilo/cs-script-sublime/blob/master/images/main_image.gif)