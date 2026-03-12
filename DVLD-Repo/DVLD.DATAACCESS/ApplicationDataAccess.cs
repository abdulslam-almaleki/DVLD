using DataAccessSettings;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace DVLD.DataAccess
{
    public class ApplicationDataAccess
    {
        public static DataTable GetAll()
        {
            DataTable dt = new DataTable();
            SqlConnection con = new SqlConnection(ConnectionString.ConnectingString);
            string query = @"select A.ApplicationID,P.FirstName+' '+P.LastName as FullName,
                             A.ApplicationDate,T.ApplicationTypeTitle,
                             case when A.ApplicationStatus=1 then 'New' when A.ApplicationStatus=2 then 'Cancelled' else 'Completed'end ,
                             A.LastStatusDate,A.PaidFees,U.UserName 
                             from Applications A
                             join ApplicationTypes T on A.ApplicationTypeID=T.ApplicationTypeID 
                             join People P On A.ApplicantPersonID=P.PersonID 
                             join Users U on A.CreatedByUserID=U.UserID";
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
        public static bool Delete(int ApplicationID)
        {
            int RowAffected = -1;
            SqlConnection con = new SqlConnection(ConnectionString.ConnectingString);
            string query = "Delete Applications Where ApplicationID=@ApplicationID select SCOPE_IDENTITY()";
            SqlCommand cmd = new SqlCommand(query, con);
            try
            {
                con.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int ID))
                {
                    RowAffected = ID;
                }


            }
            catch (Exception ex)
            {

            }
            finally { con.Close(); }
            return RowAffected != -1;
        }
        public static int AddNew(int ApplicantPersonID, DateTime ApplicationDate, int ApplicationTypeID, int ApplicationStatus, DateTime LastStatusDate, decimal PaidFees, int CreatedByUserID)
        {
            int RowAffected = -1;
            SqlConnection con = new SqlConnection(ConnectionString.ConnectingString);
            string query = @"INSERT INTO Applications 
                    (ApplicantPersonID, ApplicationDate, ApplicationTypeID, ApplicationStatus, 
                     LastStatusDate, PaidFees, CreatedByUserID) 
                    VALUES 
                    (@ApplicantPersonID, @ApplicationDate, @ApplicationTypeID, @ApplicationStatus, 
                     @LastStatusDate, @PaidFees, @CreatedByUserID);
                    SELECT SCOPE_IDENTITY();";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);
            cmd.Parameters.AddWithValue("@ApplicationDate", ApplicationDate);
            cmd.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            cmd.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);
            cmd.Parameters.AddWithValue("@LastStatusDate", LastStatusDate);
            cmd.Parameters.AddWithValue("@PaidFees", PaidFees);
            cmd.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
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
        public static bool Update(int ApplicationID, int ApplicantPersonID, DateTime ApplicationDate,
                                 int ApplicationTypeID, int ApplicationStatus, DateTime LastStatusDate,
                                 decimal PaidFees, int CreatedByUserID)
        {
            int NewID = -1;
            SqlConnection con = new SqlConnection(ConnectionString.ConnectingString);

            string query = @"UPDATE Applications 
                    SET ApplicantPersonID = @ApplicantPersonID,
                        ApplicationDate = @ApplicationDate,
                        ApplicationTypeID = @ApplicationTypeID,
                        ApplicationStatus = @ApplicationStatus,
                        LastStatusDate = @LastStatusDate,
                        PaidFees = @PaidFees,
                        CreatedByUserID = @CreatedByUserID
                    WHERE ApplicationID = @ApplicationID";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            cmd.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);
            cmd.Parameters.AddWithValue("@ApplicationDate", ApplicationDate);
            cmd.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            cmd.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);
            cmd.Parameters.AddWithValue("@LastStatusDate", LastStatusDate);
            cmd.Parameters.AddWithValue("@PaidFees", PaidFees);
            cmd.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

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
        public static bool IsApplicationExists(int ApplicationID)
        {
            bool isFound = false;
            SqlConnection con = new SqlConnection(ConnectionString.ConnectingString);
            string query = "Select Found=1 from Applications Where ApplicationID=@ApplicationID";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@ApplicationID", ApplicationID);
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
        public static bool GetApplicationInfoByID(int ApplicationID, ref int ApplicantPersonID, ref DateTime ApplicationDate,
                                 ref int ApplicationTypeID, ref int ApplicationStatus, ref DateTime LastStatusDate, ref
                                 decimal PaidFees, ref int CreatedByUserID)
        {
            bool isFound = false;
            SqlConnection con = new SqlConnection(ConnectionString.ConnectingString);
            string query = "Select * from Applications Where ApplicationID=@ApplicationID";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            try
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    ApplicantPersonID = (int)reader["ApplicantPersonID"];
                    ApplicationDate = (DateTime)reader["ApplicationDate"];
                    ApplicationTypeID = (int)reader["ApplicationTypeID"];
                    ApplicationStatus = (byte)reader["ApplicationStatus"];
                    LastStatusDate = (DateTime)reader["LastStatusDate"];
                    PaidFees = (Decimal)reader["PaidFees"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    isFound = true;
                }


            }
            catch (Exception ex)
            {

            }
            finally { con.Close(); }


            return isFound;
        }
        public static bool FindByApplicantIDWithStatus(ref int ApplicationID, int ApplicantPersonID, ref DateTime ApplicationDate,
                                 ref int ApplicationTypeID, int ApplicationStatus, ref DateTime LastStatusDate, ref
                                 decimal PaidFees, ref int CreatedByUserID)
        {
            bool isFound = false;
            SqlConnection con = new SqlConnection(ConnectionString.ConnectingString);
            string query = "Select * from Applications Where ApplicantPersonID=@ApplicantPersonID and ApplicationStatus=@ApplicationStatus";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);
            cmd.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);
            try
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    ApplicantPersonID = (int)reader["ApplicantPersonID"];
                    ApplicationDate = (DateTime)reader["ApplicationDate"];
                    ApplicationTypeID = (int)reader["ApplicationTypeID"];
                    LastStatusDate = (DateTime)reader["LastStatusDate"];
                    PaidFees = (Decimal)reader["PaidFees"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    isFound = true;
                }


            }
            catch (Exception ex)
            {

            }
            finally { con.Close(); }


            return isFound;
        }
        public static bool FindByApplicantPersonID(ref int ApplicationID, int ApplicantPersonID, ref DateTime ApplicationDate,
                                ref int ApplicationTypeID, ref int ApplicationStatus, ref DateTime LastStatusDate, ref
                                decimal PaidFees, ref int CreatedByUserID)
        {
            bool isFound = false;
            SqlConnection con = new SqlConnection(ConnectionString.ConnectingString);
            string query = "select * from Applications where ApplicantPersonID=@ApplicantPersonID";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);
            try
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    ApplicationID = (int)reader["ApplicationID"];
                    ApplicationDate = (DateTime)reader["ApplicationDate"];
                    ApplicationTypeID = (int)reader["ApplicationTypeID"];
                    ApplicationStatus = (byte)reader["ApplicationStatus"];
                    LastStatusDate = (DateTime)reader["LastStatusDate"];
                    PaidFees = (Decimal)reader["PaidFees"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    isFound = true;
                }


            }
            catch (Exception ex)
            {

            }
            finally { con.Close(); }


            return isFound;
        }
        public static bool DosePersonHaveActiveApplication(int ApplicantPersonID, int ApplicationTypeID)
        {
            bool isFound = false;
            SqlConnection con = new SqlConnection(ConnectionString.ConnectingString);
            string query = "select * from Applications where ApplicantPersonID=@ApplicantPersonID and ApplicationTypeID=@ApplicationTypeID and ApplicationStatus=1";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);
            cmd.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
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
        public static bool DosePersonHaveActiveApplicationWithLicenseClass(int ApplicantPersonID, int LicenseClass)
        {
            bool isFound = false;
            SqlConnection con = new SqlConnection(ConnectionString.ConnectingString);

            string query = @"SELECT * FROM Licenses L 
                     JOIN Applications A ON L.ApplicationID = A.ApplicationID 
                     WHERE L.LicenseClass = @LicenseClass 
                     AND A.ApplicantPersonID = @ApplicantPersonID 
                     AND L.IsActive = 1 
                     AND A.ApplicationTypeID = 1";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);
            cmd.Parameters.AddWithValue("@LicenseClass", LicenseClass);

            try
            {
                con.Open();
                SqlDataReader r = cmd.ExecuteReader();
                isFound = r.HasRows;
            }
            catch (Exception ex)
            {
            }
            finally
            {
                con.Close();
            }

            return isFound;
        }
        public static int GetActiveApplicationID(int ApplicantPersonID, int ApplicationTypeID)
        {
            int ActiveApplicationID = -1;
            SqlConnection con = new SqlConnection(ConnectionString.ConnectingString);
            string query = "select * from Applications where ApplicantPersonID=@ApplicantPersonID and ApplicationTypeID=@ApplicationTypeID and ApplicationStatus=1";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);
            cmd.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            try
            {
                con.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int ID))
                {
                    ActiveApplicationID = ID;

                }



            }
            catch (Exception ex)
            {

            }
            finally { con.Close(); }


            return ActiveApplicationID;
        }

        public static bool UpdateStatus(int ApplicationID, int status)
        {
            int rowsAffected = 0;

            using (SqlConnection con = new SqlConnection(ConnectionString.ConnectingString))
            using (SqlCommand cmd = new SqlCommand("UPDATE Applications SET ApplicationStatus = @Status WHERE ApplicationID = @ApplicationID", con))
            {
                cmd.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                cmd.Parameters.AddWithValue("@Status", status);

                try
                {
                    con.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {

                }
            }

            return rowsAffected > 0;
        }
        public static int GetActiveApplicationIDForLicenseClass(int ApplicantPersonID, int ApplicationTypeID, int LicenseClassID)
        {
            int ActiveApplicationID = -1;
            SqlConnection con = new SqlConnection(ConnectionString.ConnectingString);
            string query = "select ActiveApplicationID=A.ApplicationID from Applications A join LocalDrivingLicenseApplications L on A.ApplicationID=L.ApplicationID where ApplicantPersonID=@ApplicantPersonID and ApplicationTypeID=@ApplicationTypeID and L.LicenseClassID=@LicenseClassID and ApplicationStatus=1";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);
            cmd.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            cmd.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            try
            {
                con.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int ID))
                {
                    ActiveApplicationID = ID;

                }



            }
            catch (Exception ex)
            {

            }
            finally { con.Close(); }


            return ActiveApplicationID;
        }


    }
}
