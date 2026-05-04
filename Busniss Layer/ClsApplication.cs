using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer;

namespace Busniss_Layer
{
    public class ClsApplication
    {

        public enum enMode { AddnewMode = 0, UpdateMode = 1 };

        public int _ApplicationID { set; get; }
        public int _ApplicantPersonID { get; set; }
        public DateTime _ApplicationDate { get; set; }
        public int _ApplicationTypeID { get; set; }
        public int _ApplicationStatus { get; set; }
        public DateTime _LastStatusDate { get; set; }
        public decimal _PaidFees { get; set; }
        public int _CreatedByUserID { get; set; }

        public int _LicenseClassID {  get; set; }
        public enMode _Mode { get; set; }


        public class ClsLocalApplicationInfo
        {
            int _applicationID = 0;
            int _localDrivingLicenseApplicationID = 0;
            string _fullName = string.Empty;
            string _className = string.Empty;
            DateTime _applicationDate = DateTime.Now;
            DateTime _lastStatusDate = DateTime.Now;
            string _status = string.Empty;
            int _classFees = 0;
            string _applicationTypeTitle = string.Empty;
            string _createdbyUser = string.Empty;
            int _passedTestCount = 0;



        }


        public ClsApplication() {

            this._ApplicationID = -1;
            this._LicenseClassID = -1;
            this._ApplicantPersonID = 0;
            this._ApplicationDate = DateTime.Now;
            this._ApplicationTypeID = 0;
            this._ApplicationStatus = 0;
            this._LastStatusDate = DateTime.Now;
            this._PaidFees = 0;
            this._CreatedByUserID = 0;
            _Mode = enMode.AddnewMode;



        }
        public ClsApplication(int ApplicationID, int ApplicantPersonID, DateTime ApplicationDate,
     int ApplicationTypeID, int ApplicationStatus, DateTime LastStatusDate, decimal PaidFees,
     int CreatedByUserID)
        {

            this._ApplicationID = ApplicationID;
            this._ApplicantPersonID = ApplicantPersonID;
            this._ApplicationDate = ApplicationDate;
            this._ApplicationTypeID = ApplicationTypeID;
            this._ApplicationStatus = ApplicationStatus;
            this._LastStatusDate = LastStatusDate;
            this._PaidFees = PaidFees;
            this._CreatedByUserID = CreatedByUserID;
            _Mode = enMode.UpdateMode;




        }

        public static ClsApplication Find(int ApplicationID)
        {

            int ApplicantPersonID = 0 , ApplicationTypeID = 0, ApplicationStatus = 0, CreatedByUserID = 0;
            DateTime ApplicationDate = DateTime.Now , LastStatusDate = DateTime.Now;
            decimal PaidFees = 0;




            if (ClsLApplicationsData.FindApplicationByID(ApplicationID, ref ApplicantPersonID, ref ApplicationDate, ref ApplicationTypeID,
                ref ApplicationStatus, ref LastStatusDate, ref PaidFees, ref CreatedByUserID))
            {

                return new ClsApplication(ApplicationID, ApplicantPersonID, ApplicationDate, ApplicationTypeID, ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID);
            }
            else
            {

                return null;

            }

        }



        public static DataTable GetLocalDriverLicenseApplications()
        {

            return ClsLApplicationsData.GetLocalDriverLicenseApplications();
        }

        public static decimal GetLicenseClassFeesByID(int ID)
        {
            return ClsLApplicationsData.GetFeesByLicenseType(ID);
        }


        public bool UpdateApplicationStatus(int NewApplicationStatus)
        {
            return ClsLApplicationsData.ChangeApplicationStatus(this._ApplicationID, NewApplicationStatus, DateTime.Now);
        }

        private bool _AddApplication()
        {

            this._ApplicationID = ClsLApplicationsData.AddNewApplication(this._ApplicantPersonID, this._ApplicationDate, this._ApplicationTypeID, this._ApplicationStatus, this._LastStatusDate, this._PaidFees, this._CreatedByUserID,this._LicenseClassID);




            return (this._ApplicationID != -1);



        }
  
        private bool _UpdatePerson()
        {

            return (ClsLApplicationsData.UpdateApplication(this._ApplicationID,this._ApplicantPersonID, this._ApplicationDate, this._ApplicationTypeID, this._ApplicationStatus, this._LastStatusDate, this._PaidFees, this._CreatedByUserID));
        }
        public bool Save()
        {

            switch (_Mode)
            {

                case enMode.AddnewMode:
                    if (_AddApplication())
                    {
                        _Mode = enMode.UpdateMode;
                        return true;

                    }
                    else
                    {
                        return false;
                    }

                case enMode.UpdateMode:
                    return _UpdatePerson();


                default:
                    return false;
            }



        }




     

    }




}
