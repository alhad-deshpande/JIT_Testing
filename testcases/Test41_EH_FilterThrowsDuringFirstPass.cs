using System;
using System.Runtime.CompilerServices;

class Program
{
    static string s_order = "";

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Baz()
    {
        throw new InvalidOperationException("original exception");
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Bar()
    {
        try
        {
            Baz();
        }
        finally
        {
            s_order += "I";
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static bool ThrowingFilter(InvalidOperationException ex)
    {
        s_order += "F";
        throw new ApplicationException("exception inside filter");
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static bool Foo()
    {
        try
        {
            Bar();
            return false;
        }
        catch (InvalidOperationException ex) when (ThrowingFilter(ex))
        {
            s_order += "W";
            return false;
        }
        catch (InvalidOperationException ex)
        {
            s_order += "C";
            return ex.Message == "original exception";
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static bool ppc64leHelloWorld()
    {
        return Foo();
    }

    public static int Main()
    {
        s_order = "";

        bool result = ppc64leHelloWorld();

        if (!result || s_order != "FIC")
        {
            Console.WriteLine(
                "FAIL: throwing filter/two-pass EH; order=" + s_order);
            return 1;
        }

        Console.WriteLine("PASS");
        return 0;
    }
}
