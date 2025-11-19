using System;
using System.Text;

namespace LabWork16
{
    // ============================================================
    // 1. АБСТРАКТНІ ПРОДУКТИ (Interfaces)
    // ============================================================

    // Інтерфейс для сімейства чотирикутників
    public interface IQuadrilateral
    {
        void ShowInfo();
        double CalculateArea(); // Приклад методу
    }

    // Інтерфейс для сімейства п'ятикутників
    public interface IPentagon
    {
        void ShowInfo();
        bool CheckConvexity(); // Приклад методу
    }

    // ============================================================
    // 2. КОНКРЕТНІ ПРОДУКТИ (Concrete Products)
    // ============================================================

    // --- Сімейство ОПУКЛИХ (Convex) фігур ---

    public class ConvexQuadrilateral : IQuadrilateral
    {
        public void ShowInfo()
        {
            Console.WriteLine("-> Фігура: Опуклий чотирикутник (Convex Quadrilateral).");
            Console.WriteLine("   Властивість: Усі внутрішні кути менші за 180 градусів.");
        }

        public double CalculateArea()
        {
            return 100.0; // Умовне значення для прикладу
        }
    }

    public class ConvexPentagon : IPentagon
    {
        public void ShowInfo()
        {
            Console.WriteLine("-> Фігура: Опуклий п'ятикутник (Convex Pentagon).");
            Console.WriteLine("   Властивість: Діагоналі лежать всередині фігури.");
        }

        public bool CheckConvexity()
        {
            return true;
        }
    }

    // --- Сімейство НЕОПУКЛИХ (Non-Convex / Concave) фігур ---

    public class NonConvexQuadrilateral : IQuadrilateral
    {
        public void ShowInfo()
        {
            Console.WriteLine("-> Фігура: Неопуклий чотирикутник (Non-Convex Quadrilateral).");
            Console.WriteLine("   Властивість: Має хоча б один кут більше 180 градусів.");
        }

        public double CalculateArea()
        {
            return 85.5; // Умовне значення
        }
    }

    public class NonConvexPentagon : IPentagon
    {
        public void ShowInfo()
        {
            Console.WriteLine("-> Фігура: Неопуклий п'ятикутник (Non-Convex Pentagon).");
            Console.WriteLine("   Властивість: Одна з діагоналей проходить ззовні фігури.");
        }

        public bool CheckConvexity()
        {
            return false;
        }
    }

    // ============================================================
    // 3. АБСТРАКТНА ФАБРИКА (Abstract Factory Interface)
    // ============================================================

    public interface IPolygonFactory
    {
        // Фабричні методи для створення абстрактних продуктів
        IQuadrilateral CreateQuadrilateral();
        IPentagon CreatePentagon();
    }

    // ============================================================
    // 4. КОНКРЕТНІ ФАБРИКИ (Concrete Factories)
    // ============================================================

    // Фабрика для створення сімейства ОПУКЛИХ багатокутників
    public class ConvexPolygonFactory : IPolygonFactory
    {
        public IQuadrilateral CreateQuadrilateral()
        {
            return new ConvexQuadrilateral();
        }

        public IPentagon CreatePentagon()
        {
            return new ConvexPentagon();
        }
    }

    // Фабрика для створення сімейства НЕОПУКЛИХ багатокутників
    public class NonConvexPolygonFactory : IPolygonFactory
    {
        public IQuadrilateral CreateQuadrilateral()
        {
            return new NonConvexQuadrilateral();
        }

        public IPentagon CreatePentagon()
        {
            return new NonConvexPentagon();
        }
    }

    // ============================================================
    // 5. КЛІЄНТСЬКИЙ КОД (Client)
    // ============================================================

    public class GeometryApp
    {
        private readonly IQuadrilateral _quadrilateral;
        private readonly IPentagon _pentagon;

        // Клієнт приймає фабрику через конструктор (Dependency Injection)
        // Він не знає, яка саме фабрика прийшла (опукла чи неопукла)
        public GeometryApp(IPolygonFactory factory)
        {
            _quadrilateral = factory.CreateQuadrilateral();
            _pentagon = factory.CreatePentagon();
        }

        public void Demonstrate()
        {
            Console.WriteLine("\n--- Демонстрація створених фігур ---");
            _quadrilateral.ShowInfo();
            _pentagon.ShowInfo();
            
            Console.WriteLine($"   Перевірка опуклості п'ятикутника: {_pentagon.CheckConvexity()}");
        }
    }

    // ============================================================
    // MAIN PROGRAM
    // ============================================================

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("Патерн Абстрактна Фабрика: Багатокутники\n");

            // Сценарій 1: Клієнт хоче працювати з опуклими фігурами
            Console.WriteLine("1. Використання ConvexPolygonFactory:");
            IPolygonFactory convexFactory = new ConvexPolygonFactory();
            GeometryApp app1 = new GeometryApp(convexFactory);
            app1.Demonstrate();

            Console.WriteLine(new string('-', 40));

            // Сценарій 2: Клієнт хоче працювати з неопуклими фігурами
            Console.WriteLine("2. Використання NonConvexPolygonFactory:");
            IPolygonFactory nonConvexFactory = new NonConvexPolygonFactory();
            GeometryApp app2 = new GeometryApp(nonConvexFactory);
            app2.Demonstrate();

            Console.WriteLine("\nНатисніть Enter для завершення...");
            Console.ReadLine();
        }
    }
}
