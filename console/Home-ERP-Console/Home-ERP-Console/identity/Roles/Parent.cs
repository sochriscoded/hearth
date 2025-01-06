namespace Home_ERP_Console;

public class Parent : Role
{
    private string roleName = "Parent";
    private string roleDescription = "Parents can adjust, modify, change, update almost all areas of the site, and can adjust and change any other person's role, except in certain instances.";
    private int roleId = 1;
    private bool canModifyGlobal = true;
    private bool canDeleteGlobal = true;
    private bool canCreateGlobal = true;
    private bool ApproverStatus = true;
}