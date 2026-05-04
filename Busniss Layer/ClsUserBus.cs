using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer;

namespace Busniss_Layer
{
    public class ClsUser
    {

        public enum enMode { AddnewMode = 0, UpdateMode = 1 };

        public int ID { set; get; }

        public int PersonID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }
        public enMode Mode { get; set; }

        public ClsUser()
        {
            this.ID = -1;
            this.PersonID = -1;
            this.UserName = string.Empty;
            this.Password = string.Empty;
            this.IsActive = false;
            Mode = enMode.AddnewMode;
        }
        private ClsUser(int id, int personiD, string username,
            string password, bool IsActive)
        {


            this.ID = id;
            this.PersonID = personiD;
            this.UserName = username;
            this.Password = password;
            this.IsActive = IsActive;
            Mode = enMode.UpdateMode;




        }
        public static ClsUser Find(int ID)
        {

            /*
             ref int UserID, ref int PersonID,  string UserName,
    ref string Password, ref bool IsActive
             
             */


            string Password = "", UserName = "";
            int PersonID = -1;
            bool IsActive = false;


            if (ClsUsersData.GetUserInfoByID(ID, ref PersonID, ref UserName, ref Password, ref IsActive))
            {

                return new ClsUser(ID, PersonID, UserName, Password, IsActive);
            }
            else
            {

                return null;

            }

        }
        public static ClsUser Find(string Username)
        {




            string Password = "";
            int PersonID = -1 , ID = -1;
            bool IsActive = false;


            if (ClsUsersData.GetUserInfoByUsername(ref ID, ref PersonID,  Username, ref Password, ref IsActive))
            {

                return new ClsUser(ID, PersonID, Username, Password, IsActive);
            }
            else
            {

                return null;

            }

        }
        public static bool DeleteUser(int ID)
        {


            return (ClsUsersData.DeleteUser(ID));

        }

        public  bool UpdatePassword(string NewPassword)
        {

            return (ClsUsersData.UpdateUser(this.ID, this.PersonID, this.UserName, NewPassword, this.IsActive));
        }

        public static DataTable GetListUsers()
        {

            return ClsUsersData.GetUsersList();
        }
        public static bool IsUserExist(int ID)
        {

            return ClsUsersData.IsUserExist(ID);

        }
        public static bool IsUserExist(string Username)
        {

            return ClsUsersData.IsUserExist(Username);

        }

        private bool _AddNewUser()
        {

            this.ID = ClsUsersData.AddNewUser(this.PersonID, this.UserName, this.Password, this.IsActive);




            return (this.ID != -1);



        }
        private bool _UpdateUser()
        {

            return (ClsUsersData.UpdateUser(this.ID, this.PersonID, this.UserName, this.Password, this.IsActive));
        }
        public bool Save()
        {

            switch (Mode)
            {

                case enMode.AddnewMode:
                    if (_AddNewUser())
                    {
                        Mode = enMode.UpdateMode;
                        return true;

                    }
                    else
                    {
                        return false;
                    }

                case enMode.UpdateMode:
                    return _UpdateUser();


                default:
                    return false;
            }



        }


    }

}
