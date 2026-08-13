namespace Application.DTOs.Common
{
    public class PaginationParams
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SearchTerm { get; set; }
    }

    public class ComprehensiveFilterParams : PaginationParams
    {
        // فلاتر التواريخ
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        // فلاتر إضافية ذكية (تحديد نوع المحتوى المطلوب إظهاره فقط أو تواجده)
        public bool? HasPrescription { get; set; } // هل تحتوي على روشتة؟
        public bool? HasRadiology { get; set; }    // هل تحتوي على أشعة؟
        public bool? HasLab { get; set; }          // هل تحتوي على تحاليل؟
    }
}