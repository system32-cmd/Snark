using System;
using System.IO;
using System.Diagnostics;
string[] plat_ext = ["win-x64","win-x86","win-arm","linux-x64","linux-arm"];
string[] platform = ["windows","windows","windows","linux","linux"];
string[] plat_exarg = [".exe",".exe",".exe",".linux",".linux"];
string[] arch = ["x64","x86","arm64","x64","arm64"];
Console.WriteLine("<XRM>");
for(int i = 0; i < 5; i++){
    string argv = $"build ./src/snark.cs --no-debug-info --os:{platform[i]} --arch:{arch[i]} -o:snark-{plat_ext[i]}{plat_exarg[i]}";
    Process.Start("bflat",argv);
}
Console.WriteLine("</XRM>");