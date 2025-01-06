namespace Home_ERP_Console;

public class Session
{
    private int _sessionId { get; set; }
    private int _userId{ get; set; }
    private string _token{ get; set; }
    private int duration{get; set;}
    private int startTime{get; set;}
    private int endTime{get; set;}

    public Session(int userId)
    {
        _userId = userId;
    }
}