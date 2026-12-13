namespace PayrollEngine.Patterns.CaseSlot;

/// <summary>
/// Case Slot — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var withoutSlots = new ValueStore();
        withoutSlots.Set(new Address("X"), "a");
        withoutSlots.Set(new Address("X"), "b");
        output.WriteLine($"Without slots: X = {withoutSlots.Get(new Address("X"))} (addresses {withoutSlots.Count})");

        var withSlots = new ValueStore();
        withSlots.Set(new Address("X", Slot: "s1"), "a");
        withSlots.Set(new Address("X", Slot: "s2"), "b");
        output.WriteLine($"With slots: {string.Join(", ", withSlots.Slots("X").Select(x => $"{x} = {withSlots.Get(x)}"))} " +
                         $"(addresses {withSlots.Count})");
    }

    /// <summary>
    /// The 'Address': field and optional slot name; the slot is part of the identity
    /// </summary>
    internal sealed record Address(string Field, string? Slot = null)
    {
        public override string ToString() => Slot == null ? Field : $"{Field}[{Slot}]";
    }

    /// <summary>
    /// The 'ValueStore': one value line per address; values of different slots never replace each other
    /// </summary>
    internal sealed class ValueStore
    {
        private readonly Dictionary<Address, List<string>> values = [];

        public int Count => values.Count;

        public void Set(Address address, string value)
        {
            if (!values.TryGetValue(address, out var line))
            {
                values[address] = line = [];
            }
            line.Add(value);
        }

        public string? Get(Address address) =>
            values.TryGetValue(address, out var line) ? line[^1] : null;

        public IEnumerable<Address> Slots(string field) =>
            values.Keys.Where(x => x.Field == field && x.Slot != null).OrderBy(x => x.Slot, StringComparer.Ordinal);
    }
}
