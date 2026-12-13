using System.Globalization;

namespace PayrollEngine.Patterns.CaseSlot;

/// <summary>
/// Case Slot — real-world code: a child allowance per child
/// </summary>
/// <remarks>The allowance amount and the age limit are illustrative, not statutory.</remarks>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var period = new DateTime(2026, 4, 1);
        var allowance = new ChildAllowance(AmountPerChild: 200m, AgeLimit: 18);

        var withoutSlots = new CaseValueStore();
        withoutSlots.Add(new CaseValueAddress("ChildBirthDate"), Date(2008, 3, 10));
        withoutSlots.Add(new CaseValueAddress("ChildBirthDate"), Date(2019, 6, 2));
        withoutSlots.Add(new CaseValueAddress("ChildBirthDate"), Date(2024, 1, 20));
        var single = withoutSlots.Get(new CaseValueAddress("ChildBirthDate"))!.Value;
        var singleEligible = allowance.Eligible([single], period);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Without slots: ChildBirthDate = {single:yyyy-MM-dd}; eligible children {singleEligible}, " +
            $"allowance {allowance.Amount(singleEligible):N2}"));

        var withSlots = new CaseValueStore();
        withSlots.Add(new CaseValueAddress("ChildBirthDate", Slot: "Anna"), Date(2008, 3, 10));
        withSlots.Add(new CaseValueAddress("ChildBirthDate", Slot: "Ben"), Date(2019, 6, 2));
        withSlots.Add(new CaseValueAddress("ChildBirthDate", Slot: "Clara"), Date(2024, 1, 20));
        var children = withSlots.Slots("ChildBirthDate").ToDictionary(x => x.Slot!, x => withSlots.Get(x)!.Value);
        output.WriteLine("With slots: " + string.Join(", ", children.Select(x =>
            string.Create(CultureInfo.InvariantCulture, $"ChildBirthDate[{x.Key}] = {x.Value:yyyy-MM-dd}"))));

        var eligible = allowance.Eligible(children.Values, period);
        var aged = children.Single(x => !allowance.IsEligible(x.Value, period));
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Eligible children in {period:yyyy-MM}: {eligible} ({aged.Key} turned {allowance.AgeLimit} on " +
            $"{aged.Value.AddYears(allowance.AgeLimit):yyyy-MM-dd}), allowance {allowance.Amount(eligible):N2}"));
    }

    private static DateTime Date(int year, int month, int day) => new(year, month, day);

    /// <summary>
    /// The 'Address': case field and optional case slot
    /// </summary>
    internal sealed record CaseValueAddress(string Field, string? Slot = null);

    /// <summary>
    /// The 'ValueStore': one value line per address
    /// </summary>
    internal sealed class CaseValueStore
    {
        private readonly Dictionary<CaseValueAddress, List<DateTime>> values = [];

        public void Add(CaseValueAddress address, DateTime value)
        {
            if (!values.TryGetValue(address, out var line))
            {
                values[address] = line = [];
            }
            line.Add(value);
        }

        public DateTime? Get(CaseValueAddress address) =>
            values.TryGetValue(address, out var line) ? line[^1] : null;

        public IEnumerable<CaseValueAddress> Slots(string field) =>
            values.Keys.Where(x => x.Field == field && x.Slot != null).OrderBy(x => x.Slot, StringComparer.Ordinal);
    }

    /// <summary>
    /// The rule that iterates the slots: an amount per child below the age limit
    /// </summary>
    internal sealed record ChildAllowance(decimal AmountPerChild, int AgeLimit)
    {
        public bool IsEligible(DateTime birthDate, DateTime period) => birthDate.AddYears(AgeLimit) > period;

        public int Eligible(IEnumerable<DateTime> birthDates, DateTime period) =>
            birthDates.Count(x => IsEligible(x, period));

        public decimal Amount(int eligible) => eligible * AmountPerChild;
    }
}
