using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(ShopZone.Web.Startup))]
namespace ShopZone.Web
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
