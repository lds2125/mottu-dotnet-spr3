using Microsoft.AspNetCore.Http;
using MottuAPI.API.DTOs;
using System;

namespace MottuAPI.API.Helpers
{
    public static class HateoasHelper
    {
        public static Links GenerateLinks(HttpRequest request, string controller, int id)
        {
            var baseUrl = $"{request.Scheme}://{request.Host}";
            
            return new Links
            {
                Self = $"{baseUrl}/api/{controller}/{id}",
                First = $"{baseUrl}/api/{controller}?page=1",
                Last = $"{baseUrl}/api/{controller}?page=1" // Will be updated with actual last page
            };
        }

        public static Links GeneratePagedLinks(HttpRequest request, string controller, int page, int pageSize, int totalPages)
        {
            var baseUrl = $"{request.Scheme}://{request.Host}";
            var links = new Links
            {
                Self = $"{baseUrl}/api/{controller}?page={page}&pageSize={pageSize}",
                First = $"{baseUrl}/api/{controller}?page=1&pageSize={pageSize}",
                Last = $"{baseUrl}/api/{controller}?page={totalPages}&pageSize={pageSize}"
            };

            if (page > 1)
            {
                links.Previous = $"{baseUrl}/api/{controller}?page={page - 1}&pageSize={pageSize}";
            }

            if (page < totalPages)
            {
                links.Next = $"{baseUrl}/api/{controller}?page={page + 1}&pageSize={pageSize}";
            }

            return links;
        }

        public static PagedResult<T> CreatePagedResult<T>(
            System.Collections.Generic.IEnumerable<T> data,
            int page,
            int pageSize,
            int totalCount,
            HttpRequest request,
            string controller)
        {
            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);
            
            return new PagedResult<T>
            {
                Data = data,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                Links = GeneratePagedLinks(request, controller, page, pageSize, totalPages)
            };
        }
    }
}

