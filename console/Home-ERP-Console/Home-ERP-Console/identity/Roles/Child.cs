namespace Home_ERP_Console;

public class Child : Role
{
    private string roleName = "Children";
    private string roleDescription = "Children that need supervision";
    private int roleId = 4;
    private bool canModifyGlobal = false;
    private bool canDeleteGlobal = false;
    private bool canCreateGlobal = false;
    private bool ApproverStatus = false;
}