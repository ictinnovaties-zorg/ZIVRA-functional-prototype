using Hl7.Fhir.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tests.MockData;
using ZivraPlatformAPI.Models.Entity;
using ZivraPlatformAPI.Services.Mappers;

namespace Tests.Unit.ObservationTests
{
    public class ObservationValueTest
    {
        [Test]
        public void ObservationValueIsString()
        {
            string generalScore = "easy";
            Exercise exercise = ExerciseSamples.StartCoffeeGameExercise();
            exercise = ExerciseSamples.EndCoffeeGameExercise(exercise, generalScore, "15");
            Session session = exercise.Session;

            ObservationMapper observationMapper = new ObservationMapper();
            Observation observation = observationMapper.ExerciseToObservation(exercise, session);

            Assert.IsNotNull(observation);
            FhirString expected = new FhirString();
            var actual = observation.Value;
            Assert.AreEqual(expected.GetType(), actual.GetType());
        }

        [Test]
        public void ObservationValueIsDecimal()
        {
            string generalScore = "19.0";
            Exercise exercise = ExerciseSamples.StartBalloonGameExercise();
            exercise = ExerciseSamples.EndBalloonGameExercise(exercise, generalScore, "15");
            Session session = exercise.Session;

            ObservationMapper observationMapper = new ObservationMapper();
            Observation observation = observationMapper.ExerciseToObservation(exercise, session);

            Assert.IsNotNull(observation);
            FhirDecimal expected = new FhirDecimal();
            var actual = observation.Value;
            Assert.AreEqual(expected.GetType(), actual.GetType());
        }

        [Test]
        public void ObservationValueIsDecimalWhenScoreIsInt()
        {
            string generalScore = "19";
            Exercise exercise = ExerciseSamples.StartBalloonGameExercise();
            exercise = ExerciseSamples.EndBalloonGameExercise(exercise, generalScore, "15");
            Session session = exercise.Session;

            ObservationMapper observationMapper = new ObservationMapper();
            Observation observation = observationMapper.ExerciseToObservation(exercise, session);

            Assert.IsNotNull(observation);
            FhirDecimal expected = new FhirDecimal();
            var actual = observation.Value;
            Assert.AreEqual(expected.GetType(), actual.GetType());
        }
    }
}
