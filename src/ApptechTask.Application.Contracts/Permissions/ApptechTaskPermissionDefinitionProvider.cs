using ApptechTask.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace ApptechTask.Permissions;

public class ApptechTaskPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(ApptechTaskPermissions.GroupName);

        var booksPermission = myGroup.AddPermission(ApptechTaskPermissions.Books.Default, L("Permission:Books"));
        booksPermission.AddChild(ApptechTaskPermissions.Books.Create, L("Permission:Books.Create"));
        booksPermission.AddChild(ApptechTaskPermissions.Books.Edit, L("Permission:Books.Edit"));
        booksPermission.AddChild(ApptechTaskPermissions.Books.Delete, L("Permission:Books.Delete"));
        //Define your own permissions here. Example:
        //myGroup.AddPermission(ApptechTaskPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<ApptechTaskResource>(name);
    }
}
