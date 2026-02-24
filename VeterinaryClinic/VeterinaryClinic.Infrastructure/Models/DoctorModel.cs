using System;
using System.Collections.Generic;

namespace VeterinaryClinic.Infrastructure.Models
{
    public class DoctorModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }

        // Навігаційна властивість
        public ICollection<AnimalModel> Patients { get; set; } = new List<AnimalModel>();
    }
}