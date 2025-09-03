using SoundSpace.Localization;
using Volo.Abp.Application.Services;

namespace SoundSpace;

/* Inherit your application services from this class.
 */
public abstract class SoundSpaceAppService : ApplicationService
{
    protected SoundSpaceAppService()
    {
        LocalizationResource = typeof(SoundSpaceResource);
    }
}
