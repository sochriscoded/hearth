namespace Home_ERP_Console;

public class Adult : Role
{
    private string roleName = "Adult Children";
    private string roleDescription = "Adult children with independent access. Can do all things Parents can do, and can receive delegation authority from Parents";
    private int roleId = 2;
    private bool canModifyGlobal = true;
    private bool canDeleteGlobal = true;
    private bool canCreateGlobal = true;
    private bool ApproverStatus = true;
}