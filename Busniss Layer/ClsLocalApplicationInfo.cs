using DataLayer;
using System;
using System.Net.NetworkInformation;

namespace Busniss_Layer
{
    public class ClsLocalApplicationInfo
    {

        public int _LocalDrivingLicenseApplicationID { get; set; }
        public string _FullName { get; set; }
        public string _ClassName { get; set; }
        public string _NationalNo { get; set; }
        public DateTime _ApplicationDate { get; set; }
        public int _PassedTestCount { get; set; }
        public string _Status { get; set; }
        public DateTime _LastStatusDate { get; set; }
        public decimal _ClassFees { get; set; }
        public int _ApplicationID { get; set; }
        public string _ApplicationTypeTitle { get; set; }
        public int _CreatedByUserID { get; set; }
        public string _UserName { get; set; }

        ClsLocalApplicationInfo()
        {

            _ApplicationID = 0;
            _LocalDrivingLicenseApplicationID = 0;
            _FullName = string.Empty;
            _ClassName = string.Empty;
            _ApplicationDate = DateTime.Now;
            _LastStatusDate = DateTime.Now;
            _Status = string.Empty;
            _ClassFees = 0;
            _ApplicationTypeTitle = string.Empty;
            _PassedTestCount = 0;
            _UserName = string.Empty;
            _CreatedByUserID = 0;
            _NationalNo = string.Empty;

        }
        ClsLocalApplicationInfo(int APPID, int LDLAID, string FN, string NationalNo, string CN, DateTime APPDate, DateTime LastStatusDate, string Status, decimal ClassFees, string AppTypeTitle, int CreatedByUserID, string CreatedByUser, int PassedTests)
        {
            _ApplicationID = APPID;
            _LocalDrivingLicenseApplicationID = LDLAID;
            _FullName = FN;
            _ClassName = CN;
            _ApplicationDate = APPDate;
            _LastStatusDate = LastStatusDate;
            _Status = Status;
            _ClassFees = ClassFees;
            _ApplicationTypeTitle = AppTypeTitle;
            _PassedTestCount = PassedTests;
            _UserName = CreatedByUser;
            _CreatedByUserID = CreatedByUserID;
            _NationalNo = NationalNo;



        }





        public static ClsLocalApplicationInfo GetApplicationInfo(int LocalDrivingLicenseApplicationID)
        {


            int ApplicationID = 0, PassedTestCount = 0, CreatedByUserID = 0;
            DateTime ApplicationDate = DateTime.Now, LastStatusDate = DateTime.Now;
            decimal ClassFees = 0;
            string FullName = string.Empty, ClassName = string.Empty, NationalNo = string.Empty, Status = string.Empty, ApplicationTypeTitle = string.Empty, UserName = string.Empty;

            if (ClsLApplicationsData.GetLDLInfoByLDLAppID(ref ApplicationID, LocalDrivingLicenseApplicationID, ref FullName, ref ClassName, ref NationalNo, ref ApplicationDate, ref PassedTestCount, ref Status, ref LastStatusDate, ref ClassFees
                , ref ApplicationTypeTitle, ref CreatedByUserID, ref UserName))
            {

                return new ClsLocalApplicationInfo(ApplicationID, LocalDrivingLicenseApplicationID, FullName, NationalNo, ClassName, ApplicationDate, LastStatusDate, Status, ClassFees
                , ApplicationTypeTitle, CreatedByUserID, UserName, PassedTestCount);
            }
            else
            {

                return null;
            }


        }



        

        public static int GetLicenseClassIDByLDLAppID(int LocalDrivingLicenseApplicationID)
        {
            int LicenseClassID = 0;
            if (ClsLApplicationsData.FindLicenseClassIDByLDLAppID(LocalDrivingLicenseApplicationID, ref LicenseClassID))
            {
                return LicenseClassID;
            }
            else
            {
                return -1;
            }




        }
        }
}