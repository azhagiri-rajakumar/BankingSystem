using BankingSystem.Application.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;

namespace BankingSystem.Infrastructure.DbSession
{
    public class DbSession(string connectionString) : IUnitOfWork, IAsyncDisposable
    {
        private readonly SqlConnection _conn = new(connectionString);
        private SqlTransaction? _tx;

        private async Task<SqlConnection> GetConnection()
        {
            if (_conn.State != ConnectionState.Open)
                await _conn.OpenAsync();
            return _conn;
        }

        #region Asynchronous Programming

        protected static SqlParameter GetParameter(string parameter, object value)
        {
            SqlParameter parameterObject = new(parameter, value ?? DBNull.Value)
            {
                Direction = ParameterDirection.Input
            };
            return parameterObject;
        }

        protected static DbCommand GetCommand(DbConnection connection, string commandText, CommandType commandType)
        {
            using SqlCommand command = new(commandText, connection as SqlConnection);
            command.CommandTimeout = 30;
            command.CommandType = commandType;
            return command;
        }

        protected static SqlParameter GetParameterOut(string parameter, SqlDbType type, object? value = null, ParameterDirection parameterDirection = ParameterDirection.InputOutput)
        {
            SqlParameter parameterObject = new(parameter, type);

            if (type == SqlDbType.NVarChar || type == SqlDbType.VarChar || type == SqlDbType.NText || type == SqlDbType.Text)
            {
                parameterObject.Size = -1;
            }

            parameterObject.Direction = parameterDirection;

            if (value != null)
            {
                parameterObject.Value = value;
            }
            else
            {
                parameterObject.Value = DBNull.Value;
            }

            return parameterObject;
        }

        public async Task<DbDataReader> GetDataReaderAsync(string procedureName, List<DbParameter> parameters, CommandType commandType = CommandType.StoredProcedure)
        {
            using var connection = await GetConnection();

            try
            {
                _tx = (SqlTransaction?)await connection.BeginTransactionAsync();
                DbCommand cmd = GetCommand(connection, procedureName, commandType);

                if (parameters != null && parameters.Count > 0)
                {
                    cmd.Parameters.AddRange(parameters.ToArray());
                }

                var ds = await cmd.ExecuteReaderAsync(CommandBehavior.CloseConnection);

                await _tx!.CommitAsync();

                return ds;
            }
            catch (Exception)
            {
                await _tx!.RollbackAsync();
                throw;
            }
        }

        public async Task<int> ExecuteNonQueryAsync(string procedureName, List<DbParameter> parameters, CommandType commandType = CommandType.StoredProcedure)
        {
            int returnValue = -1;

            try
            {
                using var connection = await GetConnection();
                _tx = (SqlTransaction?)await connection.BeginTransactionAsync();

                if (_tx != null)
                {
                    DbCommand cmd = GetCommand(connection, procedureName, commandType);

                    if (parameters != null && parameters.Count > 0)
                    {
                        cmd.Parameters.AddRange(parameters.ToArray());
                    }

                    returnValue = await cmd.ExecuteNonQueryAsync();

                    await _tx.CommitAsync();
                }
            }
            catch (Exception)
            {
                await _tx!.RollbackAsync();
                throw;
            }

            return returnValue;
        }

        public async ValueTask DisposeAsync()
        {
            if (_tx is not null) await _tx.DisposeAsync();   // implicit rollback
            await _conn.DisposeAsync();
        }

        #endregion
    }
}
