using System;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using ShopZone.Web.Data;
using ShopZone.Web.Models.Entities;
using ShopZone.Web.Models.ViewModels;

namespace ShopZone.Web.Controllers
{
    [Authorize]
    public class CustomerController : Controller
    {
        private readonly ShopZoneDbContext _db = new ShopZoneDbContext();

        // GET: /Customer/Profile
        public new ActionResult Profile()
        {
            var userId = User.Identity.GetUserId();
            var user = _db.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null) return HttpNotFound();

            var cityCookie = Request.Cookies["SZ_DeliveryCity"];
            string preferredCity = (cityCookie != null && !string.IsNullOrWhiteSpace(cityCookie.Value))
                ? HttpUtility.UrlDecode(cityCookie.Value)
                : "Karachi";

            var vm = new CustomerProfileViewModel
            {
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                PreferredCity = preferredCity
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public new ActionResult Profile(CustomerProfileViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var userId = User.Identity.GetUserId();
            var user = _db.Users.FirstOrDefault(u => u.Id == userId);
            if (user != null)
            {
                user.FullName = model.FullName.Trim();
                user.PhoneNumber = model.PhoneNumber.Trim();
                _db.SaveChanges();

                if (!string.IsNullOrWhiteSpace(model.PreferredCity))
                {
                    Response.Cookies.Add(new HttpCookie("SZ_DeliveryCity", HttpUtility.UrlEncode(model.PreferredCity.Trim()))
                    {
                        Expires = DateTime.UtcNow.AddDays(30)
                    });
                }

                TempData["SuccessMessage"] = "Your profile has been updated.";
            }
            return RedirectToAction("Profile");
        }

        // GET: /Customer/Addresses
        public ActionResult Addresses()
        {
            var userId = User.Identity.GetUserId();
            var addresses = _db.CustomerAddresses
                .Where(a => a.UserId == userId && !a.IsDeleted)
                .OrderByDescending(a => a.IsDefaultShipping)
                .ThenByDescending(a => a.CreatedAt)
                .ToList();

            ViewBag.NewAddress = new CustomerAddressFormViewModel();
            return View(addresses);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveAddress(CustomerAddressFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please complete all required address fields.";
                return RedirectToAction("Addresses");
            }

            var userId = User.Identity.GetUserId();
            var existingAddresses = _db.CustomerAddresses.Where(a => a.UserId == userId && !a.IsDeleted).ToList();

            if (model.IsDefault || !existingAddresses.Any())
            {
                foreach (var addr in existingAddresses)
                {
                    addr.IsDefaultShipping = false;
                    addr.IsDefaultBilling = false;
                }
                model.IsDefault = true;
            }

            _db.CustomerAddresses.Add(new CustomerAddress
            {
                UserId = userId,
                Label = model.Label.Trim(),
                RecipientName = model.RecipientName.Trim(),
                PhoneNumber = model.RecipientPhone.Trim(),
                StreetAddress = model.AddressLine1.Trim(),
                AreaOrSector = model.AddressLine2?.Trim(),
                City = model.City.Trim(),
                Province = model.Province.Trim(),
                PostalCode = model.PostalCode?.Trim(),
                IsDefaultShipping = model.IsDefault,
                IsDefaultBilling = model.IsDefault
            });
            _db.SaveChanges();

            TempData["SuccessMessage"] = "Delivery address saved.";
            return RedirectToAction("Addresses");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteAddress(int id)
        {
            var userId = User.Identity.GetUserId();
            var addr = _db.CustomerAddresses.FirstOrDefault(a => a.Id == id && a.UserId == userId && !a.IsDeleted);
            if (addr != null)
            {
                addr.IsDeleted = true;
                _db.SaveChanges();
                TempData["SuccessMessage"] = "Address removed.";
            }
            return RedirectToAction("Addresses");
        }

        // GET: /Customer/Wishlist
        public ActionResult Wishlist()
        {
            var userId = User.Identity.GetUserId();
            var productIds = _db.WishlistItems
                .Where(w => w.UserId == userId && !w.IsDeleted)
                .OrderByDescending(w => w.CreatedAt)
                .Select(w => w.ProductId)
                .ToList();

            var products = _db.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Images)
                .Include(p => p.SellerOffers.Select(o => o.Seller))
                .Include(p => p.SellerOffers.Select(o => o.InventoryItems))
                .Where(p => productIds.Contains(p.Id) && !p.IsDeleted)
                .ToList()
                .Select(HomeController.MapToProductCard)
                .ToList();

            return View(products);
        }

        // GET: /Customer/Orders
        public ActionResult Orders()
        {
            var userId = User.Identity.GetUserId();
            var orders = _db.Orders
                .Include(o => o.Items)
                .Where(o => o.CustomerUserId == userId && !o.IsDeleted)
                .OrderByDescending(o => o.CreatedAt)
                .ToList();

            return View(orders);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _db.Dispose();
            base.Dispose(disposing);
        }
    }
}