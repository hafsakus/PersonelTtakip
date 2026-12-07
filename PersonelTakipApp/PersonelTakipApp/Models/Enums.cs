namespace PersonelTakipApp.Models
{
    public enum AccountStatus
    {
        Pending = 0, 
        Active = 1,  
        Passive = 2  
    }

    public enum LeaveType
    {
        Annual = 1, 
        Sick = 2,   
        Excuse = 3,  
        Unpaid = 4   
    }

    public enum LeaveStatus
    {
        Pending = 0,  
        Approved = 1, 
        Rejected = 2,  
        Cancelled = 3  
    }
}