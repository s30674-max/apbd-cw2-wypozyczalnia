namespace EquipmentRental.Domain.Inventory;

public sealed class Camera : Equipment
{
    public Camera(string name, string manufacturer, double megapixels, bool hasInterchangeableLens)
        : base(name, manufacturer)
    {
        if (megapixels <= 0)
            throw new ArgumentOutOfRangeException(nameof(megapixels), "Rozdzielczość matrycy musi być dodatnia.");

        Megapixels = megapixels;
        HasInterchangeableLens = hasInterchangeableLens;
    }

    public double Megapixels { get; }
    public bool HasInterchangeableLens { get; }

    public override string Category => "Aparat";
    public override string SpecificDetails =>
        $"Matryca: {Megapixels} Mpx, wymienna optyka: {(HasInterchangeableLens ? "tak" : "nie")}";
}
