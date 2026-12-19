namespace EquipmentRental.Domain.Inventory;

public sealed class Laptop : Equipment
{
    public Laptop(string name, string manufacturer, int ramGb, string processor)
        : base(name, manufacturer)
    {
        if (ramGb <= 0)
            throw new ArgumentOutOfRangeException(nameof(ramGb), "Ilość RAM musi być dodatnia.");
        if (string.IsNullOrWhiteSpace(processor))
            throw new ArgumentException("Podaj model procesora.", nameof(processor));

        RamGb = ramGb;
        Processor = processor.Trim();
    }

    public int RamGb { get; }
    public string Processor { get; }

    public override string Category => "Laptop";
    public override string SpecificDetails => $"RAM: {RamGb} GB, CPU: {Processor}";
}
