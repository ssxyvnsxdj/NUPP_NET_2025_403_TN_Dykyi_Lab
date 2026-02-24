namespace VeterinaryClinic.Infrastructure.Models
{
    public class CatModel : AnimalModel
    {
        public bool IsIndoor { get; set; }
        public string FurColor { get; set; }
        public double Weight { get; set; }
    }
}