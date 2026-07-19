namespace EasypayAPI.DTOs
{
    // Request pagination parameters
    public class PaginationDto
    {
        private int _pageSize = 10;
        private const int MaxPageSize = 50;

        public int PageNumber { get; set; } = 1;

        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value > MaxPageSize
                ? MaxPageSize : value;
        }
    }

    // Response with pagination info
    public class PagedResponseDto<T>
    {
        public List<T> Data { get; set; }
            = new List<T>();
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
        public int TotalRecords { get; set; }
        public bool HasNextPage { get; set; }
        public bool HasPreviousPage { get; set; }
    }
}