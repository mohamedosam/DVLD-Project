using DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Busniss_Layer
{

    /*


     SELECT TOP (1000) [LicenseID]
  ,[ApplicationID]
  ,[DriverID]
  ,[LicenseClass]
  ,[IssueDate]
  ,[ExpirationDate]
  ,[Notes]
  ,[PaidFees]
  ,[IsActive]
  ,[IssueReason]
  ,[CreatedByUserID]
FROM [DVLD].[dbo].[Licenses]

     */


    public class ClsLicense
    {
        enum enMode { AddNewMode = 1, UpdateMode = 2 }

        public int _LicenseID;
        public int _ApplicationID;
        public int _DriverID;
        public int _LicenseClass;
        public DateTime _IssueDate;
        public DateTime _ExpirationDate;
        public string _Notes;
        public decimal _PaidFees;
        public bool _IsActive;
        public int _IssueReason;
        public int _CreatedByUserID;
        enMode _Mode ;


        /* IssueReasons 
        1-FirstTime, 2-Renew, 3-Replacement for Damaged, 4- Replacement for Lost.
        */

        public ClsLicense() {

            _LicenseID = -1;
            _ApplicationID = -1;
            _DriverID = -1;
            _LicenseClass = -1;
            _IssueDate = DateTime.Now;
            _ExpirationDate = DateTime.Now;
            _Notes = string.Empty;
            _PaidFees = 0;
            _IsActive = true;
            _IssueReason = -1;
            _CreatedByUserID = -1;
            _Mode = enMode.AddNewMode;

        }
        public ClsLicense(int LicenseID , int ApplicationID, int DriverID, int LicenseClass, DateTime IssueDate,DateTime ExpirationDate, string Notes, decimal PaidFees, bool IsActive, int IssueReason, int CreatedByUserID)
        { 
        
             _LicenseID = LicenseID;
            _ApplicationID =ApplicationID;
            _DriverID=DriverID;
            _LicenseClass = LicenseClass;
            _IssueDate = IssueDate;
            _Notes = Notes;
            _PaidFees=PaidFees;
            _IsActive = IsActive;
            _IssueReason = IssueReason;
            _CreatedByUserID=CreatedByUserID;
            _ExpirationDate = ExpirationDate;




        }






        public static ClsLicense FindLicenseByID(int LicenseID, ref ClsLicense license)
        {
            int DriverID = 0, ApplicationID = 0, LicenseClass = -1, CreatedByUserID = -1 , IssueReason = -1;
            DateTime IssueDate = DateTime.MinValue,  ExpirationDate = DateTime.MinValue;
            string Notes = string.Empty; 
            decimal PaidFees = 0;
            bool IsActive = false;


            if (ClsLicenseData.GetLicenseByID(LicenseID , ref DriverID, ref ApplicationID, ref LicenseClass, ref IssueDate, ref ExpirationDate, ref Notes, ref PaidFees, ref IsActive, ref IssueReason, ref CreatedByUserID))
            {
                return new ClsLicense(LicenseID, ApplicationID, DriverID, LicenseClass, IssueDate, ExpirationDate, Notes, PaidFees, IsActive, IssueReason, CreatedByUserID);
            }
            else
            {
                return null;
            }
        }

        private bool _AddNewLicense()
        {

            this._LicenseID = ClsLicenseData.AddNewLicense(this._ApplicationID, this._DriverID, this._LicenseClass, this._IssueDate, this._ExpirationDate, this._Notes, this._PaidFees, this._IsActive, this._IssueReason, this._CreatedByUserID);



            return (this._LicenseID != -1);


        }
        public static DateTime GetExpirationDateByLicenseClassID(int licenseClassID, DateTime issueDate)
        {
            return ClsLicenseData.GetExpirationDateByLicenseClass(licenseClassID, issueDate);
        }

        //public static bool CheckIfDriverHasActiveLicense(int DriverID)
        //{
        //    return ClsLicenseData.CheckIfDriverHasActiveLicense(DriverID);
        //}   


        public bool Save()
        {

            switch (_Mode)
            {

                case enMode.AddNewMode:
                    if (_AddNewLicense())
                    {
                        _Mode = enMode.UpdateMode;
                        return true;

                    }
                    else
                    {
                        return false;
                    }


                default:
                    return false;
            }



        }


    }
}
