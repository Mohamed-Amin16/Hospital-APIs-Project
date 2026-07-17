using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Clinic
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Specialization { get; set; }
        public string? Location { get; set; }
        public string? PhoneExtension { get; set; }
        public decimal DefaultPrice { get; set; }
        public string? Picture { get; set; }
        public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();

    }
}
