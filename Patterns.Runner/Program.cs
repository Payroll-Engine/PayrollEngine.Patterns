using PayrollEngine.Patterns;

if (args.Length == 0 || !ExampleCatalog.Examples.TryGetValue(args[0], out var example))
{
    Console.WriteLine("Usage: PayrollEngine.Patterns.Runner <example>");
    Console.WriteLine("Examples:");
    foreach (var name in ExampleCatalog.Examples.Keys)
    {
        Console.WriteLine($"  {name}");
    }
    return 1;
}

example(Console.Out);
return 0;
