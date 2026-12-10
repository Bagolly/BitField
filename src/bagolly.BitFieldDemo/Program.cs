using bagolly.BitField;
using CommunityToolkit.HighPerformance;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;


namespace bagolly.BitFieldDemo;


class Program
{
    static void Main()
    {   
        BitField<uint> field = new(0xF0FF0F0);

        Console.WriteLine($"{field:X2}");
    }
}

ref struct S
{
    public void Dispose()
    {
        Console.WriteLine("a");
    }
}

//public, internal