using System.Web.Mvc;
using System.Web.Routing;

namespace ShopZone.Web
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            // SEO-friendly Category Route: /Catalog/Category/smartphones
            routes.MapRoute(
                name: "CatalogCategory",
                url: "Catalog/Category/{slug}",
                defaults: new { controller = "Catalog", action = "Category", slug = UrlParameter.Optional }
            );

            // SEO-friendly Product Details Route: /Product/Details/samsung-galaxy-s24-ultra-256gb
            routes.MapRoute(
                name: "ProductDetailsSlug",
                url: "Product/Details/{slug}",
                defaults: new { controller = "Product", action = "Details", slug = UrlParameter.Optional }
            );

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}