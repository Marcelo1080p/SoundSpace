using SoundSpace.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace SoundSpace.Permissions;

public class SoundSpacePermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(SoundSpacePermissions.GroupName);

        //Define your own permissions here. Example:
        //myGroup.AddPermission(SoundSpacePermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<SoundSpaceResource>(name);
    }
}
