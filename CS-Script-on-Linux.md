<table style="font-size: 0.7em;font-style: italic;">
<tr > <td colspan="2" style="background: #FFE3C6;">Since porting CS-Script on .NET 5 the documentation is still in the process of being refined and cleared from the legacy content. <br>Thus it may contain some minor inaccuracies until  both statuses below are set to full and complete or this disclaimer is removed.</td> </tr>
<tr> <td>.NET 5 accuracy status: </td> <td><span style="color: red;">partial</span></td> </tr>
<tr> <td>Review/update status: </td> <td><span style="color: red;">pending</span></td> </tr>
</table>

---
## Deploying CS-Script

_CS-Script requires Mono v5.0.1 or higher.<br>Note that since Mono is hosted on the **custom** package repository it's not included into cs-scrip[t package as a dependency and you wil be required to install it manually with `'sudo apt-get install mono-complete'`. See [http://www.mono-project.com/download](http://www.mono-project.com/download) for details._
<hr>
Note, CS-Script has a built-in update functionality. For already installed CS-Script package you can always trigger updating with the `-update` switch:

```
sudo cscs -update
```

### Package installation (Ubuntu)
- The GitHub repository hosts the universal package compatible with any Ubuntu distro, install it with the following shell command.
    ```
    repo=http://www.cs-script.net/cs-script/linux/ubuntu/; file=$(echo cs-script_)$(curl -L $repo/version.txt --silent)$(echo _all.deb); rm $file; wget $repo$file; sudo dpkg -i $file
    ```
- Alternatively you can download the latest package (_cs-script&lt;max-ver&gt;.deb_) from [cs-script/bin/linux/ubuntu/](https://github.com/oleg-shilo/cs-script/tree/master/docs/linux/ubuntu).<br> 
  Install the package either by double-clicking the _.deb_ file or with<br>`'sodo dpkg -i cs-script_*.deb'`.

### Apt-get installation
--- under development ---

### Manual installation
- Ensure you have Mono v5.0.1 or higher.

- Copy binaries (_cscs.exe, CSSRoslynProvider.dll_) into `/usr/lib/cs-script/bin` (or `/usr/local/lib/cs-script/bin`). The binaries are available from the following GitHub locations:<br>
    https://github.com/oleg-shilo/cs-script/blob/master/Source/Build/cscs.exe<br>
    https://github.com/oleg-shilo/cs-script/blob/master/Source/Build/CSSRoslynProvider.dll

- Add execute permission to the script engine executable: 
    ```
    sudo chmod +x /usr/lib/cs-script/bin/cscs.exe
    ``` 
- Create symlink to the script engine file: 
    ```
    sudo ln -s /usr/lib/cs-script/bin/cscs.exe /usr/bin/cscs
    ```

The following is a few useful configuration settings for CS-Script on Linux.
  
```
sudo cscs -config:set:DefaultRefAssemblies=add:"System.ValueTuple.dll"
sudo cscs -config:set:SearchDirs=add:%MONO%/4.5/Facades
```

