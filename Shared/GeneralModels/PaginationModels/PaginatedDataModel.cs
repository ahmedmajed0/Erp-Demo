namespace Shared.GeneralModels.PaginationModels
{
    public class PaginatedDataModel<T>
    {
        public IEnumerable<T> Items { get; }
        public int TotalRecords { get; }

        //New Added by me
        public int PageNumber { get; }
        public int TotalPages { get; }
        public int PageSize { get; }

        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNexPage => PageNumber < TotalPages ;

        public PaginatedDataModel(IEnumerable<T> items, int totalRecords, int pageNumber, int pageSize)
        {
            Items = items.ToList();
            TotalRecords = totalRecords;
            PageNumber = pageNumber;
            PageSize = pageSize;
            TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
        }
    }
}
