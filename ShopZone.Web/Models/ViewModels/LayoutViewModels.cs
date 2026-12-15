using System.Collections.Generic;

namespace ShopZone.Web.Models.ViewModels
{
    public class HeaderStatusViewModel
    {
        public string SelectedCity { get; set; } = "Karachi";
        public int CartItemCount { get; set; }
        public int WishlistCount { get; set; }
        public int UnreadNotificationsCount { get; set; }
        public bool IsSeller { get; set; }
        public bool IsAdmin { get; set; }
        public string DisplayName { get; set; }
    }

    public class MegaMenuCategoryViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Slug { get; set; }
        public string IconClass { get; set; }
        public string BannerImageUrl { get; set; }
        public List<MegaMenuSubCategoryViewModel> SubCategories { get; set; } = new List<MegaMenuSubCategoryViewModel>();
    }

    public class MegaMenuSubCategoryViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Slug { get; set; }
    }
}