using System;

namespace VeterinaryClinic.Common
{
    public class Appointment : IEntity
    {
        public Guid Id { get; set; }
        public Guid AnimalId { get; set; }
        public DateTime Date { get; set; }
        public string Diagnosis { get; set; }

        // Конструктори
        public Appointment(Guid animalId, string diagnosis)
        {
            Id = Guid.NewGuid();
            AnimalId = animalId;
            Date = DateTime.Now;
            Diagnosis = diagnosis;
        }

        // Статичний методи
        public static Appointment CreateEmergency(Guid animalId)
        {
            return new Appointment(animalId, "Екстрений випадок");
        }
    }
}