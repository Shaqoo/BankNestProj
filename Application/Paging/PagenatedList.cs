using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Paging
{
    public class PagedList<T> where T : notnull
    {
        public required List<T> Items { get; set; }
        public int TotalItems { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public uint TotalPages => (uint)Math.Ceiling(TotalItems / (double)PageSize);
        public bool HasNextPage => TotalPages > Page;

    }
}
