using System.Text.Json.Serialization;

namespace _1_practice_API.Requests;

public class RegistringUser
{
    public string Name { get; set; }
    public string Login { get; set; }
    public string Password { get; set; }
}