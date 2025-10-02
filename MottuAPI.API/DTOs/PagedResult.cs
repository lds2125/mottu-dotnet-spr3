using System.Collections.Generic;

namespace MottuAPI.API.DTOs
{
    public class PagedResult<T>
    {
        public IEnumerable<T> Data { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
        public bool HasPreviousPage => Page > 1;
        public bool HasNextPage => Page < TotalPages;
        public Links Links { get; set; }
    }

    public class Links
    {
        public string Self { get; set; }
        public string First { get; set; }
        public string Last { get; set; }
        public string Previous { get; set; }
        public string Next { get; set; }
    }
}

