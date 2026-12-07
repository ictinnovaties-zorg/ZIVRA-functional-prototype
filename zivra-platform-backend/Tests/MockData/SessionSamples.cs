using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZivraPlatformAPI.Models.Entity;

namespace Tests.MockData
{
    public static class SessionSamples
    {
        public static Session GetBalloonGameSession()
        {
            return new Session
            {
                Id = 1,
                Category = "category",
                Code = "code",
                Patient = UserSamples.GetPatientUser(),
                Therapist = UserSamples.GetTherapistUser(),
                Game = GameSamples.GetBalloonGame(),
                BodySite = "body-site",
                Device = "device",
                SessionStart = DateTime.Now
               
            };
        }

        public static Session GetCoffeeGameSession()
        {
            return new Session
            {
                Id = 1,
                Category = "category",
                Code = "code",
                Patient = UserSamples.GetPatientUser(),
                Therapist = UserSamples.GetTherapistUser(),
                Game = GameSamples.GetCoffeeGame(),
                BodySite = "body-site",
                Device = "device",
                SessionStart = DateTime.Now

            };
        }
    }
}
