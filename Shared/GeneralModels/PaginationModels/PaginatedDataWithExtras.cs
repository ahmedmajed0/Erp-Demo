using System.Collections.Generic;

namespace Shared.GeneralModels.PaginationModels
{
    public class PaginatedDataWithExtras<T, TExtras> : PaginatedDataModel<T>
    {
        public TExtras Extras { get; }

        public PaginatedDataWithExtras(
            IEnumerable<T> items,
            int totalRecords,
            int pageNumber,
            int pageSize,
            TExtras extras)
            : base(items, totalRecords, pageNumber, pageSize)
        {
            Extras = extras;
        }
    }
}
