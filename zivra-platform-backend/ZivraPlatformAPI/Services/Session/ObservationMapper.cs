using Hl7.Fhir.Model;
using Microsoft.OpenApi.Interfaces;
using ZivraPlatformAPI.Models.Entity;
using static Hl7.Fhir.Model.Observation;

namespace ZivraPlatformAPI.Services.Mappers
{
    public class ObservationMapper
    {
        /// <summary>
        /// Converts the Exercisedata out of the database into a FHIR Observation data standard
        /// </summary>
        /// <returns>Observation in FHIR Datastandard format</returns>
        public Observation ExerciseToObservation(Exercise exercise, Models.Entity.Session session)
        {
            if (exercise == null) throw new ArgumentNullException(nameof(exercise));
            if (session == null) throw new ArgumentNullException(nameof(session));

            var observation = new Observation
            {
                Status = exercise.Status,
                Subject = new ResourceReference($"Patient/{session.Patient?.Id}", $"{session.Patient?.FirstName} {session.Patient?.LastName}"),
                Device = new ResourceReference($"Device/{session.Device}"),
                Code = new CodeableConcept("", session.Code),
                BodySite = new CodeableConcept("", session.BodySite),
                Value = GetObservationValue(exercise.GeneralScore)
            };

            observation.Identifier.Add(new Identifier("http://Zivra-Platform", exercise.Id.ToString()));
            observation.Category.Add(new CodeableConcept("", session.Category));
            observation.Performer.Add(new ResourceReference($"Practitioner/{session.Therapist?.Id}",$"{session.Therapist?.FirstName} {session.Therapist?.LastName}"));
            observation.ReferenceRange.Add(GetReferenceRange(session.Game));
            observation.DerivedFrom.Add(new ResourceReference($"BvhFileId/{exercise.BvhIdentifier}"));

            if (!string.IsNullOrWhiteSpace(exercise.Note))
            {
                observation.Note.Add(new Annotation { Text = exercise.Note });
            }

            var interpretationCode = GetInterpration(observation.ReferenceRange.FirstOrDefault(), observation.Value);
            if (!string.IsNullOrWhiteSpace(interpretationCode))
            {
                observation.Interpretation.Add(new CodeableConcept("", interpretationCode));
            }

            observation.Component.AddRange(GetObservationComponents(exercise.Metrics));
            GetTiming(exercise, observation);

            return observation;
        }


        /// <summary>
        ///if the value is a decimal compare value to reference range value,
        ///if the value is a string compare value to reference range unit
        /// </summary>
        /// <returns>Low, Normal, High</returns>
        public string GetInterpration(ReferenceRangeComponent referenceRange, DataType value)
        {
            if (value is FhirDecimal valueDecimal)
            {
                if (referenceRange.Low is Quantity low && referenceRange.High is Quantity high)
                {
                    if (valueDecimal.Value <= low.Value)
                    {
                        return "Low";
                    }
                    else if (valueDecimal.Value >= high.Value)
                    {
                        return "High";
                    }
                    else
                    {
                        return "Normal";
                    }
                }
                else
                {
                    throw new System.Exception("Reference range is not set correctly");
                }
            }
            else if (value is FhirString valueString)
            {
                if (referenceRange.Low is Quantity low && referenceRange.High is Quantity high)
                {
                    if (valueString.Value == low.Unit)
                    {
                        return "Low";
                    }
                    else if (valueString.Value == high.Unit)
                    {
                        return "High";
                    }
                    else
                    {
                        return "Normal";
                    }
                }
                else
                {
                    throw new System.Exception("Reference range is not set correctly");
                }
            }
            else
            {
                throw new System.Exception("Value is not a valid type");
            }
        }

        public DataType GetObservationValue(string generalScore)
        {
            if (decimal.TryParse(generalScore, out decimal generalScoreDecimal))
            {
                return new FhirDecimal(generalScoreDecimal);
            }
            else
            {
                return new FhirString(generalScore);
            }
        }

        private List<Observation.ComponentComponent> GetObservationComponents(ICollection<GameMetricValue> metrics)
        {
            List<Observation.ComponentComponent> components = new List<Observation.ComponentComponent>();
            foreach (var metric in metrics)
            {
                Observation.ComponentComponent component = new Observation.ComponentComponent();
                component.Code = new CodeableConcept("", metric.Metric.Name);
                component.Value = GetObservationValue(metric.Value);
                components.Add(component);
            }
            return components;
        }


        /// <summary>
        /// Set the reference range for the observation. If the ReferenceValue is decimal it will be set as a value with a unit
        /// If the ReferenceValue is a string it will be set as a unit only.
        /// </summary>
        public ReferenceRangeComponent GetReferenceRange(Game game)
        {
            ReferenceRangeComponent referenceRange = new ReferenceRangeComponent();
            if (decimal.TryParse(game.LowReferenceValue, out decimal lowReference))
            {
                referenceRange.Low = new Quantity()
                {
                    Value = lowReference,
                    Unit = game.LowReferenceValueUnit,
                };
            }
            else
            {
                referenceRange.Low = new Quantity()
                {
                    Unit = game.LowReferenceValue,
                };
            }

            if (decimal.TryParse(game.HighReferenceValue, out decimal highReference))
            {
                referenceRange.High = new Quantity()
                {
                    Value = highReference,
                    Unit = game.HighReferenceValueUnit,
                };
            }
            else
            {
                referenceRange.High = new Quantity()
                {
                    Unit = game.HighReferenceValue,
                };
            }

                return referenceRange;
        }


        /// <summary>
        /// Set the timing of the observation. If the exercise has an end date and start date it will be a period
        /// </summary>
        /// <param name="exercise"></param>
        /// <param name="observation"></param>
        public void GetTiming(Exercise exercise, Observation observation)
        {
            if (exercise.EndDateTime != null && exercise.StartDateTime != null)
            {
                if (exercise.StartDateTime.HasValue && exercise.EndDateTime.HasValue)
                {
                    observation.Effective = new Hl7.Fhir.Model.Period(
                        new FhirDateTime(exercise.StartDateTime.Value),
                        new FhirDateTime(exercise.EndDateTime.Value)
                    );
                }
            }
            else if (exercise.StartDateTime != null)
            {
                if (exercise.StartDateTime.HasValue)
                {
                    observation.Effective = new FhirDateTime(exercise.StartDateTime.Value);
                }
            }
        }
    }
}
