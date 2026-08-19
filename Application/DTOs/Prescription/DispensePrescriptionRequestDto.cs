using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Prescription
{
    public class DispensePrescriptionRequestDto
    {
        public int PrescriptionId { get; set; }
        public List<DispenseItemDto> ItemsToDispense { get; set; } = new();
    }

    public class DispenseItemDto
    {
        public int PrescriptionItemId { get; set; }
        public int QuantityToDispense { get; set; } 
    }
}
