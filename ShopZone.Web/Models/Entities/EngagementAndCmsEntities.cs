using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopZone.Web.Models.Entities
{
    public class ProductReview : BaseEntity
    {
        [Required]
        public int ProductId { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }

        [Required]
        [StringLength(128)]
        public string UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }

        public int? OrderItemId { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        [StringLength(150)]
        public string Title { get; set; }

        [Required]
        [StringLength(2000)]
        public string Comment { get; set; }

        public bool IsVerifiedPurchase { get; set; } = false;

        public bool IsApproved { get; set; } = true;

        [StringLength(1000)]
        public string SellerReply { get; set; }

        public DateTime? SellerRepliedAt { get; set; }
    }

    public class ProductQuestion : BaseEntity
    {
        [Required]
        public int ProductId { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }

        [Required]
        [StringLength(128)]
        public string AskedByUserId { get; set; }

        [ForeignKey("AskedByUserId")]
        public virtual ApplicationUser AskedByUser { get; set; }

        [Required]
        [StringLength(1000)]
        public string QuestionText { get; set; }

        [StringLength(1500)]
        public string AnswerText { get; set; }

        [StringLength(128)]
        public string AnsweredByUserId { get; set; }

        public DateTime? AnsweredAt { get; set; }

        public bool IsPublished { get; set; } = true;
    }

    public class SupportTicket : BaseEntity
    {
        [Required]
        [StringLength(40)]
        public string TicketNumber { get; set; }

        [Required]
        [StringLength(128)]
        public string UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }

        public int? OrderId { get; set; }

        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }

        [Required]
        [StringLength(80)]
        public string Category { get; set; } // OrderIssue, Payment, Return, SellerSupport, Account

        public TicketPriority Priority { get; set; } = TicketPriority.Medium;

        public TicketStatus Status { get; set; } = TicketStatus.Open;

        [Required]
        [StringLength(200)]
        public string Subject { get; set; }

        [StringLength(128)]
        public string AssignedToStaffId { get; set; }

        public virtual ICollection<TicketMessage> Messages { get; set; } = new HashSet<TicketMessage>();
    }

    public class TicketMessage : BaseEntity
    {
        [Required]
        public int SupportTicketId { get; set; }

        [ForeignKey("SupportTicketId")]
        public virtual SupportTicket SupportTicket { get; set; }

        [Required]
        [StringLength(128)]
        public string SenderUserId { get; set; }

        [ForeignKey("SenderUserId")]
        public virtual ApplicationUser SenderUser { get; set; }

        public bool IsStaffReply { get; set; } = false;

        [Required]
        public string MessageBody { get; set; }

        [StringLength(255)]
        public string AttachmentUrl { get; set; }
    }

    public class UserNotification : BaseEntity
    {
        [Required]
        [StringLength(128)]
        public string UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }

        [Required]
        [StringLength(150)]
        public string Title { get; set; }

        [Required]
        [StringLength(500)]
        public string Message { get; set; }

        [StringLength(255)]
        public string ActionUrl { get; set; }

        public bool IsRead { get; set; } = false;
    }

    public class Banner : BaseEntity
    {
        [Required]
        [StringLength(150)]
        public string Title { get; set; }

        [StringLength(250)]
        public string Subtitle { get; set; }

        [Required]
        [StringLength(255)]
        public string ImageUrl { get; set; }

        [StringLength(255)]
        public string MobileImageUrl { get; set; }

        [StringLength(255)]
        public string TargetUrl { get; set; }

        [Required]
        [StringLength(50)]
        public string PlacementZone { get; set; } // HeroSlider, SubHeroStrip, MidPagePromo, CategoryBanner

        public int DisplayOrder { get; set; } = 0;

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public bool IsActive { get; set; } = true;
    }

    public class HomepageSection : BaseEntity
    {
        [Required]
        [StringLength(120)]
        public string Title { get; set; }

        [Required]
        [StringLength(60)]
        public string SectionKey { get; set; } // FlashSales, TodaysDeals, BestSellers, Trending, NewArrivals, FeaturedBrands

        public int DisplayOrder { get; set; } = 0;

        public int MaxItemsToShow { get; set; } = 12;

        public bool IsVisible { get; set; } = true;
    }

    public class SiteSetting : BaseEntity
    {
        [Required]
        [StringLength(100)]
        public string SettingKey { get; set; }

        [Required]
        public string SettingValue { get; set; }

        [StringLength(250)]
        public string Description { get; set; }
    }

    public class AuditLog : BaseEntity
    {
        [StringLength(128)]
        public string UserId { get; set; }

        [Required]
        [StringLength(100)]
        public string Action { get; set; }

        [Required]
        [StringLength(100)]
        public string EntityName { get; set; }

        [StringLength(64)]
        public string EntityId { get; set; }

        public string OldValuesJson { get; set; }

        public string NewValuesJson { get; set; }

        [StringLength(50)]
        public string IpAddress { get; set; }
    }
}