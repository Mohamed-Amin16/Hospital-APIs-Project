namespace Application.DTOs.Contact
{
    public class SendHospitalMessageDto
    {
        public string SenderName { get; set; } = string.Empty;
        public string SenderEmail { get; set; } = string.Empty;
        public string MessageBody { get; set; } = string.Empty;
    }
}