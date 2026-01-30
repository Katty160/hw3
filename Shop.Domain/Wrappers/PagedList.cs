namespace Shop.Domain.Wrappers;

public class PagedList<T> where T : class
{
    public ICollection<T> Items { get; set; }
    public int Limit { get; set; }
    public int Offset { get; set; }
    public int TotalCount { get; set; }
}