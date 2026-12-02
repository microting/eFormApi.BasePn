using Microting.eFormApi.BasePn.Infrastructure.Models.Application.NavigationMenu;
using NUnit.Framework;

namespace Microting.eFormApi.BasePn.Test;

[TestFixture]
public class PluginMenuItemModelTests
{
    [Test]
    public void BadgeUrl_DefaultsToNull_SoExistingPluginsGetNoBadge()
    {
        var item = new PluginMenuItemModel();

        Assert.That(item.BadgeUrl, Is.Null);
    }
}
