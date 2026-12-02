namespace Microting.eFormApi.BasePn.Infrastructure.Models.Application.NavigationMenu;

using System.Collections.Generic;

public class PluginMenuItemModel
{
    public string E2EId { get; set; }
    public string Link { get; set; }
    public string Name { get; set; }
    public MenuItemTypeEnum Type { get; set; }
    public int Position { get; set; }
    public PluginMenuTemplateModel MenuTemplate { get; set; }

    public List<PluginMenuItemModel> ChildItems
        = new List<PluginMenuItemModel>();
    public List<PluginMenuTranslationModel> Translations { get; set; }
        = new List<PluginMenuTranslationModel>();

    public bool IsInternalLink { get; set; }

    /// <summary>
    /// Relative API path (e.g. <c>api/my-plugin/leads/new-count</c>) the host calls with GET
    /// to show a count badge on this menu entry. The endpoint returns the usual
    /// <c>OperationDataResult</c> envelope whose <c>model</c> has a numeric <c>count</c>:
    /// <c>{ "success": true, "model": { "count": 3 } }</c>. The badge shows only when count &gt; 0;
    /// failed calls show no badge. A leading slash is optional. Null or empty (the default) means no badge and no request.
    /// </summary>
    public string BadgeUrl { get; set; }
}