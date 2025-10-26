using Core.Auth.Domain.Common.Dapper;

namespace Core.Auth.Domain.Interfaces.Dapper
{
    public interface IRepositoryExecute<TDomainEntity> where TDomainEntity : EntityExecuteText
  {
    Task<int> ExecuteQueryIntReturn(TDomainEntity entity, int? commandTimeout = null, object param = null);
  }
}
