namespace SIGT.Municipal.Core.Entities.CustomEntities;

public class Pagination
{
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
    public int PageSize { get; set; }
    public int TotalRecords { get; set; }
    public bool HasPreviousPage { get; set; }
    public bool HasNextPage { get; set; }
    public int? NextPageNumber { get; set; }
    public int? PreviousPageNumber { get; set; }

    public static Pagination Create(int currentPage, int pageSize, int totalRecords)
    {
        var totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);
        return new Pagination
        {
            CurrentPage = currentPage,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = totalPages == 0 ? 1 : totalPages,
            HasPreviousPage = currentPage > 1,
            HasNextPage = currentPage < totalPages,
            PreviousPageNumber = currentPage > 1 ? currentPage - 1 : null,
            NextPageNumber = currentPage < totalPages ? currentPage + 1 : null
        };
    }
}

public class ResponseGetPagination<T> : ApiResponse<T>
{
    public Pagination Pagination { get; set; } = new();

    public static ResponseGetPagination<T> Ok(T data, Pagination pagination, string message = "OK")
    {
        return new ResponseGetPagination<T>
        {
            Succeeded = true,
            StatusCode = 200,
            Data = data,
            Pagination = pagination,
            Messages = new List<Message> { Message.Ok(message) }
        };
    }
}
