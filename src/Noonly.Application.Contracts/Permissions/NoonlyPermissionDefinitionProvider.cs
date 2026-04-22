using Noonly.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace Noonly.Permissions;

public class NoonlyPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(NoonlyPermissions.GroupName);
        //Define your own permissions here. Example:
        //myGroup.AddPermission(NoonlyPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<NoonlyResource>(name);
    }
}
