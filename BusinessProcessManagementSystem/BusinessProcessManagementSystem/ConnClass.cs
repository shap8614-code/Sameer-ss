using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace BusinessProcessManagementSystem
{
     class ConnClass
    {
       static SqlConnection con = new SqlConnection();

        public static SqlConnection FunConnect()
        {
             con = new SqlConnection(@"Server =RASHAD-PC\SQLEXPRESS; Database =dbBPMS; Integrated Security = true");
            return con; 
        }

        public static void OpenConnection()
        {
            if (con.State == System.Data.ConnectionState.Closed)
                con.Open();

        }
        public static void CloseConnection()
        {
            if (con.State == System.Data.ConnectionState.Open)
                con.Close();

        }

        #region Data Access Motheds
        public static DataTable GetDataTable(string storedProcedurName, SqlParameter[] parametr)
        {
            DataTable dataTable = new DataTable();
            SqlCommand cmd = new SqlCommand(storedProcedurName,FunConnect());
            cmd.CommandType = CommandType.StoredProcedure;
            if(parametr != null)
            {
                cmd.Parameters.AddRange(parametr);
            }
            SqlDataAdapter da=new SqlDataAdapter(cmd);
            da.Fill(dataTable);
            da.Dispose();
            return dataTable;
        }

        public static void ExecutSqlCommand(string storedProcedurName, SqlParameter[] parametr)
        {
            SqlCommand cmd = new SqlCommand(storedProcedurName, FunConnect());
            cmd.CommandType=CommandType.StoredProcedure;
            if(parametr != null)
            {
                cmd.Parameters.AddRange(parametr);

            }

            OpenConnection();
            cmd.ExecuteNonQuery();
            CloseConnection();
        }
        //لعملية حفظ وتعديل سجل داخل قاعدة البيانات
        public static void RowInsert(DataTable table,SqlDataAdapter dadapter)
        {
            SqlCommandBuilder save = new SqlCommandBuilder(dadapter);
            dadapter.Update(table);
            table.AcceptChanges();
            table.Dispose();
            dadapter.Dispose();
        }
        #endregion
    }
}
