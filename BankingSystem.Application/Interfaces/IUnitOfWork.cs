using System.Data;
using System.Data.Common;

namespace BankingSystem.Application.Interfaces
{
    public interface IUnitOfWork
    {
        Task<DbDataReader> GetDataReaderAsync(string procedureName, List<DbParameter> parameters, CommandType commandType = CommandType.StoredProcedure);
        Task<int> ExecuteNonQueryAsync(string procedureName, List<DbParameter> parameters, CommandType commandType = CommandType.StoredProcedure);
    }
}
