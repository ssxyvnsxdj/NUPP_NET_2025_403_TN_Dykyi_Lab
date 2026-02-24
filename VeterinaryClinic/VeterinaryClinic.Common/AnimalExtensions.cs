namespace VeterinaryClinic.Common
{
    public static class AnimalExtensions
    {
        // Метод розширення
        public static bool IsSenior(this Animal animal)
        {
            return animal.Age >= 7;
        }
    }
}