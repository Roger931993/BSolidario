using Core.Auth.Domain.Common.Dapper;

namespace Core.Auth.Domain.Interfaces.Dapper
{
    public interface IUnitOfWork
  {
    IRepositoryCommand<TDomainEntity> RepositoryCommand<TDomainEntity>() where TDomainEntity : Entity;


    IRepositoryProcedures<TDomainEntity> RepositoryProcedure<TDomainEntity>() where TDomainEntity : EntitySp;
    void CommitTransaction();
    void RollBackTransaction();

    void BeginTransaccion();
  }
}
