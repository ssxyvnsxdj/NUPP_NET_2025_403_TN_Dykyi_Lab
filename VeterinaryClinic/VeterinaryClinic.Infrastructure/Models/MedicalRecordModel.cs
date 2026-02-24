using System;

namespace VeterinaryClinic.Infrastructure.Models
{
    public class MedicalRecordModel
    {
        public Guid Id { get; set; }
        public string Diagnosis { get; set; }

        // Зовнішній ключ та навігаційна властивість
        public Guid AnimalId { get; set; }
        public AnimalModel Animal { get; set; }
    }
}