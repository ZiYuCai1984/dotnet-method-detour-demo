using ZYC.CoreToolkit.Hook;

namespace DotNetMethodDetourDemo;

internal class Program
{
    private static void Main()
    {
        // Hook DateTime.Now
        Console.WriteLine($"DateTime.Now before hook: {DateTime.Now:O}");

        {
            var source = typeof(DateTime).GetProperty(nameof(DateTime.Now))!.GetMethod!;
            var target = typeof(Program).GetMethod(nameof(ReplacementNow))!;

            using var methodHook = new MethodHook(source, target);
            methodHook.Enable();

            Console.WriteLine($"DateTime.Now while hooked: {DateTime.Now:O}");

            if (DateTime.Now != ReplacementNow())
            {
                throw new InvalidOperationException("DateTime.Now should be redirected while the hook is enabled.");
            }

            methodHook.Disable();

            Console.WriteLine($"DateTime.Now after hook: {DateTime.Now:O}");

            if (DateTime.Now == ReplacementNow())
            {
                throw new InvalidOperationException("DateTime.Now should be restored after the hook is disabled.");
            }
        }

        // Hook Guid.NewGuid
        Console.WriteLine($"Guid.NewGuid before hook: {Guid.NewGuid()}");

        {
            var source = typeof(Guid).GetMethod(nameof(Guid.NewGuid))!;
            var target = typeof(Program).GetMethod(nameof(ReplacementNewGuid))!;

            using var methodHook = new MethodHook(source, target);
            methodHook.Enable();

            Console.WriteLine($"Guid.NewGuid while hooked: {Guid.NewGuid()}");

            if (Guid.NewGuid() != ReplacementNewGuid())
            {
                throw new InvalidOperationException("Guid.NewGuid should be redirected while the hook is enabled.");
            }

            methodHook.Disable();

            Console.WriteLine($"Guid.NewGuid after hook: {Guid.NewGuid()}");

            if (Guid.NewGuid() == ReplacementNewGuid())
            {
                throw new InvalidOperationException("Guid.NewGuid should be restored after the hook is disabled.");
            }
        }
    }


    public static DateTime ReplacementNow()
    {
        return new DateTime(9999, 9, 9);
    }

    public static Guid ReplacementNewGuid()
    {
        return new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff");
    }
}
