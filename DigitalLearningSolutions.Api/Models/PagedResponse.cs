namespace DigitalLearningSolutions.Api.Models
{
    using System.Collections.Generic;

    /// <summary>A page of records with paging metadata.</summary>
    /// <typeparam name="T">The type of record in the page.</typeparam>
    public class PagedResponse<T>
    {
        /// <summary>The records on the requested page.</summary>
        public IEnumerable<T> Items { get; set; } = new List<T>();

        /// <summary>The total number of records matching the search and filters, before paging.</summary>
        public int TotalRecords { get; set; }

        /// <summary>The 1-based number of the page returned.</summary>
        public int PageNumber { get; set; }

        /// <summary>The maximum number of records requested for each page.</summary>
        public int PageSize { get; set; }
    }
}
