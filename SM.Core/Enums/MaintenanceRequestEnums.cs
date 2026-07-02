namespace SM.Core.Enums;


public enum RequestPriority
{
      Low = 1,
      Medium = 2,
      High = 3,
      Critical = 4
}

public enum RequestStatus
{
      Pending = 1,      // في انتظار موافقة
      Assigned = 2,     // تم تعيين فني
      InProgress = 3,   // جاري العمل
      Completed = 4,    // تم الانتهاء
      Cancelled = 5,    // ملغي
      OnHold = 6        // معلق
}