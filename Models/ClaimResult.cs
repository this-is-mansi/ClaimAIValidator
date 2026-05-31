namespace ClaimAIValidator.Models;

public class ClaimResult
{
	public string PolicyNumber { get; set; } = "";
	public string CustomerName { get; set; } = "";
	public string ClaimDate { get; set; } = "";
	public string HospitalName { get; set; } = "";
	public string Recommendation { get; set; } = "";
}