using System;
using System.Collections.Generic;

namespace VeterinaryClinic.Infrastructure.Models
{
    public class OwnerModel
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }

        // Навігаційна властивість
        public ICollection<AnimalModel> Animals { get; set; } = new List<AnimalModel>();
    }
}