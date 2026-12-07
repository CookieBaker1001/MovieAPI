namespace Movie.Core.Pagination;

public class PagedResult<T>
{
    public MetaData Meta { get; set; }
    public IEnumerable<T> Data { get; set; }
    
}
