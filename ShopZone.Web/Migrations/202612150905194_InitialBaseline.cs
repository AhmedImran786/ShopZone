namespace ShopZone.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class InitialBaseline : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AspNetUsers", "FullName", c => c.String(nullable: false, maxLength: 100, defaultValue: "ShopZone User"));
            AddColumn("dbo.AspNetUsers", "ProfileImageUrl", c => c.String(maxLength: 255));
            AddColumn("dbo.AspNetUsers", "IsActive", c => c.Boolean(nullable: false, defaultValue: true));
            AddColumn("dbo.AspNetUsers", "CreatedAt", c => c.DateTime(nullable: false, defaultValueSql: "GETUTCDATE()"));
            AddColumn("dbo.AspNetUsers", "LastLoginAt", c => c.DateTime());
        }

        public override void Down()
        {
            DropColumn("dbo.AspNetUsers", "LastLoginAt");
            DropColumn("dbo.AspNetUsers", "CreatedAt");
            DropColumn("dbo.AspNetUsers", "IsActive");
            DropColumn("dbo.AspNetUsers", "ProfileImageUrl");
            DropColumn("dbo.AspNetUsers", "FullName");
        }
    }
}