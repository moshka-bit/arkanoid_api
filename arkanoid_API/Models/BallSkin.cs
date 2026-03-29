using System.ComponentModel.DataAnnotations;

namespace arkanoid_API.Models;

public class BallSkin
{
    [Key]
    public int Id { get; set; }
    public string Name { get; set; }
    public int Price { get; set; }
}