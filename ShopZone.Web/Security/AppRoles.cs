namespace ShopZone.Web.Security
{
    public static class AppRoles
    {
        public const string SuperAdmin = "SuperAdmin";
        public const string Admin = "Admin";
        public const string Seller = "Seller";
        public const string Customer = "Customer";
        public const string SupportAgent = "SupportAgent";

        public const string AdminOrSuperAdmin = "SuperAdmin,Admin";
        public const string StaffRoles = "SuperAdmin,Admin,SupportAgent";
    }
}