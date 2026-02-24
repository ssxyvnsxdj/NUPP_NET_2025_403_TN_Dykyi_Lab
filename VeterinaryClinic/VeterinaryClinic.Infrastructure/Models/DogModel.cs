namespace VeterinaryClinic.Infrastructure.Models
{
    public class DogModel : AnimalModel
    {
        public string Breed { get; set; }
        public bool IsVaccinated { get; set; }
        public double Weight { get; set; }
    }
}