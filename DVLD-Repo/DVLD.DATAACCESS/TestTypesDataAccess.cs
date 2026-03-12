using DataAccessSettings;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD.DataAccess
{
    public class TestTypesDataAccess
    {
        public static DataTable GetAll()
        {
            DataTable dt = new DataTable();
            SqlConnection con = new SqlConnection(ConnectionString.ConnectingString);
            string query = "select * from TestTypes";
            SqlCommand cmd = new SqlCommand(query, con);
            try
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }

            }
            catch (Exception ex)
            {
                return null;
            }
            finally { con.Close(); }

            return dt;
        }
        public static bool Update(int TestTypeID, string TestTypeTitle, string TestTypeDescription, decimal TestTypeFees)
        {
            int RowEfected = 0;
            SqlConnection con = new SqlConnection(ConnectionString.ConnectingString);
            string query = "Update TestTypes set  TestTypeTitle=@TestTypeTitle , TestTypeFees=@TestTypeFees,TestTypeDescription=@TestTypeDescription where TestTypeID=@TestTypeID";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            cmd.Parameters.AddWithValue("@TestTypeTitle", TestTypeTitle);
            cmd.Parameters.AddWithValue("@TestTypeFees", TestTypeFees);
            cmd.Parameters.AddWithValue("@TestTypeDescription", TestTypeDescription);
            try
            {
                con.Open();
                RowEfected = cmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {

            }
            finally { con.Close(); }

            return RowEfected > 0;
        }
        public static bool Find(int TestTypeID, ref string TestTypeTitle, ref string TestTypeDescription, ref decimal TestTypeFees)
        {
            bool IsFound = false;
            SqlConnection con = new SqlConnection(ConnectionString.ConnectingString);
            string Query = "Select * from TestTypes where TestTypeID=@TestTypeID ";
            SqlCommand cmd = new SqlCommand(Query, con);
            cmd.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            try
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    TestTypeTitle = (string)reader["TestTypeTitle"];
                    TestTypeDescription = (string)reader["TestTypeDescription"];
                    TestTypeFees = (decimal)reader["TestTypeFees"];
                }

            }
            catch (Exception ex)
            {
                IsFound = false;
            }
            finally { con.Close(); }
            return IsFound;
        }
        public static int AddNew(string TestTypeTitle,string  TestTypeDescription, decimal TestTypeFees)
        {
            int ID = -1;
            SqlConnection con = new SqlConnection(ConnectionString.ConnectingString);
            string query = "insert into TestTypes  (TestTypeTitle,TestTypeFees,TestTypeDescription) values (@TestTypeTitle , @TestTypeFees,@TestTypeDescription) where TestTypeID=@TestTypeID   select SCOPE_IDENTITY()";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@TestTypeTitle", TestTypeTitle);
            cmd.Parameters.AddWithValue("@TestTypeFees", TestTypeFees);
            cmd.Parameters.AddWithValue("@TestTypeDescription", TestTypeDescription);
            try
            {
                con.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int RowInserted))
                {
                    ID = RowInserted;
                }

            }
            catch (Exception ex)
            {
                
            }
            finally { con.Close(); }

            return ID ;
        }

    }
}
