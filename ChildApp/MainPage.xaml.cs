namespace ChildApp
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnSubmitClicked(object sender, EventArgs e)
        {
            StudentRegistration student = new StudentRegistration();

            // BASIC
            student.ChildName = ChildNameEntry.Text;
            student.FatherName = FatherEntry.Text;
            student.MotherName = MotherEntry.Text;
            student.LocalGuardianName = GuardianEntry.Text;
            student.DateOfBirth =(DateTime)DobPicker.Date;
            student.AgeAsOnJuly2025 = int.Parse(AgeEntry.Text);
            student.Gender = GenderPicker.SelectedItem?.ToString();

            // SOCIAL
            student.Religion = ReligionEntry.Text;
            student.SocialCategory = CategoryEntry.Text;
            student.BPLAPL = BPLAPL.Text;
            student.MobileNumber = MobileEntry.Text;
            student.AadhaarNumber = AadhaarEntry.Text;

            // STATUS
            student.IsDisabled = int.Parse(DisabledEntry.Text);
            student.DisabilityType = int.Parse(DisabilityTypeEntry.Text);
            student.IsOrphan = int.Parse(OrphanEntry.Text);
            student.IsCWSN = int.Parse(CWSNEntry.Text);

            // ADDRESS
            student.Address.StateKey = int.Parse(StateEntry.Text);
            student.Address.DistrictKey = int.Parse(DistrictEntry.Text);
            student.Address.TahsilKey = int.Parse(TahsilEntry.Text);
            student.Address.IsRural = int.Parse(RuralEntry.Text);
            student.Address.MunicipalBlockKey = int.Parse(MunicipalEntry.Text);
            student.Address.WardVillageKey = int.Parse(VillageEntry.Text);
            student.Address.FullAddress = AddressEntry.Text;
            student.Address.Pincode = PincodeEntry.Text;

            // SCHOOL
            student.School.IsEnroll = int.Parse(EnrollEntry.Text);
            student.School.CurrentSchoolName = SchoolNameEntry.Text;
            student.School.UDISECode = UdiseEntry.Text;
            student.School.PENumber = PENEntry.Text;
            student.School.CurrentClass = ClassEntry.Text;
            student.School.AnganwadiName = AnganwadiEntry.Text;
            student.School.DropOutPeriodMonths = int.Parse(DropoutEntry.Text);
            student.School.LastAttendedSchoolName = LastSchoolEntry.Text;
            student.School.LastSchoolAttended = LastClassEntry.Text;
            student.School.ReasonofNeverEnrolledDropOut = ReasonEntry.Text;

            await DisplayAlert("Success", "All Fields Captured", "OK");
        }
       
        private void OnDateSelected(object sender, DateChangedEventArgs e)
        {
            DateTime dob = (DateTime)e.NewDate;

            // Fixed reference date: July 2025
            DateTime refDate = new DateTime(2025, 7, 1);

            int age = refDate.Year - dob.Year;

            // check birthday passed or not
            if (refDate.Month < dob.Month ||
               (refDate.Month == dob.Month && refDate.Day < dob.Day))
            {
                age--;
            }

            AgeEntry.Text = $"{age}";
        }
    }
}
