using System;
using System.Runtime.CompilerServices;

class Program
{
    static int s_filterCalls;
    static int s_catchCalls;
    static int s_finallyCalls;

    [MethodImpl(MethodImplOptions.NoInlining)]
    static int ReadCorners(Span<byte> first, Span<byte> second)
    {
        return first[0] + first[first.Length - 1] +
               second[0] + second[second.Length - 1];
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Baz()
    {
        throw new InvalidOperationException("localloc-filter");
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static bool CheckFilter(
        InvalidOperationException ex,
        int parentLocal)
    {
        s_filterCalls++;

        return ex.Message == "localloc-filter" &&
               parentLocal == 0xAA + 29;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static bool Foo(int size)
    {
        Span<byte> first = stackalloc byte[size];

        first[0] = 0x11;
        first[size - 1] = 0x22;

        Span<byte> second = stackalloc byte[size / 2 + 17];

        second[0] = 0x33;
        second[second.Length - 1] = 0x44;

        int parentLocal = ReadCorners(first, second) + 29;

        if (parentLocal != 0xAA + 29)
            return false;

        try
        {
            Baz();
            return false;
        }
        catch (InvalidOperationException ex) when
            (CheckFilter(ex, parentLocal))
        {
            s_catchCalls++;
            return parentLocal == 0xAA + 29;
        }
        catch (InvalidOperationException)
        {
            return false;
        }
        finally
        {
            s_finallyCalls++;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static bool ppc64leHelloWorld()
    {
        int variation = Environment.TickCount & 15;

        return Foo(80 + variation) &&
               Foo(8192 + variation);
    }

    public static int Main()
    {
        s_filterCalls = 0;
        s_catchCalls = 0;
        s_finallyCalls = 0;

        bool result = ppc64leHelloWorld();

        if (!result ||
            s_filterCalls != 2 ||
            s_catchCalls != 2 ||
            s_finallyCalls != 2)
        {
            Console.WriteLine(
                "FAIL: localloc/filter; filters=" + s_filterCalls +
                ", catches=" + s_catchCalls +
                ", finally=" + s_finallyCalls);
            return 1;
        }

        Console.WriteLine("PASS");
        return 0;
    }
}
