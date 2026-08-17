using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class RadiologyRequest
    {
        public int Id { get; set; }

        public int VisitId { get; set; }
        public Visit Visit { get; set; } = null!;

        public int RadiologyTestId { get; set; }
        public RadiologyTest RadiologyTest { get; set; } = null!;

        public string NotesFromDoctor { get; set; } = string.Empty;

        public RadiologyRequestStatus Status { get; set; } = RadiologyRequestStatus.Pending;
        public decimal Price { get; set; }
        public int? PerformedByRadiologistId { get; set; }
        public Employee? PerformedByRadiologist { get; set; }
        public DateTime? PerformedAt { get; set; }
        public string ReportText { get; set; } = string.Empty; 
        public string ImageUrl { get; set; } = string.Empty;   
    }
}
