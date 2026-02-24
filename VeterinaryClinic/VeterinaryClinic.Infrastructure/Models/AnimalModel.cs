using System;
using System.Collections.Generic;
using VeterinaryClinic.Common;

namespace VeterinaryClinic.Infrastructure.Models
{
    public abstract class AnimalModel : IEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }

        // Зв'язок 1-до-багатьох (Зовнішній ключ)
        public Guid OwnerId { get; set; }
        public OwnerModel Owner { get; set; }

        // Зв'язок 1-до-1
        public MedicalRecordModel MedicalRecord { get; set; }

        // Зв'язок багато-до-багатьох
        public ICollection<DoctorModel> Doctors { get; set; } = new List<DoctorModel>();
    }
}