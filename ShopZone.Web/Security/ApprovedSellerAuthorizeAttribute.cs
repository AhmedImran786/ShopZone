using System.Linq;
using System.Web;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using ShopZone.Web.Data;
using ShopZone.Web.Models.Entities;

namespace ShopZone.Web.Security
{
    public class ApprovedSellerAuthorizeAttribute : AuthorizeAttribute
    {
        public ApprovedSellerAuthorizeAttribute()
        {
            Roles = AppRoles.Seller;
        }

        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            if (!base.AuthorizeCore(httpContext))
                return false;

            var userId = httpContext.User.Identity.GetUserId();
            if (string.IsNullOrEmpty(userId))
                return false;

            using (var db = new ShopZoneDbContext())
            {
                var seller = db.Sellers.FirstOrDefault(s => s.UserId == userId && !s.IsDeleted);
                return seller != null && seller.ApprovalStatus == SellerApprovalStatus.Approved;
            }
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            if (!filterContext.HttpContext.User.Identity.IsAuthenticated)
            {
                base.HandleUnauthorizedRequest(filterContext);
                return;
            }

            // Authenticated user without an approved seller account goes to Seller Onboarding/Status page
            filterContext.Result = new RedirectResult("~/SellerPortal/Status");
        }
    }
}