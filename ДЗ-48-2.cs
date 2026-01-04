using System;
using System.Collections.Generic;

namespace ZooApp
{
    public class Animal
    {
        private string _species;
        private string _name;
        private string _gender;
        private string _sound;

        public Animal(string species, string name, string gender, string sound)
        {
            _species = species;
            _name = name;
            _gender = gender;
            _sound = sound;
        }

        public string Species => _species;
        public string Name => _name;
        public string Gender => _gender;
        public string Sound => _sound;

        public string GetInfo()
        {
            return $"{_species} {_name} ({_gender})";
        }

        public string MakeSound()
        {
            return $"{_sound}";
        }
    }

    public class AnimalFactory
    {
        private Random _random;

        public AnimalFactory()
        {
            _random = new Random();
        }

        private string GetRandomGender()
        {
            return _random.Next(0, 2) == 0 ? "Самец" : "Самка";
        }

        public Animal CreateAnimal(string species, string name, string sound)
        {
            return new Animal(species, name, GetRandomGender(), sound);
        }
    }

    public class Aviary
    {
        private string _name;
        private string _description;
        private string _biome;
        private List<Animal> _animals;

        public Aviary(string name, string description, string biome)
        {
            _name = name;
            _description = description;
            _biome = biome;
            _animals = new List<Animal>();
        }

        public string Name => _name;
        public string Description => _description;
        public string Biome => _biome;
        public int AnimalCount => _animals.Count;
        public IReadOnlyList<Animal> Animals => _animals.AsReadOnly();

        public void AddAnimal(Animal animal)
        {
            _animals.Add(animal);
        }

        public void AddAnimals(params Animal[] animals)
        {
            _animals.AddRange(animals);
        }
    }

    public class AviaryFactory
    {
        private AnimalFactory _animalFactory;

        public AviaryFactory(AnimalFactory animalFactory)
        {
            _animalFactory = animalFactory;
        }

        public Aviary CreateLionAviary()
        {
            var aviary = new Aviary(
                "Вольер львов",
                "Просторный вольер с имитацией саванны, оборудованный скалами и водоемом",
                "Саванна"
            );

            aviary.AddAnimals(
                _animalFactory.CreateAnimal("Лев", "Гена", "Ррррр! Я лев - царь зверей!"),
                _animalFactory.CreateAnimal("Лев", "Оля", "Ррррр! Я лев - царь зверей!"),
                _animalFactory.CreateAnimal("Лев", "Толя", "Ррррр! Я лев - царь зверей!")
            );

            return aviary;
        }

        public Aviary CreateMonkeyAviary()
        {
            var aviary = new Aviary(
                "Обезьянник",
                "Вольер с высокими деревьями, канатами и качелями для приматов",
                "Тропический лес"
            );

            aviary.AddAnimals(
                _animalFactory.CreateAnimal("Обезьяна", "Чита", "У-у-у-а-а-а! Дайте бананов!"),
                _animalFactory.CreateAnimal("Обезьяна", "Кинг-Конг", "У-у-у-а-а-а! Дайте бананов!"),
                _animalFactory.CreateAnimal("Обезьяна", "Абу", "У-у-у-а-а-а! Дайте бананов!"),
                _animalFactory.CreateAnimal("Обезьяна", "Маришка", "У-у-у-а-а-а! Дайте бананов!")
            );

            return aviary;
        }

        public Aviary CreatePenguinAviary()
        {
            var aviary = new Aviary(
                "Пингвинарий",
                "Холодный вольер с бассейном и имитацией антарктического льда",
                "Антарктика"
            );

            aviary.AddAnimals(
                _animalFactory.CreateAnimal("Пингвин", "Пингви", "Кря-кря! Люблю холод!"),
                _animalFactory.CreateAnimal("Пингвин", "Гвен", "Кря-кря! Люблю холод!"),
                _animalFactory.CreateAnimal("Пингвин", "Чилл", "Кря-кря! Люблю холод!")
            );

            return aviary;
        }

        public Aviary CreateGiraffeAviary()
        {
            var aviary = new Aviary(
                "Загон жирафов",
                "Высокий вольер с деревьями и специальными кормушками",
                "Саванна"
            );

            aviary.AddAnimals(
                _animalFactory.CreateAnimal("Жираф", "Джерри", "Хрум-хрум! Листья вкусные!"),
                _animalFactory.CreateAnimal("Жираф", "Мелисса", "Хрум-хрум! Листья вкусные!")
            );

            return aviary;
        }

        public Aviary CreateSnakeAviary()
        {
            var aviary = new Aviary(
                "Террариум змей",
                "Теплый террариум с камнями и пещерами для рептилий",
                "Пустыня"
            );

            aviary.AddAnimals(
                _animalFactory.CreateAnimal("Змея", "Каа", "Шшшшшш... Осторожно, я ядовита!"),
                _animalFactory.CreateAnimal("Змея", "Нага", "Шшшшшш... Осторожно, я ядовита!"),
                _animalFactory.CreateAnimal("Змея", "Кобра", "Шшшшшш... Осторожно, я ядовита!")
            );

            return aviary;
        }
    }

