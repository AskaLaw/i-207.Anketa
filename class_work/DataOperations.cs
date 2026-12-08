using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace class_work
{
    internal class DataOperations
    {
        private static readonly SqlConnection sqlConnection = new SqlConnection("Provider = SQLOLEDB.1; Integrated Security = SSPI; Persist Security Info=False;Initial Catalog = Student_Bebe; Data Source = KLABSQLW19S1,49172");
        SqlConnection _con = sqlConnection;
        SqlDataAdapter _adapter;
        DataTable _dt = new DataTable();

        private void GenerationCommand(string SelectCommand)
        {
            _adapter = new SqlDataAdapter(SelectCommand, _con);
            _con.Open();
            SqlCommandBuilder _cmdBuild = new SqlCommandBuilder(_adapter);
            _adapter.DeleteCommand = _cmdBuild.GetDeleteCommand();
            _adapter.InsertCommand = _cmdBuild.GetInsertCommand();
            _adapter.UpdateCommand = _cmdBuild.GetUpdateCommand();
        }

        public DataTable GetData(string SelectCommand)
        {
            GenerationCommand (SelectCommand);
            _dt = new DataTable();
            _adapter.Fill(_dt);
            return _dt;
        }

        internal void SavaAll()
        {
            throw new NotImplementedException();
        }
    }
}
