using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace arkanoid_API.Models;

public class User
{
    [Key]
    public int Id { get; set; }
    public string Name { get; set; }
    public string Login { get; set; }
    public string Password { get; set; }
    public int Money { get; set; }
    
    [Required]
    [ForeignKey("BallSkin")]
    
    public int? BallSkinId { get; set; }
    public BallSkin BallSkin { get; set; }
}