using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using DataAccessSettings;

namespace DVLD.DataAccess
{
    public class ApplicationTypeDataAccess
    {
        public static DataTable GetAll()
        {
            DataTable dt = new DataTable();
            SqlConnection con = new SqlConnection(ConnectionString.ConnectingString);
            string query = "select * from ApplicationTypes";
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
        public static bool Update(int ApplicationTypeID,string ApplicationTypeTitle,decimal ApplicationFees) 
        {
            int RowEfected = 0;
            SqlConnection con = new SqlConnection(ConnectionString.ConnectingString);
            string query = "Update ApplicationTypes set  ApplicationTypeTitle=@ApplicationTypeTitle , ApplicationFees=@ApplicationFees where ApplicationTypeID=@ApplicationTypeID";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            cmd.Parameters.AddWithValue("@ApplicationTypeTitle", ApplicationTypeTitle);
            cmd.Parameters.AddWithValue("@ApplicationFees", ApplicationFees);
            try
            {
                con.Open();
                RowEfected=cmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                
            }
            finally { con.Close(); }

            return RowEfected>0;
        }
        public static bool Find( int ApplicationTypeID,ref string ApplicationTypeTitle, ref decimal ApplicationFees)
        {
            bool IsFound=false;
            SqlConnection con = new SqlConnection(ConnectionString.ConnectingString);
            string Query = "Select * from ApplicationTypes where ApplicationTypeID=@ApplicationTypeID ";
            SqlCommand cmd= new SqlCommand(Query, con);
            cmd.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            try
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
               
                if(reader.Read())
                {
                    IsFound=true;
                    ApplicationTypeTitle = (string)reader["ApplicationTypeTitle"];
                    ApplicationFees = (decimal)reader["ApplicationFees"];
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                IsFound = false;
                Console.WriteLine(ex.Message);
            }
            finally { con.Close(); }
            return IsFound;
        }
        public static int AddNew(string ApplicationTypeTitle,decimal ApplicationFees) 
        {
            int ID = -1;
            SqlConnection con = new SqlConnection(ConnectionString.ConnectingString);
            string query = "insert into ApplicationTypes  (ApplicationTypeTitle,ApplicationFees) values (@ApplicationTypeTitle , @ApplicationFees) where ApplicationTypeID=@ApplicationTypeID   select SCOPE_IDENTITY()";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@ApplicationTypeTitle", ApplicationTypeTitle);
            cmd.Parameters.AddWithValue("@ApplicationFees", ApplicationFees);
            try
            {
                con.Open();
                object result=cmd.ExecuteScalar();
                if(result!=null&&int.TryParse(result.ToString(),out int RowInserted))
                {
                    ID = RowInserted;
                }

            }
            catch (Exception ex)
            {
                
            }
            finally { con.Close(); }

            return ID;
        }

    }
}
