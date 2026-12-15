using System.Data.Entity.Migrations;
using ShopZone.Web.Data;

namespace ShopZone.Web.Migrations
{
    internal sealed class Configuration : DbMigrationsConfiguration<ShopZoneDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(ShopZoneDbContext context)
        {
            DatabaseSeeder.Seed(context);
        }
    }
}