namespace BookCrawler.Domain.Entites;

public class User
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; protected set; }
    public string Email { get; protected set; }
    public string Password { get; protected set; }
    public List<Product> Favorites { get; private set; } = new List<Product>();

    public User(string name, string email, string password)
    {
        Name = name;
        Email = email;
        Password = password;
    }

    public void AddFavorite(Product product)
    {
        Favorites.Add(product);
    }
}