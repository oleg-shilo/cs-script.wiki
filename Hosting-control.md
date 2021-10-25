<table style="font-size: 0.7em;font-style: italic;">
<tr > <td colspan="2" style="background: #FFE3C6;">Since porting CS-Script on .NET 5 the documentation is still in the process of being refined and cleared from the legacy content. <br>Thus, it may contain some minor inaccuracies until  both statuses below are set to full and complete or this disclaimer is removed.</td> </tr>
<tr> <td>.NET 5 accuracy status: </td> <td><span style="color: red;">full</span></td> </tr>
<tr> <td>Review/update status: </td> <td><span style="color: red;">completed</span></td> </tr>
</table>

---
# Hosting control

When it comes to controlling what hosting runtime is to be used for the script execution it can be tricky. The script launcher (engine) is a managed application and as such it will adhere to the CLR version it was compiled against. 

You may also consider creating your own surrogate host compiled for your CPU type. It is in fact incredibly simple:

```C#
using System;
 
class CSScript86
{
    [STAThread]
    static public int Main(string[] args)
    {
        return AppDomain.CurrentDomain.ExecuteAssembly("<full path to cscs.dll>", args);
    }
}
```
If you compile the code above into cscs32.exe (with 'Platform target' set to x86) it will be a 100% equivalent of the cscs.exe but running under x86 CLR.
