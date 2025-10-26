using Core.Auth.Domain.Common.Dapper;
using Dapper;

namespace Core.Auth.Domain.Interfaces.Dapper
{
    public interface IResponseGridReaderSpExecution<TDomainResponse> where TDomainResponse : EntitySp
  {
    TDomainResponse EntityDomainResponse { get; }
    SqlMapper.GridReader GridReaderResult { get; }
    void SetGridReader(SqlMapper.GridReader dataset);
    void SetEntity(TDomainResponse entity);
  }
}
