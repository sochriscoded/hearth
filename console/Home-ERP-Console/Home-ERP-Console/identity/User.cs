namespace Home_ERP_Console;

public class User
{
    private string _name;
    private int _userName;
    private string UserPassword { get; set; }
    private string UserEmail{ get; set; }
    private string UserPhone{ get; set; }
    private int _userId{ get; set; }

    public User(string name, int userName)
    {
        this._name = name;
        this._userName = userName;
    }
    
    
    
}