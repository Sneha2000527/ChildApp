using System;
using System.Collections.Generic;
using System.Text;

namespace ChildApp
{
    public class StudentRegistration
    {
        public string ChildNameId { get; set; }
        public string ChildName { get; set; }
        public string FatherName { get; set; }
        public string MotherName { get; set; }
        public string LocalGuardianName { get; set; }

        public DateTime DateOfBirth { get; set; }
        public int? AgeAsOnJuly2025 { get; set; }

        public string Gender { get; set; }

        public int? IsDisabled { get; set; }
        public int? DisabilityType { get; set; }

        public string Religion { get; set; }
        public string SocialCategory { get; set; }
        public string BPLAPL { get; set; }

        public string MobileNumber { get; set; }
        public string AadhaarNumber { get; set; }

        public int? IsOrphan { get; set; }
        public int? IsCWSN { get; set; }

        public int EntryBy { get; set; }

        public AddressDetails Address { get; set; } = new AddressDetails();
        public SchoolDetails School { get; set; } = new SchoolDetails();
    }

    public class AddressDetails
    {
        public int StateKey { get; set; }
        public int DistrictKey { get; set; }
        public int TahsilKey { get; set; }

        public int? IsRural { get; set; }

        public int MunicipalBlockKey { get; set; }
        public int? WardVillageKey { get; set; }

        public string FullAddress { get; set; }
        public string Pincode { get; set; }
    }

    public class SchoolDetails
    {
        public int IsEnroll { get; set; }

        public string CurrentSchoolName { get; set; }
        public string UDISECode { get; set; }
        public string PENumber { get; set; }

        public string AnganwadiName { get; set; }

        public int? DropOutPeriodMonths { get; set; }

        public string CurrentClass { get; set; }

        public string LastAttendedSchoolName { get; set; }
        public string LastSchoolAttended { get; set; }

        public string ReasonofNeverEnrolledDropOut { get; set; }
    }
}
