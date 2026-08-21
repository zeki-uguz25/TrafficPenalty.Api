using TrafficPenalty.Domain.Enums;

namespace TrafficPenalty.Domain.Entities;

public class Vehicle
{
    public int Id { get; private set; }
    public string PlateNumber { get; private set; } = null!;
    public VehicleType VehicleType { get; private set; }
    public string Brand { get; private set; } = null!;
    public string Model { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public ICollection<Penalty> Penalties { get; private set; } = new List<Penalty>();

    private Vehicle()
    {
        // EF Core için
    }

    public Vehicle(string plateNumber, VehicleType vehicleType, string brand, string model)
    {
        SetPlateNumber(plateNumber);
        VehicleType = vehicleType;
        SetBrand(brand);
        SetModel(model);
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(string plateNumber, VehicleType vehicleType, string brand, string model)
    {
        SetPlateNumber(plateNumber);
        VehicleType = vehicleType;
        SetBrand(brand);
        SetModel(model);
        UpdatedAt = DateTime.UtcNow;
    }

    private void SetPlateNumber(string plateNumber)
    {
        if (string.IsNullOrWhiteSpace(plateNumber))
            throw new ArgumentException("Plaka boş olamaz.", nameof(plateNumber));

        PlateNumber = plateNumber.Trim().ToUpperInvariant();
    }

    private void SetBrand(string brand)
    {
        if (string.IsNullOrWhiteSpace(brand))
            throw new ArgumentException("Marka boş olamaz.", nameof(brand));

        Brand = brand.Trim();
    }

    private void SetModel(string model)
    {
        if (string.IsNullOrWhiteSpace(model))
            throw new ArgumentException("Model boş olamaz.", nameof(model));

        Model = model.Trim();
    }
}
