using SoundSpace.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace SoundSpace.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class SoundSpaceController : AbpControllerBase
{
    protected SoundSpaceController()
    {
        LocalizationResource = typeof(SoundSpaceResource);
    }
}
