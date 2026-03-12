
using DVLD.DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD.Business
{
    public class clsUser
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;
        public clsPerson PersonInfo; 
        public int UserID { get; set; }
        public int PersonID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }
        public clsUser()
        {
            this.UserID = -1;
            this.PersonID = -1;
            this.UserName = "";
            this.Password = "";
            this.IsActive = false;
            Mode = enMode.AddNew;
        }
        private clsUser(int UserID, int PersonID, string UserName, string Password, bool IsActive)
        {
            this.UserID = UserID;
            this.PersonID = PersonID;
            this.UserName = UserName;
            this.Password = Password;
            this.IsActive = IsActive;
            this.PersonInfo = clsPerson.Find(PersonID);
            Mode = enMode.Update;
        }
        private bool _AddNew()
        {
            this.UserID =UserDataAccess.AddNew(
                this.PersonID,
                this.UserName,
                this.Password,
                this.IsActive
            );
            return (this.UserID != -1);
        }
        private bool _Update()
        {
            return UserDataAccess.Update(
                this.UserID,
                this.PersonID,
                this.UserName,
                this.Password,
                this.IsActive
            );
        }
        public static clsUser Find(int ID)
        {
            int PersonID = -1;
            string UserName = "", Password = "";
            bool IsActive = false;

            if (UserDataAccess.FindByID(ID, ref PersonID, ref UserName, ref Password, ref IsActive))
                return new clsUser(ID, PersonID, UserName, Password, IsActive);
            else
                return null;
        }
        public static clsUser FindByPersonID(int PersonID)
        {
            int UserID = -1;
            string UserName = "", Password = "";
            bool IsActive = false;

            if (UserDataAccess.FindByPersonID(PersonID, ref UserID, ref UserName, ref Password, ref IsActive))
                return new clsUser(UserID, PersonID, UserName, Password, IsActive);
            else
                return null;
        }
        public static clsUser FindByUserNameAndPassword(string UserName, string Password)
        {
            int UserID = -1;
            int PersonID = -1;
            bool IsActive = false;
            if(UserDataAccess.FindByUserNameAndPassword(UserName, Password,ref UserID,ref PersonID ,ref IsActive))
            {
                return new clsUser(UserID,PersonID, UserName, Password, IsActive);
            }
            return null;
        }
        public static clsUser FindByUserName(string UserName)
        {
            int UserID = -1, PersonID = -1;
            string Password = "";
            bool IsActive = false;

            if (UserDataAccess.FindByUserName(UserName, ref UserID, ref PersonID, ref Password, ref IsActive))
                return new clsUser(UserID, PersonID, UserName, Password, IsActive);
            else
                return null;
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNew())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _Update();
            }
            return false;
        }
        public static DataTable GetAll()
        {
            return UserDataAccess.GetAll();
        }
        public static bool Delete(int ID)
        {
            return UserDataAccess.Delete(ID);
        }
        public static bool IsUserExist(int ID)
        {
            return UserDataAccess.IsUserExist(ID);
        }
        public static bool IsUserExist(string UserName)
        {
            return UserDataAccess.IsUserExist(UserName);
        }
        public static bool IsUserExistForPersonID(int PersonID)
        {
            return UserDataAccess.IsUserExistForPersonID(PersonID);
        }
        public static bool IsPersonHasUser(int PersonID)
        {
            return UserDataAccess.IsPersonHasUser(PersonID);
        }
        public static bool ValidateCredentials(string UserName, string Password)
        {
            return UserDataAccess.ValidateCredentials(UserName, Password);
        }
        public static bool ChangePassword(int UserID, string NewPassword)
        {
            return UserDataAccess.ChangePassword(UserID, NewPassword);
        }
        public static bool ActivateDeactivateUser(int UserID, bool IsActive)
        {
            return UserDataAccess.ActivateDeactivateUser(UserID, IsActive);
        }
    }
}