    public class Zoo
    {
        private List<Aviary> _aviaries;

        public Zoo()
        {
            _aviaries = new List<Aviary>();
        }

        public IReadOnlyList<Aviary> Aviaries => _aviaries.AsReadOnly();

        public void AddAviary(Aviary aviary)
        {
            _aviaries.Add(aviary);
        }

        public void AddAviaries(params Aviary[] aviaries)
        {
            _aviaries.AddRange(aviaries);
        }
    }

    public class ZooApplication
    {
        private Zoo _zoo;

        public ZooApplication()
        {
            _zoo = new Zoo();
            InitializeZoo();
        }

        private void InitializeZoo()
        {
            var animalFactory = new AnimalFactory();
            var aviaryFactory = new AviaryFactory(animalFactory);

            _zoo.AddAviaries(
                aviaryFactory.CreateLionAviary(),
                aviaryFactory.CreateMonkeyAviary(),
                aviaryFactory.CreatePenguinAviary(),
                aviaryFactory.CreateGiraffeAviary(),
                aviaryFactory.CreateSnakeAviary()
            );
        }

        private void DisplayAviaryInfo(Aviary aviary)
        {
            Console.Clear();
            DisplayAviaryHeader(aviary);
            DisplayAviaryDescription(aviary);
            DisplayAnimalsInfo(aviary);
            DisplayAnimalSounds(aviary);
            WaitForUserInput();
        }

        private void DisplayAviaryHeader(Aviary aviary)
        {
            Console.WriteLine($"========== {aviary.Name} ==========");
        }

        private void DisplayAviaryDescription(Aviary aviary)
        {
            Console.WriteLine($"Биом: {aviary.Biome}");
            Console.WriteLine($"Описание: {aviary.Description}");
        }

        private void DisplayAnimalsInfo(Aviary aviary)
        {
            Console.WriteLine($"\nЖивотные в вольере: {aviary.AnimalCount}");
            Console.WriteLine("-----------------------------");

            if (aviary.AnimalCount == 0)
            {
                Console.WriteLine("Вольер пуст");
            }
            else
            {
                foreach (var animal in aviary.Animals)
                {
                    Console.WriteLine($"• {animal.GetInfo()}");
                }
            }
        }

        private void DisplayAnimalSounds(Aviary aviary)
        {
            if (aviary.AnimalCount > 0)
            {
                Console.WriteLine("\nЗвуки вольера:");

                foreach (var animal in aviary.Animals)
                {
                    Console.WriteLine($"  {animal.GetInfo()}: {animal.MakeSound()}");
                }
            }

            Console.WriteLine("\n-----------------------------");
        }

        private void WaitForUserInput()
        {
            Console.WriteLine("Нажмите любую клавишу, чтобы вернуться в меню...");
            Console.ReadKey();
        }

        private void DisplayMenu()
        {
            Console.Clear();
            Console.WriteLine("===================================");
            Console.WriteLine("       ДОБРО ПОЖАЛОВАТЬ В ЗООПАРК!");
            Console.WriteLine("===================================\n");
            Console.WriteLine("Выберите вольер для посещения:\n");

            for (int i = 0; i < _zoo.Aviaries.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {_zoo.Aviaries[i].Name}");
            }

            Console.WriteLine($"\n{_zoo.Aviaries.Count + 1}. Выйти из программы");
            Console.WriteLine("\n===================================");
        }

        public void Run()
        {
            bool isRunning = true;

            while (isRunning)
            {
                DisplayMenu();
                Console.Write("Ваш выбор: ");

                if (int.TryParse(Console.ReadLine(), out int choice))
                {
                    if (choice >= 1 && choice <= _zoo.Aviaries.Count)
                    {
                        DisplayAviaryInfo(_zoo.Aviaries[choice - 1]);
                    }
                    else if (choice == _zoo.Aviaries.Count + 1)
                    {
                        isRunning = false;
                        ShowExitMessage();
                    }
                    else
                    {
                        ShowInvalidChoiceMessage();
                    }
                }
                else
                {
                    ShowInvalidInputMessage();
                }
            }
        }

        private void ShowInvalidChoiceMessage()
        {
            Console.WriteLine("\nНеверный выбор. Пожалуйста, выберите номер из меню.");
            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        private void ShowInvalidInputMessage()
        {
            Console.WriteLine("\nПожалуйста, введите число.");
            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        private void ShowExitMessage()
        {
            Console.Clear();
            Console.WriteLine("Спасибо за посещение нашего зоопарка!");
            Console.WriteLine("До свидания!");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            ZooApplication app = new ZooApplication();
            app.Run();
        }
    }
}