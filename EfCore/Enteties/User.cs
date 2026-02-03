namespace EfCore.Enteties;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }

    public UserDetail UserDetail { get; set; }

}
