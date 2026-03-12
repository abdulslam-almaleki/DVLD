using System;
using System.Data;
using System.Data.SqlClient;
using DataAccessSettings;
namespace DetainedLicenses.DataAccess
{
    public static class DetainedLicensesDataAccess
    {
        public static bool GetDetainedLicensesInfoByID(int DetainID, ref int LicenseID, ref object DetainDate, ref object FineFees, ref int CreatedByUserID, ref bool IsReleased, ref object ReleaseDate, ref int ReleasedByUserID, ref int ReleaseApplicationID)
        {
            bool isFound = false;
            using (SqlConnection connection = new SqlConnection(ConnectionString.ConnectingString))
            {
                string query = "SELECT * FROM DetainedLicenses WHERE DetainID = @DetainID";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@DetainID", DetainID);
                try
                {
                    connection.Open(); SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        isFound = true;
                        LicenseID = (int)reader["LicenseID"];
                        DetainDate = (object)reader["DetainDate"];
                        FineFees = (object)reader["FineFees"];
                        CreatedByUserID = (int)reader["CreatedByUserID"];
                        IsReleased = (bool)reader["IsReleased"];
                        ReleaseDate = reader["ReleaseDate"] != DBNull.Value ? (object)reader["ReleaseDate"] : default(object);
                        ReleasedByUserID = reader["ReleasedByUserID"] != DBNull.Value ? (int)reader["ReleasedByUserID"] : default(int);
                        ReleaseApplicationID = reader["ReleaseApplicationID"] != DBNull.Value ? (int)reader["ReleaseApplicationID"] : default(int);
                    }
                    reader.Close();
                }
                catch { isFound = false; }
            }
            return isFound;
        }
        public static bool GetDetainedLicensesInfoByLicenseID(ref int DetainID, int LicenseID, ref object DetainDate, ref object FineFees, ref int CreatedByUserID, ref bool IsReleased, ref object ReleaseDate, ref int ReleasedByUserID, ref int ReleaseApplicationID)
        {
            bool isFound = false;
            using (SqlConnection connection = new SqlConnection(ConnectionString.ConnectingString))
            {
                string query = "select * from DetainedLicenses  where LicenseID=@LicenseID order by DetainDate desc";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@LicenseID", LicenseID);
                try
                {
                    connection.Open(); SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        isFound = true;
                        DetainID = (int)reader["DetainID"];
                        DetainDate = (object)reader["DetainDate"];
                        FineFees = (object)reader["FineFees"];
                        CreatedByUserID = (int)reader["CreatedByUserID"];
                        IsReleased = (bool)reader["IsReleased"];
                        ReleaseDate = reader["ReleaseDate"] != DBNull.Value ? (object)reader["ReleaseDate"] : default(object);
                        ReleasedByUserID = reader["ReleasedByUserID"] != DBNull.Value ? (int)reader["ReleasedByUserID"] : default(int);
                        ReleaseApplicationID = reader["ReleaseApplicationID"] != DBNull.Value ? (int)reader["ReleaseApplicationID"] : default(int);
                    }
                    reader.Close();
                }
                catch { isFound = false; }
            }
            return isFound;
        }

        public static DataTable GetAll()
        {

            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(ConnectionString.ConnectingString))
            {
                SqlCommand cmd = new SqlCommand(@"select * from DetainedLicenses_View Order by IsReleased", conn);
                try
                {
                    conn.Open(); SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                        dt.Load(reader);
                    reader.Close();
                }
                catch { }
            }
            return dt;
        }
        public static int AddNew(int LicenseID, object DetainDate, object FineFees, int CreatedByUserID, bool IsReleased, object ReleaseDate, int ReleasedByUserID, int ReleaseApplicationID)
        {
            int ID = -1;
            using (SqlConnection conn = new SqlConnection(ConnectionString.ConnectingString))
            {
                string q = @"INSERT INTO DetainedLicenses (LicenseID,DetainDate,FineFees,CreatedByUserID,IsReleased,ReleaseDate,ReleasedByUserID,ReleaseApplicationID) VALUES (@LicenseID,@DetainDate,@FineFees,@CreatedByUserID,@IsReleased,@ReleaseDate,@ReleasedByUserID,@ReleaseApplicationID); SELECT SCOPE_IDENTITY();";
                SqlCommand cmd = new SqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@LicenseID", (object)LicenseID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DetainDate", (object)DetainDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FineFees", (object)FineFees ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedByUserID", (object)CreatedByUserID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsReleased", (object)IsReleased ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ReleaseDate", (object)ReleaseDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ReleasedByUserID",
                    ReleasedByUserID == -1 ? DBNull.Value : (object)ReleasedByUserID);
                cmd.Parameters.AddWithValue("@ReleaseApplicationID",
                    ReleaseApplicationID == -1 ? DBNull.Value : (object)ReleaseApplicationID);
                try
                {
                    conn.Open(); object res = cmd.ExecuteScalar();

                    if (res != null && int.TryParse(res.ToString(), out int insID))
                        ID = insID;
                }
                catch
                {
                }
                finally { conn.Close(); }
            }
            return ID;
        }

        public static bool Update(int DetainID, int LicenseID, object DetainDate, object FineFees, int CreatedByUserID, bool IsReleased, object ReleaseDate, int ReleasedByUserID, int ReleaseApplicationID)
        {
            int rows = 0;
            using (SqlConnection conn = new SqlConnection(ConnectionString.ConnectingString))
            {
                string q = "UPDATE DetainedLicenses SET LicenseID=@LicenseID,DetainDate=@DetainDate,FineFees=@FineFees,CreatedByUserID=@CreatedByUserID,IsReleased=@IsReleased,ReleaseDate=@ReleaseDate,ReleasedByUserID=@ReleasedByUserID,ReleaseApplicationID=@ReleaseApplicationID WHERE DetainID=@DetainID";
                SqlCommand cmd = new SqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@DetainID", (object)DetainID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LicenseID", (object)LicenseID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DetainDate", (object)DetainDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FineFees", (object)FineFees ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedByUserID", (object)CreatedByUserID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsReleased", (object)IsReleased ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ReleaseDate", (object)ReleaseDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ReleasedByUserID", (object)ReleasedByUserID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ReleaseApplicationID", (object)ReleaseApplicationID ?? DBNull.Value);
                try { conn.Open(); rows = cmd.ExecuteNonQuery(); } catch { return false; }
            }
            return rows > 0;
        }


        public static bool Delete(int DetainID) { int rows = 0; using (SqlConnection conn = new SqlConnection(ConnectionString.ConnectingString)) { SqlCommand cmd = new SqlCommand("DELETE FROM DetainedLicenses WHERE DetainID=@DetainID", conn); cmd.Parameters.AddWithValue("@DetainID", DetainID); try { conn.Open(); rows = cmd.ExecuteNonQuery(); } catch { } } return rows > 0; }
        public static bool ReleaseLicense(int DetainID, DateTime ReleaseDate, int ReleasedByUserID, int ReleaseApplicationID)
        {
            bool isFound = false;
            using (SqlConnection connection = new SqlConnection(ConnectionString.ConnectingString))
            {
                string query = @"update DetainedLicenses set 
                                       IsReleased=1,
                                       ReleaseDate=@ReleaseDate ,
                                       ReleasedByUserID=@ReleasedByUserID ,
                                       ReleaseApplicationID=@ReleaseApplicationID
                                       where DetainID=@DetainID";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@DetainID", DetainID);
                command.Parameters.AddWithValue("@ReleaseDate", ReleaseDate);
                command.Parameters.AddWithValue("@ReleasedByUserID", ReleasedByUserID);
                command.Parameters.AddWithValue("@ReleaseApplicationID", ReleaseApplicationID);
                try
                {
                    connection.Open();

                    isFound = command.ExecuteNonQuery() > 0;

                    connection.Close();

                }
                catch { isFound = false; }
            }
            return isFound;

        }
        public static bool IsLicenseDetained(int LicenseID)
        {
            bool IsDetained = false;

            SqlConnection connection = new SqlConnection(ConnectionString.ConnectingString);

            string query = @"select IsDetained=1 
                            from detainedLicenses 
                            where 
                            LicenseID=@LicenseID 
                            and IsReleased=0;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseID", LicenseID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null)
                {
                    IsDetained = Convert.ToBoolean(result);
                }
            }

            catch (Exception ex)
            {

            }

            finally
            {
                connection.Close();
            }


            return IsDetained;
            ;

        }
        public static bool DetainedLicenseByLicenseID(int LicenseID)
        {
            bool isFound = false;
            using (SqlConnection connection = new SqlConnection(ConnectionString.ConnectingString))
            {
                string query = "SELECT * FROM DetainedLicenses WHERE LicenseID = @LicenseID and IsReleased=0";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@LicenseID", LicenseID);
                try
                {
                    connection.Open();

                    isFound = command.ExecuteNonQuery() > 0;

                    connection.Close();

                }
                catch { isFound = false; }
            }
            return isFound;

        }
    }
}
