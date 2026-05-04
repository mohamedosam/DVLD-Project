using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer;

namespace Busniss_Layer
{
    public class ClsPerson
    {

        public enum enMode { AddnewMode = 0, UpdateMode = 1 };

        public int ID { set; get; }
        public string NationalNo { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public bool Gender { get; set; }

        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public DateTime DateOfBirth { get; set; }

        public string ImagePath { get; set; }
        public int NationalityCountryID { get; set; }
        public enMode Mode { get; set; }

        public ClsPerson()
        {
            this.ID = -1;
            this.NationalNo = string.Empty;
            this.FirstName = string.Empty;
            this.SecondName = string.Empty;
            this.ThirdName = string.Empty;
            this.LastName = string.Empty;
            this.Gender = false;
            this.Email = string.Empty;
            this.Phone = string.Empty;
            this.Address = string.Empty;
            this.DateOfBirth = DateTime.Now;
            this.NationalityCountryID = 1;
            this.ImagePath = string.Empty;
            Mode = enMode.AddnewMode;







        }
        private ClsPerson(int id,string nationalno, string firstname, string secondname, string thirdname,
            string lastname,bool gender, string email, string phone, string address, DateTime dateofbirth,
            int nationalitycountryiD, string imagePath)
        {


            this.ID = id;
            this.NationalNo = nationalno;
            this.FirstName = firstname;
            this.SecondName = secondname;
            this.ThirdName = thirdname;
            this.LastName = lastname;
            this.Gender = gender;
            this.Email = email;
            this.Phone = phone;
            this.Address = address;
            this.DateOfBirth = dateofbirth;
            this.NationalityCountryID = nationalitycountryiD;
            this.ImagePath = imagePath;
            Mode = enMode.UpdateMode;




        }
        public static ClsPerson Find(int ID)
        {

            string FirstName = "", NationalNo = "", SecondName = "", ThirdName = "", LastName = "", Phone = "", Address = "", ImagePath = "", Email = "";
            DateTime DateOfBirth = DateTime.Now;
            int NationalityCountryID = -1 ;
            bool Gender = false;






            if (ClsPersonsData.GetPersonInfoByID(ID, ref NationalNo, ref FirstName, ref SecondName,
                ref ThirdName, ref LastName, ref Gender, ref Email, ref Phone, ref Address, ref DateOfBirth,
                ref NationalityCountryID, ref ImagePath))
            {

                return new ClsPerson(ID, NationalNo, FirstName, SecondName, ThirdName, LastName, Gender, Email, Phone, Address,
                    DateOfBirth, NationalityCountryID, ImagePath);
            }
            else
            {

                return null;

            }

        }

        public static bool DeletePerson(int ID)
        {


            return (ClsPersonsData.DeletePerson(ID));

        }

        public static DataTable GetListPersons()
        {

            return ClsPersonsData.GetPersonsList();
        }
        public static bool IsPersonExist(int ID)
        {

            return ClsPersonsData.IsPersonExist(ID);

        }

        public static bool IsNationalNoExist(string NationalNo)
        {
            return ClsPersonsData.IsNationalNumberExist(NationalNo);


        }
        private bool _AddNewPerson()
        {

            this.ID = ClsPersonsData.AddNewPerson(this.NationalNo,this.FirstName, this.SecondName, this.ThirdName, this.LastName,this.Gender, this.Email, this.Phone, this.Address, this.DateOfBirth, this.NationalityCountryID, this.ImagePath);




            return (this.ID != -1);



        }
        private bool _UpdatePerson()
        {

            return (ClsPersonsData.UpdatePerson(this.ID, this.NationalNo, this.FirstName, this.SecondName, this.ThirdName, this.LastName, this.Gender, this.Email, this.Phone, this.Address, this.DateOfBirth, this.NationalityCountryID, this.ImagePath));
        }


        public static int SerachPersonByAnything(string SearchBy,string SearchTxt)
        {

            int SearchedPersonID = -1;


        

            ClsPersonsData.GetPersonInfoByAnyThing(SearchBy, SearchTxt,ref SearchedPersonID);

            return SearchedPersonID;
        }

        public bool Save()
        {

            switch (Mode)
            {

                case enMode.AddnewMode:
                    if (_AddNewPerson())
                    {
                        Mode = enMode.UpdateMode;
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
