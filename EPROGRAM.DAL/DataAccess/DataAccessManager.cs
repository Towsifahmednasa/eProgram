using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace EPROGRAM.DAL.DataAccess
{
    public class DataAccessManager
    {
        private SqlConnection? sqlConnection = null;
        private SqlCommand? sqlCommand = null;
        private SqlDataReader? sqlDataReader = null;
        private SqlTransaction? sqlTransaction = null;
        private SqlDataAdapter? sqlDataAdapter = null;

        private const int CommandTimeout = 3600000; // 1 hour (in ms)
        private bool isException;
        private bool returnValue = true;

        private string ConnectionString(string database)
        {
            // ⚠️ For now using static SqlUserAccess. Later you can move to appsettings.json.

            return "Data Source=" + SqlUserAccess.DataSource +
                   ";Initial Catalog=" + database +
                   ";Integrated Security=false;User Id=" + SqlUserAccess.UserName +
                   ";Password=" + SqlUserAccess.PassWord + ";" +
                   "TrustServerCertificate=True;";


         //   return "Data Source=" + SqlUserAccess.DataSource +
         //";Initial Catalog=" + database +
         //";Integrated Security=True;" +
         //"TrustServerCertificate=True;";

        }

        public bool SqlConnectionOpen(string database)
        {
            isException = false;
            returnValue = true;

            try
            {
                sqlConnection = new SqlConnection(ConnectionString(database));

                if (sqlConnection.State != ConnectionState.Open)
                {
                    sqlConnection.Open();
                    sqlTransaction = sqlConnection.BeginTransaction();
                }
            }
            catch (SqlException sqlException)
            {
                isException = true;
                throw;
            }
            finally
            {
                if (isException)
                {
                    returnValue = false;
                }
            }

            return returnValue;
        }

        public bool SqlConnectionClose(bool IsRollBack = false)
        {
            isException = false;
            returnValue = true;

            try
            {
                if (sqlConnection != null && sqlConnection.State == ConnectionState.Open)
                {
                    if (sqlTransaction != null)
                    {
                        if (sqlDataReader != null && !sqlDataReader.IsClosed)
                        {
                            sqlDataReader.Close();
                        }

                        if (IsRollBack)
                        {
                            sqlTransaction.Rollback();
                        }
                        else
                        {
                            sqlTransaction.Commit();
                        }

                        sqlTransaction.Dispose();
                        sqlTransaction = null;
                    }

                    if (sqlCommand != null)
                    {
                        sqlCommand.Dispose();
                        sqlCommand = null;
                    }

                    sqlConnection.Close();
                    sqlConnection.Dispose();
                    sqlConnection = null;
                }
            }
            catch (SqlException)
            {
                isException = true;
                throw;
            }
            finally
            {
                if (isException)
                {
                    returnValue = false;
                }
            }

            return returnValue;
        }

        public SqlDataReader? GetSqlDataReader(string StoreProcedure, bool IsBigData = false)
        {
            isException = false;

            try
            {
                sqlCommand = new SqlCommand
                {
                    Connection = sqlConnection!,
                    CommandType = CommandType.StoredProcedure,
                    CommandText = StoreProcedure,
                    Transaction = sqlTransaction
                };

                if (IsBigData)
                {
                    sqlCommand.CommandTimeout = CommandTimeout;
                }

                sqlDataReader = sqlCommand.ExecuteReader();
            }
            catch (SqlException)
            {
                isException = true;
                sqlDataReader = null;
                throw;
            }
            finally
            {
                if (isException)
                {
                    SqlConnectionClose(true);
                }
            }

            return sqlDataReader;
        }

        public SqlDataReader? GetSqlDataReader(string StoreProcedure, List<SqlParameter> SqlParameterList, bool IsBigData = false)
        {
            isException = false;

            try
            {
                sqlCommand = new SqlCommand
                {
                    Connection = sqlConnection!,
                    CommandType = CommandType.StoredProcedure,
                    CommandText = StoreProcedure,
                    Transaction = sqlTransaction
                };

                sqlCommand.Parameters.Clear();
                sqlCommand.Parameters.AddRange(SqlParameterList.ToArray());

                if (IsBigData)
                {
                    sqlCommand.CommandTimeout = CommandTimeout;
                }

                sqlDataReader = sqlCommand.ExecuteReader();
                sqlCommand.Parameters.Clear();
            }
            catch (SqlException)
            {
                isException = true;
                sqlDataReader = null;
                throw;
            }
            finally
            {
                sqlCommand?.Parameters.Clear();
                sqlCommand?.Dispose();
                sqlCommand = null;

                if (isException)
                {
                    SqlConnectionClose(true);
                }
            }

            return sqlDataReader;
        }

        public DataTable? GetDataTable(string StoreProcedure, bool IsBigData = false)
        {
            isException = false;
            var dt = new DataTable();

            try
            {
                var ds = new DataSet();

                sqlCommand = new SqlCommand
                {
                    Connection = sqlConnection!,
                    CommandType = CommandType.StoredProcedure,
                    CommandText = StoreProcedure,
                    Transaction = sqlTransaction
                };

                if (IsBigData)
                {
                    sqlCommand.CommandTimeout = CommandTimeout;
                }

                sqlDataAdapter = new SqlDataAdapter(sqlCommand);
                sqlDataAdapter.Fill(ds);
                dt = ds.Tables[0];
            }
            catch (SqlException)
            {
                isException = true;
                dt = null;
                throw;
            }
            finally
            {
                if (isException)
                {
                    SqlConnectionClose(true);
                }
            }

            return dt;
        }

        public DataTable? GetDataTable2(string StoreProcedure, List<SqlParameter> SqlParameterList, bool IsBigData = false)
        {
            isException = false;
            var dt = new DataTable();

            // normalize null to empty to prevent NullReference on Count/AddRange
            SqlParameterList = SqlParameterList ?? new List<SqlParameter>();

            try
            {
                var ds = new DataSet();

                sqlCommand = new SqlCommand
                {
                    Connection = sqlConnection!,
                    CommandType = CommandType.StoredProcedure,
                    CommandText = StoreProcedure,
                    Transaction = sqlTransaction
                };

                sqlCommand.Parameters.Clear();
                if (SqlParameterList.Count > 0)
                {
                    sqlCommand.Parameters.AddRange(SqlParameterList.ToArray());
                }

                if (IsBigData)
                {
                    sqlCommand.CommandTimeout = CommandTimeout;
                }

                sqlDataAdapter = new SqlDataAdapter(sqlCommand);
                sqlDataAdapter.Fill(ds);
                dt = ds.Tables[0];
            }
            catch (SqlException)
            {
                isException = true;
                dt = null;
                throw;
            }
            finally
            {
                sqlCommand?.Parameters.Clear();
                sqlCommand?.Dispose();
                sqlCommand = null;

                if (isException)
                {
                    SqlConnectionClose(true);
                }
            }

            return dt;
        }

        public DataTable? GetDataTable(string StoreProcedure, List<SqlParameter> SqlParameterList, bool IsBigData = false)
        {
            isException = false;
            var dt = new DataTable();

            try
            {
                var ds = new DataSet();

                sqlCommand = new SqlCommand
                {
                    Connection = sqlConnection!,
                    CommandType = CommandType.StoredProcedure,
                    CommandText = StoreProcedure,
                    Transaction = sqlTransaction
                };

                sqlCommand.Parameters.Clear();
                sqlCommand.Parameters.AddRange(SqlParameterList.ToArray());

                if (IsBigData)
                {
                    sqlCommand.CommandTimeout = CommandTimeout;
                }

                sqlDataAdapter = new SqlDataAdapter(sqlCommand);
                sqlDataAdapter.Fill(ds);
                dt = ds.Tables[0];
            }
            catch (SqlException)
            {
                isException = true;
                dt = null;
                throw;
            }
            finally
            {
                sqlCommand?.Parameters.Clear();
                sqlCommand?.Dispose();
                sqlCommand = null;

                if (isException)
                {
                    SqlConnectionClose(true);
                }
            }

            return dt;
        }

        public DataTable? GetDataTableByQuery(string query, List<SqlParameter> SqlParameterList, bool IsBigData = false)
        {
            isException = false;
            var dt = new DataTable();

            try
            {
                var ds = new DataSet();

                sqlCommand = new SqlCommand
                {
                    Connection = sqlConnection!,
                    CommandType = CommandType.Text,
                    CommandText = query,
                    Transaction = sqlTransaction
                };

                sqlCommand.Parameters.Clear();
                if (SqlParameterList != null && SqlParameterList.Count > 0)
                {
                    sqlCommand.Parameters.AddRange(SqlParameterList.ToArray());
                }

                if (IsBigData)
                {
                    sqlCommand.CommandTimeout = CommandTimeout;
                }

                sqlDataAdapter = new SqlDataAdapter(sqlCommand);
                sqlDataAdapter.Fill(ds);
                dt = ds.Tables[0];
            }
            catch (SqlException)
            {
                isException = true;
                dt = null;
                throw;
            }
            finally
            {
                sqlCommand?.Parameters.Clear();
                sqlCommand?.Dispose();
                sqlCommand = null;

                if (isException)
                {
                    SqlConnectionClose(true);
                }
            }

            return dt;
        }

        public DataSet? GetDataSet(string StoreProcedure, bool IsBigData = false)
        {
            isException = false;
            var ds = new DataSet();

            try
            {
                sqlCommand = new SqlCommand
                {
                    Connection = sqlConnection!,
                    CommandType = CommandType.StoredProcedure,
                    CommandText = StoreProcedure,
                    Transaction = sqlTransaction
                };

                if (IsBigData)
                {
                    sqlCommand.CommandTimeout = CommandTimeout;
                }

                sqlDataAdapter = new SqlDataAdapter(sqlCommand);
                sqlDataAdapter.Fill(ds);
            }
            catch (SqlException)
            {
                isException = true;
                ds = null;
                throw;
            }
            finally
            {
                if (isException)
                {
                    SqlConnectionClose(true);
                }
            }

            return ds;
        }

        public DataSet? GetDataSet(string StoreProcedure, List<SqlParameter> SqlParameterList, bool IsBigData = false)
        {
            isException = false;
            var ds = new DataSet();

            try
            {
                sqlCommand = new SqlCommand
                {
                    Connection = sqlConnection!,
                    CommandType = CommandType.StoredProcedure,
                    CommandText = StoreProcedure,
                    Transaction = sqlTransaction
                };

                sqlCommand.Parameters.Clear();
                sqlCommand.Parameters.AddRange(SqlParameterList.ToArray());

                if (IsBigData)
                {
                    sqlCommand.CommandTimeout = CommandTimeout;
                }

                sqlDataAdapter = new SqlDataAdapter(sqlCommand);
                sqlDataAdapter.Fill(ds);
            }
            catch (SqlException)
            {
                isException = true;
                ds = null;
                throw;
            }
            finally
            {
                sqlCommand?.Parameters.Clear();
                sqlCommand?.Dispose();
                sqlCommand = null;

                if (isException)
                {
                    SqlConnectionClose(true);
                }
            }

            return ds;
        }

        public DataSet? GetDataSetByQuery(string query, List<SqlParameter> SqlParameterList, bool IsBigData = false)
        {
            isException = false;
            var ds = new DataSet();

            try
            {
                sqlCommand = new SqlCommand
                {
                    Connection = sqlConnection!,
                    CommandType = CommandType.Text,
                    CommandText = query,
                    Transaction = sqlTransaction
                };

                sqlCommand.Parameters.Clear();
                if (SqlParameterList != null && SqlParameterList.Count > 0)
                {
                    sqlCommand.Parameters.AddRange(SqlParameterList.ToArray());
                }

                if (IsBigData)
                {
                    sqlCommand.CommandTimeout = CommandTimeout;
                }

                sqlDataAdapter = new SqlDataAdapter(sqlCommand);
                sqlDataAdapter.Fill(ds);
            }
            catch (SqlException)
            {
                isException = true;
                ds = null;
                throw;
            }
            finally
            {
                sqlCommand?.Parameters.Clear();
                sqlCommand?.Dispose();
                sqlCommand = null;

                if (isException)
                {
                    SqlConnectionClose(true);
                }
            }

            return ds;
        }

        private int ExecuteNonQueryData(string StoreProcedure, List<SqlParameter> SqlParameterList, bool IsPrimaryKey = true, bool IsBigData = false)
        {
            isException = false;
            var primaryKey = 0;

            try
            {
                sqlCommand = new SqlCommand
                {
                    Connection = sqlConnection!,
                    CommandType = CommandType.StoredProcedure,
                    CommandText = StoreProcedure,
                    Transaction = sqlTransaction
                };

                sqlCommand.Parameters.Clear();
                sqlCommand.Parameters.AddRange(SqlParameterList.ToArray());

                if (IsBigData)
                {
                    sqlCommand.CommandTimeout = CommandTimeout;
                }

                primaryKey = Convert.ToInt32(sqlCommand.ExecuteScalar());
            }
            catch (SqlException)
            {
                returnValue = false;
                isException = true;
                throw;
            }
            finally
            {
                sqlCommand?.Parameters.Clear();
                sqlCommand?.Dispose();
                sqlCommand = null;

                if (isException)
                {
                    SqlConnectionClose(true);
                }
            }

            return primaryKey;
        }

        public int SaveDataReturnPrimaryKey(string StoreProcedure, List<SqlParameter> SqlParameterList, bool IsBigData = false)
        {
            var primaryKey = 0;

            try
            {
                primaryKey = ExecuteNonQueryData(StoreProcedure, SqlParameterList, true, IsBigData);
            }
            catch (SqlException)
            {
                throw;
            }

            return primaryKey;
        }

        private bool ExecuteNonQueryData(string StoreProcedure, List<SqlParameter> SqlParameterList, bool IsBigData = false)
        {
            isException = false;
            returnValue = true;

            try
            {
                sqlCommand = new SqlCommand
                {
                    Connection = sqlConnection!,
                    CommandType = CommandType.StoredProcedure,
                    CommandText = StoreProcedure,
                    Transaction = sqlTransaction
                };

                sqlCommand.Parameters.Clear();
                sqlCommand.Parameters.AddRange(SqlParameterList.ToArray());

                if (IsBigData)
                {
                    sqlCommand.CommandTimeout = CommandTimeout;
                }

                sqlCommand.ExecuteNonQuery();
            }
            catch (SqlException)
            {
                returnValue = false;
                isException = true;
                throw;
            }
            finally
            {
                sqlCommand?.Parameters.Clear();
                sqlCommand?.Dispose();
                sqlCommand = null;

                if (isException)
                {
                    SqlConnectionClose(true);
                }
            }

            return returnValue;
        }

        public bool SaveData(string StoreProcedure, List<SqlParameter> SqlParameterList, bool IsBigData = false)
        {
            try
            {
                returnValue = ExecuteNonQueryData(StoreProcedure, SqlParameterList, IsBigData);
            }
            catch (SqlException)
            {
                returnValue = false;
                throw;
            }

            return returnValue;
        }

        public bool UpdateData(string StoreProcedure, List<SqlParameter> SqlParameterList, bool IsBigData = false)
        {
            try
            {
                returnValue = ExecuteNonQueryData(StoreProcedure, SqlParameterList, IsBigData);
            }
            catch (SqlException)
            {
                returnValue = false;
                throw;
            }

            return returnValue;
        }

        public bool UpdateDataByQuery(string query, List<SqlParameter> SqlParameterList, bool IsBigData = false)
        {
            isException = false;
            returnValue = true;

            try
            {
                sqlCommand = new SqlCommand
                {
                    Connection = sqlConnection!,
                    CommandType = CommandType.Text,
                    CommandText = query,
                    Transaction = sqlTransaction
                };

                sqlCommand.Parameters.Clear();
                if (SqlParameterList != null && SqlParameterList.Count > 0)
                {
                    sqlCommand.Parameters.AddRange(SqlParameterList.ToArray());
                }

                if (IsBigData)
                {
                    sqlCommand.CommandTimeout = CommandTimeout;
                }

                sqlCommand.ExecuteNonQuery();
            }
            catch (SqlException)
            {
                returnValue = false;
                isException = true;
                throw;
            }
            finally
            {
                sqlCommand?.Parameters.Clear();
                sqlCommand?.Dispose();
                sqlCommand = null;

                if (isException)
                {
                    SqlConnectionClose(true);
                }
            }

            return returnValue;
        }


        public bool DeleteData(string StoreProcedure, List<SqlParameter> SqlParameterList, bool IsBigData = false)
        {
            try
            {
                returnValue = ExecuteNonQueryData(StoreProcedure, SqlParameterList, IsBigData);
            }
            catch (SqlException)
            {
                returnValue = false;
                throw;
            }

            return returnValue;
        }
    }
}
