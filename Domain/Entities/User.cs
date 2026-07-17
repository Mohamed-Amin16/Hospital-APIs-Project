using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class User: IdentityUser
    {

        public string? NationalId { get; set; }
        public string FullName { get; set; }
        public DateTime? BirthDate { get; set; }
        public string? Picture { get; set; }
        public Patient? Patient { get; set; }
        public Doctor? Doctor { get; set; }
        public Employee? Employee { get; set; }
    }

}
