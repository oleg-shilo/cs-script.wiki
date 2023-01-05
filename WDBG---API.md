## Architecture Overview

WDBG is a lightweight stack analyser that delivers a debugging experience with no external dependency. Thus it is not based on true debugging API available on arguably all operating systems, but on the AOP injection technique that modifies the script at runtime by embedding inspection routines in the appropriate places of the script. 

This is the script that we want to debug:

```C#
using System;

class Program
{
    static void Main(string[] args)
    {
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"Hello World! ({i})"); 
        }
    }
}
```  

And this is how this script is modified at runtime by the _Debug Info Injector_ (pseudo-code):

```C#
//css_inc C:\ProgramData\chocolatey\lib\cs-script\tools\-wdbg\dbg-runtime.cs
using System;

class Program
{
    static void Main(string[] args)
    { dbg_inspect();
        dbg_inspect();for (int i = 0; i < 3; i++)
        { dbg_inspect();
            dbg_inspect();Console.WriteLine($"Hello World! ({i})");
        dbg_inspect();}
    dbg_inspect();}
}

```

The `dbg_inspect()` is defined in `dbg-runtime.cs`. This routine is nothing else but a conditional wait-loop (pseudo-code):

```C#
dbg_inspect()
{
    if (current_line_has_breakpoint)
    {
        REST.send_local_variables_to_debugger_client();
        while (!resume_requested_by_user)
        {
            sleep_one_second();
        }
    }
}
```

The file `dbg-runtime.cs` is an implementation of the WDBG _Debug Agent_ component. This component interacts with the Debugger Client via REST interface. 

There are two distinct phases of debugging: debug preparation and the debugging session as on the diagram below.

![image](https://user-images.githubusercontent.com/16729806/210770521-0fea00cd-0906-4256-b816-3550bb3130b4.png)

All this is orchestrated by the `-wdbg/-run.cs` script. Thus when you execute `css -wdbg script.cs` the script engine interprets it as `css -wdbg/-run.cs script.cs`.


## Debugging REST interface

The REST server is running by default on localhost at port 5001. 
The REST API can be explored through swagger (https://localhost:5001/swagger)  


### GET: /dbg/breakpoints

_Description:_<br> 
Dbg Agent sends this request to Dbg Client to obtain breakpoints defined by the user.

_Response:_<br> a multiline text where each line is a single breakpoint info `<file>:<line_number>`.

_Example:_
 ```txt
D:\dev\Galos\cs-script\src\out\static_content\-wdbg\test\script.cs:8
D:\dev\Galos\cs-script\src\out\static_content\-wdbg\test\script.cs:10
D:\dev\Galos\cs-script\src\out\static_content\-wdbg\test\script.cs:14
```

### GET: /dbg/userrequest

_Description:_<br> 
Dbg Agent sends this request to Dbg Client to obtain any pending user request for a debugging action.

_Response:_<br> 
Possible responses are:
- `step_over`<br>
   The user requested a "step over" action.
- `step_in`<br>
  The user requested a "step into" action.
- `resume`<br>
  The user requested a "resume execution" action.
- `evaluate:<expression>`<br>
  The user requested to evaluate an expression. The expression is either the name of the local variable or a C# code expression that dereferences public properties or fields. IE `evaluate:Environment.TickCount`, `evaluate:this.Name` <br>
  When Dbg Agent receives this user request it evaluates the expression and posts the result with `/dbg/expressions` request.
- `serializeObject:<expression>`<br>
  The user requested to serialize an expression. It is similar to the expression evaluation in Immediate Window of Visual Studio.<br>
  The expression format is the same as for `evaluate:<expression>` user request.<br>
  When Dbg Agent receives this user request it evaluates the expression and posts the result with `/dbg/object` request.


### POST: /dbg/object
_Description:_<br> 
Dbg Agent posts this request to Dbg Client to in response to the user request `serializeObject:<expression>`. The payload is defined in the format `<expression>:<serialized_object_stringt>`. The serialization technic is similar to the one that is used in Immediate Window of Visual Studio. 
_Response:_ _not in use_.

### POST: /dbg/break

### POST: /dbg/expressions

--- under construction ---