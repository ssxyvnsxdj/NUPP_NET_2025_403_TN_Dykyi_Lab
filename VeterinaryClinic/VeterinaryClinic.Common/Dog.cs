namespace VeterinaryClinic.Common
{
    public class Dog : Animal
    {
        public string Breed { get; set; }
        public bool IsVaccinated { get; set; }
        public double Weight { get; set; }

        // Конструктори
        public Dog(string name, int age, string breed) : base(name, age)
        {
            Breed = breed;
        }
    }
}