using VyungAbpDMS.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace VyungAbpDMS.Permissions;

public class VyungAbpDMSPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(VyungAbpDMSPermissions.GroupName);


        myGroup.AddPermission(VyungAbpDMSPermissions.Dashboard.Host, L("Permission:Dashboard"), MultiTenancySides.Host);

        var booksPermission = myGroup.AddPermission(VyungAbpDMSPermissions.Books.Default, L("Permission:Books"));
        booksPermission.AddChild(VyungAbpDMSPermissions.Books.Create, L("Permission:Books.Create"));
        booksPermission.AddChild(VyungAbpDMSPermissions.Books.Edit, L("Permission:Books.Edit"));
        booksPermission.AddChild(VyungAbpDMSPermissions.Books.Delete, L("Permission:Books.Delete"));

        //Define your own permissions here. Example:
        //myGroup.AddPermission(VyungAbpDMSPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<VyungAbpDMSResource>(name);
    }
}
