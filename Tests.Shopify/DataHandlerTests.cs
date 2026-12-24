using ShopifyTests.Base;
using Apps.Shopify.Constants;
using Apps.Shopify.DataSourceHandlers;
using Apps.Shopify.Models.Identifiers;
using Apps.Shopify.Models.Request.Content;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Tests.Shopify;

[TestClass]
public class DataHandlerTests : TestBase
{
    private readonly DataSourceContext _emptyDataSourceContext = new() { SearchString = "" };

    private async Task TestHandler<T>(params object[] additionalArgs) where T : class
    {
        // Arrange
        var constructorArgs = new object[] { InvocationContext }.Concat(additionalArgs).ToArray();
        dynamic handler = Activator.CreateInstance(typeof(T), constructorArgs)!;

        // Act
        var result = await handler.GetDataAsync(_emptyDataSourceContext, CancellationToken.None);

        // Assert
        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }

    [TestMethod]
    public async Task ContentDataHandler_ReturnsContent()
    {
        var contentType = new ContentTypeIdentifier
        {
            ContentType = TranslatableResources.CollectionImage
        };

        await TestHandler<ContentDataHandler>(contentType);
    }

    [TestMethod]
    public async Task ProductDataHandler_ReturnsProducts() => await TestHandler<ProductDataHandler>();

    [TestMethod]
    public async Task ProductMetafieldKeyDataHandler_ReturnsMetafieldKeys() 
        => await TestHandler<ProductMetafieldKeyDataHandler>();

    [TestMethod]
    public async Task ArticleDataHandler_ReturnsArticles() => await TestHandler<ArticleDataHandler>();

    [TestMethod]
    public async Task ThemeDataHandler_ReturnsThemes() => await TestHandler<ThemeDataHandler>();

    [TestMethod]
    public async Task AssetThemeDataHandler_ReturnsAssetThemes()
    {
        // Arrange
        var theme = new ThemeIdentifier { ThemeId = "gid://shopify/OnlineStoreTheme/180081623324" };
        var contentRequest = new DownloadContentRequest { ContentId = "gid://shopify/OnlineStoreTheme/180081623324" };

        // Act
        await TestHandler<AssetThemeDataHandler>(theme, contentRequest);
    }

    [TestMethod]
    public async Task BlogDataHandler_ReturnsBlogs() => await TestHandler<BlogDataHandler>();

    [TestMethod]
    public async Task CollectionDataHandler_ReturnsCollections() => await TestHandler<CollectionDataHandler>();

    [TestMethod]
    public async Task LanguageDataHandler_ReturnsLanguages() => await TestHandler<LanguageDataHandler>();

    [TestMethod]
    public async Task MetafieldDataHandler_ReturnsMetafields() => await TestHandler<MetafieldDataHandler>();

    [TestMethod]
    public async Task NonPrimaryLanguageDataHandler_ReturnsNonPrimaryLanguages() 
        => await TestHandler<NonPrimaryLanguageDataHandler>();

    [TestMethod]
    public async Task PageDataHandler_ReturnsPages() => await TestHandler<PageDataHandler>();

    [TestMethod]
    public async Task ProductMetafieldDefinitionDataHandler_ReturnsProductMetafieldDefinitions() 
        => await TestHandler<ProductMetafieldDefinitionDataHandler>(new Apps.Shopify.Models.Request.Metafield.MetafieldOwnerRequest { ContentType = TranslatableResources.Product });

    [TestMethod]
    public async Task MarketDataHandler_ReturnsMarkets() => await TestHandler<MarketDataHandler>();
    
    [TestMethod]
    public async Task MenuDataHandler_ReturnsMenus() => await TestHandler<MenuDataHandler>();
    
    [TestMethod]
    public async Task DeliveryMethodDefinitionDataHandler_ReturnsDeliveryMethods() 
        => await TestHandler<DeliveryMethodDefinitionDataHandler>();
    
    [TestMethod]
    public async Task EmailTemplateDataHandler_ReturnsEmailTemplates() => await TestHandler<EmailTemplateDataHandler>();
    
    [TestMethod]
    public async Task ThemeJsonTemplateDataHandler_ReturnsJsonTemplates() 
        => await TestHandler<ThemeJsonTemplateDataHandler>();
    
    [TestMethod]
    public async Task FilterDataHandler_ReturnsFilters() => await TestHandler<FilterDataHandler>();
    
    [TestMethod]
    public async Task MediaImageDataHandler_ReturnsMediaImage() => await TestHandler<MediaImageDataHandler>();
    
    [TestMethod]
    public async Task ThemeAppEmbedDataHandler_ReturnsAppEmbeds() => await TestHandler<ThemeAppEmbedDataHandler>();
    
    [TestMethod]
    public async Task MetaobjectDataHandler_ReturnsMetaobjects() => await TestHandler<MetaobjectDataHandler>();
    
    [TestMethod]
    public async Task ThemeLocaleContentDataHandler_ReturnsThemeLocaleContent() 
        => await TestHandler<ThemeLocaleContentDataHandler>();
    
    [TestMethod]
    public async Task ThemeSectionGroupDataHandler_ReturnsThemeSectionGroups() 
        => await TestHandler<ThemeSectionGroupDataHandler>();
    
    [TestMethod]
    public async Task ThemeSettingsCategoryDataHandler_ReturnsThemeSettingsCategories() 
        => await TestHandler<ThemeSettingsCategoryDataHandler>();
    
    [TestMethod]
    public async Task ThemeSettingsDataSectionsDataHandler_ReturnsThemeSettingsDataSections() 
        => await TestHandler<ThemeSettingsDataSectionDataHandler>();
    
    [TestMethod]
    public async Task PackingSlipTemplateDataHandler_ReturnsPackingSlipTemplates() 
        => await TestHandler<PackingSlipTemplateDataHandler>();
    
    [TestMethod]
    public async Task PaymentGatewayDataHandler_ReturnsPaymentGateways() => await TestHandler<PaymentGatewayDataHandler>();
    
    [TestMethod]
    public async Task SellingPlanDataHandler_ReturnsSellingPlans() => await TestHandler<SellingPlanDataHandler>();
    
    [TestMethod]
    public async Task SellingPlanGroupDataHandler_ReturnsSellingPlanGroups() 
        => await TestHandler<SellingPlanGroupDataHandler>();
    
    [TestMethod]
    public async Task StorePolicyDataHandler_ReturnsStorePolicies() => await TestHandler<StorePolicyDataHandler>();
    
    [TestMethod]
    public async Task ArticleImageDataHandler_ReturnsArticleImages() => await TestHandler<ArticleImageDataHandler>();
    
    [TestMethod]
    public async Task CollectionImageDataHandler_ReturnsCollectionImages() 
        => await TestHandler<CollectionImageDataHandler>();
}
