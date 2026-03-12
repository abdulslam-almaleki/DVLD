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
    public class LicenseClassDataAccess
    {
        public static DataTable GetAll()
        {
            DataTable dt = new DataTable();
            SqlConnection con = new SqlConnection(ConnectionString.ConnectingString);
            string query = @"select * From LicenseClasses";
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

            }
            finally { con.Close(); }
            return dt;
        }
        public static bool Delete(int LicenseClassID)
        {
            int RowAffected = -1;
            SqlConnection con = new SqlConnection(ConnectionString.ConnectingString);
            string query = "Delete LicenseClasses Where LicenseClassID=@LicenseClassID select SCOPE_IDENTITY()";
            SqlCommand cmd = new SqlCommand(query, con);
            try
            {
                con.Open();
                RowAffected = cmd.ExecuteNonQuery();
                return RowAffected > 0;


            }
            catch (Exception ex)
            {

            }
            finally { con.Close(); }
            return RowAffected != -1;
        }
        public static int AddNew(string ClassName, string ClassDescription, int MinimumAllowedAge, int DefaultValidityLength, decimal ClassFees)
        {
            int RowAffected = -1;
            SqlConnection con = new SqlConnection(ConnectionString.ConnectingString);
            string query = @"INSERT INTO LicenseClasses 
                    (ClassName, ClassDescription, MinimumAllowedAge, DefaultValidityLength, 
                     ClassFees) 
                    VALUES 
                    (@ClassName, @ClassDescription, @MinimumAllowedAge, @DefaultValidityLength, 
                     @ClassFees);
                    SELECT SCOPE_IDENTITY();";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@ClassName", ClassName);
            cmd.Parameters.AddWithValue("@ClassDescription", ClassDescription);
            cmd.Parameters.AddWithValue("@MinimumAllowedAge", MinimumAllowedAge);
            cmd.Parameters.AddWithValue("@DefaultValidityLength", DefaultValidityLength);
            cmd.Parameters.AddWithValue("@ClassFees", ClassFees);
            try
            {
                con.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int RowInserted))
                {
                    RowAffected = RowInserted;
                }


            }
            catch (Exception ex)
            {

            }
            finally { con.Close(); }
            return RowAffected;
        }
        public static bool Update(int LicenseClassID,string ClassName, string ClassDescription, int MinimumAllowedAge, int DefaultValidityLength, decimal ClassFees)
        {
            int NewID = -1;
            SqlConnection con = new SqlConnection(ConnectionString.ConnectingString);

            string query = @"UPDATE LicenseClasses 
                    SET
                       ClassName = @ClassName,
                       ClassDescription= @ClassDescription,
                       MinimumAllowedAge = @MinimumAllowedAge,
                       DefaultValidityLength= @DefaultValidityLength,
                       ClassFees= @ClassFees
                    WHERE LicenseClassID = @LicenseClassID";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            cmd.Parameters.AddWithValue("@ClassName", ClassName);
            cmd.Parameters.AddWithValue("@ClassDescription", ClassDescription);
            cmd.Parameters.AddWithValue("@MinimumAllowedAge", MinimumAllowedAge);
            cmd.Parameters.AddWithValue("@DefaultValidityLength", DefaultValidityLength);
            cmd.Parameters.AddWithValue("@ClassFees", ClassFees);

            try
            {
                con.Open();
                NewID = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {

            }
            finally { con.Close(); }

            return NewID > 0;
        }
        public static bool FindByLicenseClassID(int LicenseClassID, ref string ClassName, ref string ClassDescription,
                                 ref byte MinimumAllowedAge, ref byte DefaultValidityLength, ref decimal ClassFees)
        {
            bool isFound = false;
            SqlConnection con = new SqlConnection(ConnectionString.ConnectingString);
            string query = "SELECT * FROM LicenseClasses WHERE LicenseClassID = @LicenseClassID";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            try
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    LicenseClassID = (int)reader["LicenseClassID"];
                    ClassName = (string)reader["ClassName"];
                    ClassDescription = (string)reader["ClassDescription"];
                    MinimumAllowedAge = (byte)reader["MinimumAllowedAge"];
                    DefaultValidityLength = (byte)reader["DefaultValidityLength"];
                    ClassFees = (decimal)reader["ClassFees"];
                    isFound = true;
                }


            }
            catch (Exception ex)
            {
            }
            finally { con.Close(); }


            return isFound;
        }
        public static bool FindByLicenseClassName(ref int LicenseClassID,  string ClassName, ref string ClassDescription,
                                  ref byte MinimumAllowedAge, ref byte DefaultValidityLength, ref decimal ClassFees)
        {
            bool isFound = false;
            SqlConnection con = new SqlConnection(ConnectionString.ConnectingString);
            string query = "SELECT * FROM LicenseClasses WHERE ClassName = @ClassName";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            try
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    LicenseClassID = (int)reader["LicenseClassID"];
                    ClassDescription = (string)reader["ClassDescription"];
                    MinimumAllowedAge = (byte)reader["MinimumAllowedAge"];
                    DefaultValidityLength = (byte)reader["DefaultValidityLength"];
                    ClassFees = (decimal)reader["ClassFees"];
                    isFound = true;
                }


            }
            catch (Exception ex)
            {
            }
            finally { con.Close(); }


            return isFound;
        }
        public static bool IsLicenseCLassExists(int LicenseClassID)
        {
            bool isFound = false;
            SqlConnection con = new SqlConnection(ConnectionString.ConnectingString);
            string query = "Select Found=1 from LicenseClasses Where LicenseClassID=@LicenseClassID";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            try
            {
                con.Open();
                SqlDataReader r = cmd.ExecuteReader();
                isFound = r.HasRows;



            }
            catch (Exception ex)
            {

            }
            finally { con.Close(); }


            return isFound;
        }
    }
}
