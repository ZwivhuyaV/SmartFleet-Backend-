namespace SmartFleet.Domain;

public enum ClaimStatus { Pending, Approved, Rejected }

public class Claim
{
    public int Id { get; set; }
    public string VehicleReg { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal EstimatedCost { get; set; }
    public ClaimStatus Status { get; set; } = ClaimStatus.Pending;
    public DateTime DateReported { get; set; } = DateTime.UtcNow;
}