using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enums
{
    public enum AppointmentStatus
    {
        Confirmed = 1,   
        InProgress = 2, 
        Completed = 3,
        Delayed = 4,
        MovedToEnd = 5,   
        NoShow = 6 ,
        Cancelled = 7,
    }
}
