namespace Home_ERP_Console;

public class PowerUser : Role
{
    private string roleName = "Power Users";
    private string roleDescription = "Older Children that are not adults, but don't need the same supervision as children";
    private int roleId = 3;
    private bool canModifyGlobal = false;
    private bool canDeleteGlobal = false;
    private bool canCreateGlobal = false;
    private bool ApproverStatus = false;
}