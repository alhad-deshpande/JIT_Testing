using System;
using System.Runtime.CompilerServices;

class Program
{
    static string s_order = "";

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Baz()
    {
        throw new InvalidOperationException("PPC64LE filter selection");
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Bar()
    {
        Baz();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static bool EvaluateFilter(
        InvalidOperationException ex,
        int parentLocal,
        string label,
        bool accept)
    {
        s_order += label;

        return ex.Message == "PPC64LE filter selection" &&
               parentLocal == 91 && accept;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static bool Foo(bool firstAccepts, bool secondAccepts)
    {
        int parentLocal = 7 * 13;

        try
        {
            Bar();
            return false;
        }
        catch (InvalidOperationException ex) when
            (EvaluateFilter(ex, parentLocal, "1", firstAccepts))
        {
            s_order += "C1";
            return true;
        }
        catch (InvalidOperationException ex) when
            (EvaluateFilter(ex, parentLocal, "2", secondAccepts))
        {
            s_order += "C2";
            return true;
        }
        catch (InvalidOperationException)
        {
            s_order += "C0";
            return !firstAccepts && !secondAccepts;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static bool ppc64leHelloWorld()
    {
        s_order = "";

        if (!Foo(true, true) || s_order != "1C1")
            return false;

        s_order = "";

        if (!Foo(false, true) || s_order != "12C2")
            return false;

        s_order = "";

        return Foo(false, false) && s_order == "12C0";
    }

    public static int Main()
    {
        bool result = ppc64leHelloWorld();

        if (!result)
        {
            Console.WriteLine(
                "FAIL: filter selection/ordering; order=" + s_order);
            return 1;
        }

        Console.WriteLine("PASS");
        return 0;
    }
}
