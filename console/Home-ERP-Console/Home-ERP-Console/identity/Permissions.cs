namespace Home_ERP_Console;

public class Permission
{
    private int PermissionId{get;set;}
    private string PermissionName{get;set;}
    private string Description{get;set;}

    public Permission(int permissionId, string permissionName, string description)
    {
        PermissionId = permissionId;
        PermissionName = permissionName;
        Description = description;
    }
}