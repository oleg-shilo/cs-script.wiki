//css_ng csc
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
            
foreach (string file in Directory.GetFiles(Environment.CurrentDirectory, "*.md"))
{
    var md = File.ReadAllLines(file).Select(x=>x.TrimEnd());
    File.WriteAllLines(file, md);
 }
