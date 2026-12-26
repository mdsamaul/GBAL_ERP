namespace GCTL.Core.ViewModels.BloodGroup;

public class BloodGroupSetupViewModel : BaseViewModel
{
    public string? PrimaryKeyValue { get; set; }
    public decimal autoId { get; set; }
    public string? BloodGroup { get; set; }
    public string? banglaBloodGroup { get; set; }
    public int TotalRecords { get; set; }
}
