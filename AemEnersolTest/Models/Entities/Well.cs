using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AemEnersolTest.Models.Entities
{
    [Table("Well")]
    public class Well
    {
        #region Field Definition

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Column("Id")]
        [Display(Name = "Well Id")]
        public int Id { get; set; }

        [Required]
        [Column("PlatformId")]
        [ForeignKey("Platform")]
        [Display(Name = "Platform Id")]
        public int PlatformId { get; set; }

        [Column("UniqueName")]
        [StringLength(200)]
        [Display(Name = "Unique Name")]
        public string? UniqueName { get; set; }

        [Column("Latitude")]
        [Precision(18, 6)]
        [Display(Name = "Latitude")]
        public decimal? Latitude { get; set; }

        [Column("Longitude")]
        [Precision(18, 6)]
        [Display(Name = "Longitude")]
        public decimal? Longitude { get; set; }

        [Column("CreatedAt")]
        [Display(Name = "Date Created")]
        public DateTime? CreatedAt { get; set; }

        [Column("UpdatedAt")]
        [Display(Name = "Date Updated")]
        public DateTime? UpdatedAt { get; set; }

        #endregion

        #region Collections

        public Platform? Platform { get; set; }

        #endregion
    }
}
