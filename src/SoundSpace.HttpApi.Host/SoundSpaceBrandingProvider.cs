using Microsoft.Extensions.Localization;
using SoundSpace.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace SoundSpace;

[Dependency(ReplaceServices = true)]
public class SoundSpaceBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<SoundSpaceResource> _localizer;

    public SoundSpaceBrandingProvider(IStringLocalizer<SoundSpaceResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
