using Core.Auth.Application.Interfaces.Base;

namespace Core.Auth.Application.DTOs.Base
{
    public abstract class RequestBase<T> : IRequestBase
    {
        public T? Request { get; set; }
        public Guid? IdTraking { get; set; }
        public InfoSessionDto? InfoSession { get; set; }
        public PaginationQuery? Pagination { get; set; }
    }


    public class PaginationQuery
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
