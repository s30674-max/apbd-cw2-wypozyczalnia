namespace EquipmentRental.Domain.Inventory;

public sealed class Projector : Equipment
{
    public Projector(string name, string manufacturer, int brightnessLumens, string resolution)
        : base(name, manufacturer)
    {
        if (brightnessLumens <= 0)
            throw new ArgumentOutOfRangeException(nameof(brightnessLumens), "Jasność musi być dodatnia.");
        if (string.IsNullOrWhiteSpace(resolution))
            throw new ArgumentException("Podaj rozdzielczość.", nameof(resolution));

        BrightnessLumens = brightnessLumens;
        Resolution = resolution.Trim();
    }

    public int BrightnessLumens { get; }
    public string Resolution { get; }

    public override string Category => "Projektor";
    public override string SpecificDetails => $"Jasność: {BrightnessLumens} lm, rozdzielczość: {Resolution}";
}
