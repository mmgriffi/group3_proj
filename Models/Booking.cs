using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace wkd_adventure.Models
{
    public class Booking
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(254, ErrorMessage = "Name cannot exceed 254 characters.")]
        [Display(Name = "Customer Name")]
        public string? CustomerName { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(254, ErrorMessage = "Email cannot exceed 254 characters.")]
        [Display(Name = "Email address")]
        public string? CustomerEmail { get; set; }

        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        [Display(Name = "Phone number")]
        public string? CustomerPhone { get; set; }

        [Display(Name = "Booking Date")]
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd@HH:mm}")]
        public DateTime BookingDate { get; set; }

        [Display(Name = "Adventure Type")]
        [Required(ErrorMessage = "Adventure type is required.")]
        public string? AdventureType { get; set; }

        [Display(Name = "Price ")]
        [Required(ErrorMessage = "Price is required.")]
        [Range(1, 100)]
        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(8, 2)")]
        public decimal Price { get; set; } = decimal.Zero;


    }
}
