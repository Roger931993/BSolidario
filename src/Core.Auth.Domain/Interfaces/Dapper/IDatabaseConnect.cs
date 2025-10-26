using System.Data;

namespace Core.Auth.Domain.Interfaces.Dapper
{
  public interface IDatabaseConnect
  {
    IDbConnection GetConnection(string coonectionName);
  }
}
