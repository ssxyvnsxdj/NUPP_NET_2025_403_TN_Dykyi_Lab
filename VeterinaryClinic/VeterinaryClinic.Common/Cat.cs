namespace VeterinaryClinic.Common
{
    public class Cat : Animal
    {
        public bool IsIndoor { get; set; }
        public string FurColor { get; set; }
        public double Weight { get; set; }

        // Конструктори
        public Cat(string name, int age, bool isIndoor) : base(name, age)
        {
            IsIndoor = isIndoor;
        }
    }
}