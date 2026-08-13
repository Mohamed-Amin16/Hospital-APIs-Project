using Microsoft.AspNetCore.Http;

public class UpdateDiagnosisDto
{
    public string Diagnosis { get; set; } = string.Empty;
}

public class UpdatePrescriptionImageDto
{
    public IFormFile? PrescriptionImageFile { get; set; } = null!;
}