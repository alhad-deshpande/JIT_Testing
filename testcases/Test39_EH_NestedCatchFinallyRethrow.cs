using System;
using System.Runtime.CompilerServices;

class Program
{
    static string s_order = "";
    static InvalidOperationException s_original;
    static volatile bool s_catchEntered;

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Baz()
    {
        var error = new InvalidOperationException("PPC64LE EH rethrow");
        s_original = error;
        throw error;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Bar()
    {
        try
        {
            Baz();
        }
        catch (InvalidOperationException)
        {
            s_order += "B";
            throw;
        }
        finally
        {
            s_order += "F";
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static bool Foo()
    {
        try
        {
            Bar();
            return false;
        }
        catch (ArgumentException)
        {
            s_order += "W";
            return false;
        }
        catch (InvalidOperationException ex)
        {
            s_catchEntered = true;
            s_order += "C";
            return object.ReferenceEquals(ex, s_original) &&
                   ex.Message == "PPC64LE EH rethrow";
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
        s_catchEntered = false;
        s_original = null;

        bool result = ppc64leHelloWorld();

        if (!result || !s_catchEntered || s_order != "BFC")
        {
            Console.WriteLine("FAIL: nested catch/rethrow/finally; order=" + s_order);
            return 1;
        }

        Console.WriteLine("PASS");
        return 0;
    }
}
