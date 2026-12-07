using Hl7.Fhir.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZivraPlatformAPI.Models.Entity;
using ZivraPlatformAPI.Services.Mappers;
using ZivraPlatformAPI.Models.FHIR;
using Tests.MockData;

namespace Tests.Unit.ObservationTests
{
    public class InterpretationTest
    {
        [Test]
        public void IntegerScore_High()
        {
            string generalScore = "20";
            Exercise exercise = ExerciseSamples.StartBalloonGameExercise();
            exercise = ExerciseSamples.EndBalloonGameExercise(exercise, generalScore, "15");
            Session session = exercise.Session;

            ObservationMapper observationMapper = new ObservationMapper();
            Observation observation = observationMapper.ExerciseToObservation(exercise, session);

            Assert.IsNotNull(observation);
            CodeableConcept expected = new CodeableConcept("", "High", generalScore);
            CodeableConcept actual = observation.Interpretation[0];
            Assert.AreEqual(expected.Coding[0], actual.Coding[0]);
        }

        [Test]
        public void IntegerScore_Normal()
        {
            string generalScore = "19";
            Exercise exercise = ExerciseSamples.StartBalloonGameExercise();
            exercise = ExerciseSamples.EndBalloonGameExercise(exercise, generalScore, "15");
            Session session = exercise.Session;

            ObservationMapper observationMapper = new ObservationMapper();
            Observation observation = observationMapper.ExerciseToObservation(exercise, session);

            Assert.IsNotNull(observation);
            CodeableConcept expected = new CodeableConcept("", "Normal", generalScore);
            CodeableConcept actual = observation.Interpretation[0];
            Assert.AreEqual(expected.Coding[0], actual.Coding[0]);
        }

        [Test]
        public void IntegerScore_Low()
        {
            string generalScore = "9";
            Exercise exercise = ExerciseSamples.StartBalloonGameExercise();
            exercise = ExerciseSamples.EndBalloonGameExercise(exercise, generalScore, "15");
            Session session = exercise.Session;

            ObservationMapper observationMapper = new ObservationMapper();
            Observation observation = observationMapper.ExerciseToObservation(exercise, session);

            Assert.IsNotNull(observation);
            CodeableConcept expected = new CodeableConcept("", "Low", generalScore);
            CodeableConcept actual = observation.Interpretation[0];
            Assert.AreEqual(expected.Coding[0], actual.Coding[0]);
        }


        [Test]
        public void StringDifficulty_Low()
        {
            string generalScore = "easy";
            Exercise exercise = ExerciseSamples.StartCoffeeGameExercise();
            exercise = ExerciseSamples.EndCoffeeGameExercise(exercise, generalScore, "5");
            Session session = exercise.Session;

            ObservationMapper observationMapper = new ObservationMapper();
            Observation observation = observationMapper.ExerciseToObservation(exercise, session);

            Assert.IsNotNull(observation);
            CodeableConcept expected = new CodeableConcept("", "Low", generalScore);
            CodeableConcept actual = observation.Interpretation[0];
            Assert.AreEqual(expected.Coding[0], actual.Coding[0]);
        }

        [Test]
        public void StringDifficulty_Normal()
        {
            string generalScore = "normal";
            Exercise exercise = ExerciseSamples.StartCoffeeGameExercise();
            exercise = ExerciseSamples.EndCoffeeGameExercise(exercise, generalScore, "5");
            Session session = exercise.Session;

            ObservationMapper observationMapper = new ObservationMapper();
            Observation observation = observationMapper.ExerciseToObservation(exercise, session);

            Assert.IsNotNull(observation);
            CodeableConcept expected = new CodeableConcept("", "Normal", generalScore);
            CodeableConcept actual = observation.Interpretation[0];
            Assert.AreEqual(expected.Coding[0], actual.Coding[0]);
        }

        [Test]
        public void StringDifficulty_High()
        {
            string generalScore = "hard";
            Exercise exercise = ExerciseSamples.StartCoffeeGameExercise();
            exercise = ExerciseSamples.EndCoffeeGameExercise(exercise, generalScore, "5");
            Session session = exercise.Session;

            ObservationMapper observationMapper = new ObservationMapper();
            Observation observation = observationMapper.ExerciseToObservation(exercise, session);

            Assert.IsNotNull(observation);
            CodeableConcept expected = new CodeableConcept("", "High", generalScore);
            CodeableConcept actual = observation.Interpretation[0];
            Assert.AreEqual(expected.Coding[0], actual.Coding[0]);
        }
    }
}
