using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopZone.Web.Models.Entities
{
    public class SellerDocument : BaseEntity
    {
        [Required]
        public int SellerId { get; set; }

        [ForeignKey("SellerId")]
        public virtual Seller Seller { get; set; }

        [Required]
        [StringLength(100)]
        public string DocumentType { get; set; } // e.g., CNIC Front, CNIC Back, NTN Certificate, Bank Letter

        [Required]
        [StringLength(255)]
        public string FileUrl { get; set; }

        [StringLength(200)]
        public string OriginalFileName { get; set; }

        public bool IsVerified { get; set; } = false;

        [StringLength(300)]
        public string VerificationNotes { get; set; }

        public DateTime? VerifiedAt { get; set; }
    }
}