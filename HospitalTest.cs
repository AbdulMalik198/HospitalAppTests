using Xunit;
using HospitalApp;

namespace HospitalAppTests
{
    public class HospitalTests
    {
        [Fact]
        public void AddPatient_ShouldIncreasePatientCount()
        {
            var hospital = new Hospital();
            hospital.AddPatient(new Patient("Alice", 30, "Flu"));

            Assert.Equal(1, hospital.Patients.Count);
        }

        [Fact]
        public void AddDoctor_ShouldIncreaseDoctorCount()
        {
            var hospital = new Hospital();
            hospital.AddDoctor(new Doctor("Dr. Brown", "Neurology"));

            Assert.Equal(1, hospital.Doctors.Count);
        }

        [Fact]
        public void TotalPeople_ShouldReturnCorrectSum()
        {
            var hospital = new Hospital();
            hospital.AddPatient(new Patient("Alice", 30, "Flu"));
            hospital.AddDoctor(new Doctor("Dr. Brown", "Neurology"));

            Assert.Equal(2, hospital.TotalPeople());
        }
    }
}
