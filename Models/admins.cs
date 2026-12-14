using System.ComponentModel.DataAnnotations;

namespace wkd_adventure.Models;

public class Admins
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(254)]
    public string AccountName { get; set; } = string.Empty;

}
