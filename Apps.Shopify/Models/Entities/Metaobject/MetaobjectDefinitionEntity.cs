namespace Apps.Shopify.Models.Entities.Metaobject;

public class MetaobjectDefinitionEntity
{
    public string Name { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public MetaobjectCapabilitiesEntity? Capabilities { get; set; }

    public bool IsTranslatable => Capabilities?.Translatable?.Enabled == true;
}