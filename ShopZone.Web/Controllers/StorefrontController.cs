using System;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using ShopZone.Web.Data;
using ShopZone.Web.Models.ViewModels;
using ShopZone.Web.Security;

namespace ShopZone.Web.Controllers
{
    public class StorefrontController : Controller
    {
        private readonly ShopZoneDbContext _db = new ShopZoneDbContext();

        [ChildActionOnly]
        public ActionResult MegaMenu()
        {
            var categories = _db.Categories
                .Where(c => !c.IsDeleted && c.IsActive && c.ShowInMegaMenu && c.ParentCategoryId == null)
                .OrderBy(c => c.DisplayOrder)
                .Select(c => new MegaMenuCategoryViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    Slug = c.Slug,
                    IconClass = c.IconClass,
                    BannerImageUrl = c.BannerImageUrl,
                    SubCategories = c.SubCategories
                        .Where(sc => !sc.IsDeleted && sc.IsActive)
                        .OrderBy(sc => sc.DisplayOrder)
                        .Select(sc => new MegaMenuSubCategoryViewModel
                        {
                            Id = sc.Id,
                            Name = sc.Name,
                            Slug = sc.Slug
                        })
                        .ToList()
                })
                .ToList();

            return PartialView("_MegaMenuPartial", categories);
        }

        [ChildActionOnly]
        public ActionResult HeaderUserBar()
        {
            var cityCookie = Request.Cookies["SZ_DeliveryCity"];
            var selectedCity = (cityCookie != null && !string.IsNullOrWhiteSpace(cityCookie.Value))
                ? HttpUtility.UrlDecode(cityCookie.Value)
                : "Karachi";

            var model = new HeaderStatusViewModel
            {
                SelectedCity = selectedCity
            };

            if (User.Identity.IsAuthenticated)
            {
                var userId = User.Identity.GetUserId();
                var user = _db.Users.FirstOrDefault(u => u.Id == userId);

                model.DisplayName = user != null && !string.IsNullOrWhiteSpace(user.FullName)
                    ? user.FullName.Split(' ')[0]
                    : User.Identity.Name;

                model.IsSeller = User.IsInRole(AppRoles.Seller);
                model.IsAdmin = User.IsInRole(AppRoles.SuperAdmin) || User.IsInRole(AppRoles.Admin);

                var cart = _db.ShoppingCarts.Include(c => c.Items).FirstOrDefault(c => c.UserId == userId && !c.IsDeleted);
                model.CartItemCount = cart != null ? cart.Items.Where(i => !i.IsDeleted).Sum(i => (int?)i.Quantity) ?? 0 : 0;

                model.WishlistCount = _db.WishlistItems.Count(w => w.UserId == userId && !w.IsDeleted);
                model.UnreadNotificationsCount = _db.UserNotifications.Count(n => n.UserId == userId && !n.IsRead && !n.IsDeleted);
            }
            else
            {
                var guestCookie = Request.Cookies["SZ_GuestToken"];
                if (guestCookie != null && !string.IsNullOrWhiteSpace(guestCookie.Value))
                {
                    var token = guestCookie.Value;
                    var cart = _db.ShoppingCarts.Include(c => c.Items).FirstOrDefault(c => c.GuestToken == token && !c.IsDeleted);
                    model.CartItemCount = cart != null ? cart.Items.Where(i => !i.IsDeleted).Sum(i => (int?)i.Quantity) ?? 0 : 0;
                }
            }

            return PartialView("_HeaderUserBarPartial", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SetDeliveryCity(string city, string returnUrl)
        {
            if (!string.IsNullOrWhiteSpace(city))
            {
                var cookie = new HttpCookie("SZ_DeliveryCity", HttpUtility.UrlEncode(city.Trim()))
                {
                    Expires = DateTime.UtcNow.AddDays(30),
                    HttpOnly = false
                };
                Response.Cookies.Add(cookie);
            }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}