# Blackbird.io Shopify

Blackbird is the new automation backbone for the language technology industry. Blackbird provides enterprise-scale automation and orchestration with a simple no-code/low-code platform. Blackbird enables ambitious organizations to identify, vet and automate as many processes as possible. Not just localization workflows, but any business and IT process. This repository represents an application that is deployable on Blackbird and usable inside the workflow editor.

## Introduction

<!-- begin docs -->

Shopify is a cloud-based e-commerce platform that enables users to create, customize, and manage online stores. It provides a wide range of features and tools for businesses to sell products and services online, including website templates, payment processing, inventory management, and marketing tools. Shopify allows users to reach customers across different channels, including web, mobile, social media, and marketplaces, making it a versatile solution for individuals, entrepreneurs, and enterprises looking to establish and grow their online presence.

## Connecting

1. In Blackbird, navigate to 'Apps' and search for Shopify.
2. Click _Add Connection_.
3. Name your connection for future reference e.g. 'My Shopify connection'.
4. In Shopify, create or open an app and configure the Admin API scopes it needs. Make sure to provide `read_locales` access scope. 
Other scopes that may be needed depending on desired actions are: 
`write_products`, `read_products`, `write_publications`, `read_publications`, `write_translations`, `read_translations`, 
`read_themes`, `read_content`, `read_markets`, `read_metaobjects`, `read_metaobject_definitions`,
`write_online_store_navigation`, `read_online_store_navigation`, `read_legal_policies`.
5. Copy the store name from the store domain. For example, if your domain is `mystore.myshopify.com`, then the store name is `mystore`.
6. In Blackbird, choose one of the supported connection methods:
7. `Developer API key`: paste the `Admin API access token`.
8. `Client credentials`: paste the `Client ID` and `Client secret` from the Shopify Dev Dashboard app settings. Blackbird exchanges them for a 24-hour access token automatically.
9. Click _Connect_.
10. Confirm that the connection has appeared and the status is _Connected_. 

## Actions

### Store

- **Download store** Download store's translatable content, such as the homepage title and meta description
- **Upload store** Upload store's translatable content, such as the homepage title and meta description
- **Get store locales information** Get primary and additional store locales
- **Download store resources** Download content of all store resource type items
- **Upload store resources** Upload content of all store resource type items
- **Download store content** Download content of the store. You should specify what resources you want to export: theme, menu, shop or shop policy.
- **Upload store content** Upload content of the store

### Articles

- **Search articles** Search articles with specific criteria
- **Download article** Download content of a specific article
- **Upload article** Upload content of a specific article

### Blogs

- **Search blogs** Search blogs with specific criteria
- **Download blog** Download content of a specific blog
- **Upload blog** Upload content of a specific blog

### Pages

- **Search pages** Search pages with specific criteria
- **Download page** Download content of a specific page
- **Upload page** Upload content of a specific page

### Products

- **Search products** Search products with specific criteria
- **Download product** Download content of a specific product
- **Upload product** Upload content of a specific product

### Metafields

- **Download metafields** Download metafield content of a specific product. Optionally filter by **Name contains** to include only metafields whose definition name contains the text (case-insensitive). Leave empty to download all metafields.
- **Upload metafields** Upload metafield content of a specific product
- **Search metafield definitions** Search metafield definitions with specific criteria
- **Get metafield** Get metafield details of a specific product
- **Update metafield** Update metafield value of a specific product, collection, page, blog post (article) or blog. Use `Product ID` for products, or `Content type` together with `Content ID` for any supported type; the metafield definition list depends on the selected type

### Themes

- **Download heme** Download content of a specific theme
- **Upload theme** Upload content of a specific theme
- **Search themes** Search themes with specific criteria

### Menus

- **Download menu** Download content of a specific menu
- **Upload menu** Upload content of a specific menu
- **Search menus** Search menus with specific criteria

### Delivery method definitions

- **Search delivery method definitions** Search delivery method definitions with specific criteria
- **Download delivery method definition** Download content of a specific delivery method definition
- **Upload delivery method definition** Upload content of a specific delivery method definition

### Email templates

- **Search email templates** Search email templates with specific criteria
- **Download email template** Download content of a specific email template
- **Upload email template** Upload content of a specific email template

### Store theme JSON templates

- **Search store theme JSON templates** Search store theme JSON templates with specific criteria
- **Download store theme JSON template** Download content of a specific store theme JSON template
- **Upload store theme JSON template** Upload content of a specific store theme JSON template

### Filters

> **Note**: Filters are managed in Shopify's [Search & Discovery](https://apps.shopify.com/search-and-discovery) app. 
> Set them up there before using the filter actions.

- **Search filters** Search filters with specific criteria
- **Download filter** Download content of a specific filter
- **Upload filter** Upload content of a specific filter

### Media images

- **Search media images** Search media images with specific criteria
- **Download media image** Download content of a specific media image
- **Upload media image** Upload content of a specific media image

### Store theme app embeds

- **Search store theme app embeds** Search store theme app embeds with specific criteria
- **Download store theme app embed** Download content of a specific store theme app embed
- **Upload store theme app embed** Upload content of a specific store theme app embed

### Metaobjects

- **Search metaobjects** Search metaobjects with specific criteria
- **Download metaobject** Download content of a specific metaobject
- **Upload metaobject** Upload content of a specific metaobject

