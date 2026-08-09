namespace Domain.Enums
{
    public enum Frequency
    {
        OnceDaily = 1,        // مرة يومياً
        TwiceDaily = 2,       // مرتين يومياً (كل 12 ساعة)
        ThreeTimesDaily = 3,  // 3 مرات يومياً (كل 8 ساعات)
        FourTimesDaily = 4,   // 4 مرات يومياً (كل 6 ساعات)
        EveryOtherDay = 5,    // يوم بعد يوم
        OnceWeekly = 6,       // مرة أسبوعياً
        WhenNeeded = 7        // عند اللزوم
    }
}