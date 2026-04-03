using System;

namespace AnimalProject
{
    public class Animal
    {
        public string Species;
        public string Name;
        public int Age;
        public double Weight;
        public string FoodType;
        public bool IsVaccinated;
        public decimal DailyFoodCost;
        public decimal CalculateAnnualFoodCost()
        {
            return DailyFoodCost * 365;
        }

        public void DisplayInfo()
        {
            Console.WriteLine("\n--- Картка тварини ---");
            Console.WriteLine($"Вид: {Species}");
            Console.WriteLine($"Кличка: {Name}");
            Console.WriteLine($"Вік: {Age} років");
            Console.WriteLine($"Вага: {Weight} кг");
            Console.WriteLine($"Тип харчування: {FoodType}");
            Console.WriteLine($"Вакцинація: {(IsVaccinated ? "Проведена" : "Відсутня")}");
            Console.WriteLine($"Денна вартість корму: {DailyFoodCost} грн");
            Console.WriteLine($"Річна вартість утримання: {CalculateAnnualFoodCost():F2} грн");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Animal myPet = new Animal();

            Console.Write("Введіть вид тварини (напр. Собака): ");
            myPet.Species = Console.ReadLine();

            Console.Write("Введіть кличку: ");
            myPet.Name = Console.ReadLine();

            Console.Write("Введіть вік: ");
            myPet.Age = int.Parse(Console.ReadLine());

            Console.Write("Введіть вагу (кг): ");
            myPet.Weight = double.Parse(Console.ReadLine());

            Console.Write("Введіть тип корму: ");
            myPet.FoodType = Console.ReadLine();

            Console.Write("Чи вакцинована тварина (true/false): ");
            myPet.IsVaccinated = bool.Parse(Console.ReadLine());

            Console.Write("Введіть вартість корму на день (грн): ");
            myPet.DailyFoodCost = decimal.Parse(Console.ReadLine());
            myPet.DisplayInfo();

            Console.WriteLine("\nПрограма завершена. Натисніть Enter.");
            Console.ReadLine();
        }
    }
}