### Store theme locale content

- **Search store theme locale content** Search store theme locale content with specific criteria
- **Download store theme locale content** Download content of a specific store theme locale content
- **Upload store theme locale content** Upload content of a specific store theme locale content

### Store theme section groups

- **Search store theme section groups** Search store theme section groups with specific criteria
- **Download store theme section group** Download content of a specific store theme section group
- **Upload store theme section group** Upload content of a specific store theme section group

### Store theme settings categories

- **Search store theme settings categories** Search store theme settings categories with specific criteria
- **Download store theme settings category** Download content of a specific store theme settings category
- **Upload store theme settings category** Upload content of a specific store theme settings category

### Store theme settings data sections

> **Note**: These actions only support vintage themes.

- **Search store theme settings data sections** Search store theme settings data sections with specific criteria
- **Download store theme settings data section** Download content of a specific store theme settings data section
- **Upload store theme settings data sections** Upload content of a specific store theme settings data section

### Packing slip templates

- **Search packing slip templates** Search packing slip templates with specific criteria
- **Download packing slip template** Download content of a specific packing slip template
- **Upload packing slip template** Upload content of a specific packing slip template

### Payment gateways

- **Search payment gateways** Search payment gateways with specific criteria
- **Download payment gateway** Download content of a specific payment gateway
- **Upload payment gateway** Upload content of a specific payment gateway

### Selling plans

> **Note**: Selling plans and selling plan groups are created by apps that support them, 
> such as [Shopify Subscriptions](https://apps.shopify.com/shopify-subscriptions). 
> Set them up before using the selling plans actions.

- **Search selling plans** Search selling plans with specific criteria
- **Download selling plan** Download content of a specific selling plan
- **Upload selling plan** Upload content of a specific selling plan

### Selling plan groups

- **Search selling plan groups** Search selling plan groups with specific criteria
- **Download selling plan group** Download content of a specific selling plan group
- **Upload selling plan group** Upload content of a specific selling plan group

### Store policies

- **Search store policies** Search store policies with specific criteria
- **Download store policy** Download content of a specific store policy
- **Upload store policy** Upload content of a specific store policy

### Article images

- **Search article images** Search article images with specific criteria
- **Download article image** Download content of a specific article image
- **Upload article image** Upload content of a specific article image

### Collection images

- **Search collection images** Search collection images with specific criteria
- **Download collection image** Download content of a specific collection image
- **Upload collection image** Upload content of a specific collection image

### Content

> **Note**: These actions support the following content types: collection, metafield, article, blog, page, theme, product, 
> menu, delivery method definition, email template, store theme JSON template, filter, media image, store theme app embed, 
> metaobject, store theme locale content, store theme section group, store theme settings category, 
> store theme settings data section, packing slip template, payment gateway, selling plan, selling plan group, store,
> store policy, article image, collection image.

- **Upload content** Upload content of a specific content type from a file
- **Download content** Download content of a specific content type
- **Search content** Search through different content types with specific criteria. The optional `Metafield key` (in the `namespace.key` format) together with `Metafield value contains` and/or `Metafield value does not contain` inputs return only items whose metafield value contains (or does not contain) the given text, e.g. content tagged for translation. Items without the metafield are kept by `Metafield value does not contain`. They apply to products, collections, pages, articles and blogs; other content types are left out when the filter is set
- **Update primary locale content** Update the original content in the store's primary (default) locale using a file generated by the Download content action. By default, this action runs in dry-run mode to validate and preview changes without modifying content in Shopify. Set Dry run to false to apply the changes.
- **Search associated resources** Search all translatable resources associated with a given content ID or URL
- **Search content by text** Search translatable content containing the given text. Theme content is searched in the selected theme or the live theme by default. Menus are matched by title only, not by menu item texts

## Events

### Articles

- **On article created**
- **On article updated**

### Pages

- **On page created**
- **On page updated**

### Products

- **On product created**
- **On product deleted**
- **On product updated**
- **On product publications added**
- **On product publications deleted**

### Locales

- **On locale created**
- **On locale updated**

### Content

> **Note**: These events support the following content types: collection, article, blog, page, product, metaobject, *menu, delivery method definition, email template, store theme JSON template, filter, media image, store theme app embed, store theme locale content, store theme section group, store theme settings category, packing slip template, store theme settings data section, payment gateway, selling plan, selling plan group, store, store policy, article image, collection image*.
>
> Shopify doesn't expose an update date for the content types in italic. The 'Updated at' output will always be empty for them.

- **On content updated**

## Example

The following example shows how a bird can be setup so that anytime a Shopify product is updated, we get the locale setup of the online store, download the source content for the updated product as an HTML file, translate the file into all target locales using GlobalLink NOW MT solution and update all target products.

![Sample Bird](image/README/ShopifySampleBird.png)

## Demo video

Shopify + DeepL + OpenAI: Multilingual Products in Minutes
[![Watch the video](https://img.youtube.com/vi/z7ILq75EVcY/0.jpg)](https://www.youtube.com/watch?v=z7ILq75EVcY)

## Feedback

Do you want to use this app or do you have feedback on our implementation? Reach out to us using the [established channels](https://www.blackbird.io/) or create an issue.

<!-- end docs -->
