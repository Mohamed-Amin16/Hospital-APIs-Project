using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enums
{
    public enum RadiologyRequestStatus
    {
        Pending = 1,     // تم الطلب وبانتظار إجراء الأشعة
        InProgress = 2,  // قيد الإجراء داخل المعمل
        Completed = 3,   // تم الفحص ورفع التقرير والصور
        Cancelled = 4    // تم إلغاء الطلب
    }
}
