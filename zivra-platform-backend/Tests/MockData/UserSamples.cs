using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZivraPlatformAPI.Models.Entity;

namespace Tests.MockData
{
    public static class UserSamples
    {
        public static User GetPatientUser()
        {
            return new User
            {
                Id = "patient-user-id",
                UserName = "patientuser@example.com",
                Email = "patientuser@example.com",
                FirstName = "Patient",
                LastName = "User"
            };
        }

        public static User GetTherapistUser()
        {
            return new User
            {
                Id = "therapist-user-id",
                UserName = "therapistuser",
                Email = "therapistuser@example.com",
                FirstName = "Therapist",
                LastName = "User"
            };
        }

        
    }
}
