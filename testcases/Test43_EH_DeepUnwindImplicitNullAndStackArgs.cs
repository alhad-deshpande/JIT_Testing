using System;
using System.Runtime.CompilerServices;

class Program
{
    static string s_order = "";
    static volatile int s_argumentSum;

    [MethodImpl(MethodImplOptions.NoInlining)]
    static int[] GetNullArray()
    {
        return null;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static int Baz(
        int a1, int a2, int a3, int a4, int a5,
        int a6, int a7, int a8, int a9, int a10,
        int a11, int a12, int a13)
    {
        int sum = a1 + a2 + a3 + a4 + a5 + a6 + a7 +
                  a8 + a9 + a10 + a11 + a12 + a13;

        s_argumentSum = sum;

        int[] values = GetNullArray();

        return values[0];
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static int Bar()
    {
        try
        {
            return Baz(
                1, 2, 3, 4, 5, 6, 7,
                8, 9, 10, 11, 12, 13);
        }
        finally
        {
            s_order += "B";
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static int Middle()
    {
        try
        {
            return Bar();
        }
        finally
        {
            s_order += "M";
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static bool Filter(NullReferenceException ex, int parentLocal)
    {
        s_order += "F";

        return ex != null &&
               parentLocal == 91 &&
               s_argumentSum == 91;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static bool Foo()
    {
        int parentLocal = 7 * 13;

        try
        {
            Middle();
            return false;
        }
        catch (NullReferenceException ex) when
            (Filter(ex, parentLocal))
        {
            s_order += "C";
            return s_argumentSum == 91;
        }
        catch (NullReferenceException)
        {
            s_order += "W";
            return false;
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
        s_argumentSum = 0;

        bool result = ppc64leHelloWorld();

        if (!result || s_order != "FBMC")
        {
            Console.WriteLine(
                "FAIL: deep unwind/null/stack args; order=" +
                s_order + ", sum=" + s_argumentSum);
            return 1;
        }

        Console.WriteLine("PASS");
        return 0;
    }
}
