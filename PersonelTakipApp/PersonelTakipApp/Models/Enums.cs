namespace PersonelTakipApp.Models
{
    public enum AccountStatus
    {
        Pending = 0, // Onay bekliyor
        Active = 1,  // Aktif
        Passive = 2  // Pasif
    }

    public enum LeaveType
    {
        Annual = 1,  // Yıllık İzin
        Sick = 2,    // Hastalık İzni
        Excuse = 3,  // Mazeret İzni
        Unpaid = 4   // Ücretsiz İzin
    }

    public enum LeaveStatus
    {
        Pending = 0,   // Beklemede
        Approved = 1,  // Onaylandı
        Rejected = 2,  // Reddedildi
        Cancelled = 3  // İptal Edildi
    }
}