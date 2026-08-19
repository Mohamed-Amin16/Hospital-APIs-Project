using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Prescription
{
    public class PrescriptionPreviewDto
    {
        public int PrescriptionId { get; set; }
        public bool HasShortage { get; set; }
        public string ShortageSummary { get; set; } = string.Empty; 
        public List<PrescriptionItemPreviewDto> Items { get; set; } = new();
    }

    public class PrescriptionItemPreviewDto
    {
        public int PrescriptionItemId { get; set; }
        public string MedicineName { get; set; } = string.Empty;
        public int RequestedQuantity { get; set; }        
        public int AvailableQuantity { get; set; }       
        public decimal UnitPrice { get; set; }           
        public bool IsAvailable => AvailableQuantity >= RequestedQuantity; 

        public int ShortageQuantity => RequestedQuantity > AvailableQuantity ? RequestedQuantity - AvailableQuantity : 0; // الكمية الناقصة
        public string StatusMessage { get; set; } = string.Empty; 
    }
}
