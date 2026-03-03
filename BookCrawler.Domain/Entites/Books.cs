namespace BookCrawler.Domain.Entites;

public class Books : Product
{
    public string Author { get; set; }
    
    public Books(string name, decimal price, string description, string codEan, string url)
    {
        Id = Guid.NewGuid();
        Name = name;
        Price = price;
        Description = description;
        CodEan = codEan;
        SourceUrl = url;
        Author = name;
        CrawledAt = DateTime.UtcNow;
    }
}