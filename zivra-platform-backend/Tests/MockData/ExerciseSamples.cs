using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZivraPlatformAPI.Models.Entity;

namespace Tests.MockData
{
    public static class ExerciseSamples
    {
        public static Exercise StartBalloonGameExercise()
        {
            return new Exercise
            {
                Id = 1,
                Session = SessionSamples.GetBalloonGameSession(),
                Status = Hl7.Fhir.Model.ObservationStatus.Preliminary,
                StartDateTime = DateTime.Now,
                BvhIdentifier = "bvh-identifier",
            };
        }
        public static Exercise EndBalloonGameExercise(Exercise exercise, string generalScore, string gameMetricScore)
        {
            exercise.EndDateTime = DateTime.Now;
            exercise.GeneralScore = generalScore;
            exercise.Status = Hl7.Fhir.Model.ObservationStatus.Final;
            exercise.Metrics = new List<GameMetricValue>
            {
                new GameMetricValue
                {
                    Metric = exercise.Session.Game.MetricDefinitions.FirstOrDefault(),
                    Value = gameMetricScore
                }
            };
            return exercise;
        }


        public static Exercise StartCoffeeGameExercise()
        {
            return new Exercise
            {
                Id = 1,
                Session = SessionSamples.GetCoffeeGameSession(),
                Status = Hl7.Fhir.Model.ObservationStatus.Preliminary,
                StartDateTime = DateTime.Now,
                BvhIdentifier = "bvh-identifier",
            };
        }
        public static Exercise EndCoffeeGameExercise(Exercise exercise, string generalScore, string gameMetricScore)
        {
            exercise.EndDateTime = DateTime.Now;
            exercise.GeneralScore = generalScore;
            exercise.Status = Hl7.Fhir.Model.ObservationStatus.Final;
            exercise.Metrics = new List<GameMetricValue>
            {
                new GameMetricValue
                {
                    Metric = exercise.Session.Game.MetricDefinitions.FirstOrDefault(),
                    Value = gameMetricScore
                }
            };
            return exercise;
        }
    }
}
