using System;
using System.Collections.Generic;

namespace FactoryMethod
{
    public abstract class Shape : ICloneable
    {
        public abstract string NameShape { get; }
        public abstract int CellsСount { get; }

        public string Name { get; set; }

        public string ShapeType
        {
            get { return CellsСount > 4 ? "Супер-фигура" : "Обычная фигура"; }
        }
        public abstract object Clone();

        public void Printinf()
        {
            Console.WriteLine($"{Name} ({NameShape} (Количество клеток: {CellsСount}) - {ShapeType}");
        }
    }




    public class Square : Shape
    {
        public override int CellsСount => 4;
        public override string NameShape => "Квадрат";

        public override object Clone()
        {
            return new Square() { Name = this.Name };
        }
    }

    public class Line : Shape
    {
        public override int CellsСount => 4;

        public override string NameShape => "Линия";

        public override object Clone()
        {
            return new Line() { Name = this.Name };
        }
    }

    public class Cross : Shape
    {
        public override int CellsСount => 5;
        public override string NameShape => "Крест";

        public override object Clone()
        {
            return new Cross() { Name = this.Name };
        }
    }
    public class SuperLine : Shape
    {
        public override int CellsСount => 6;

        public override string NameShape => "Супер-линия";

        public override object Clone()
        {
            return new SuperLine() { Name = this.Name };
        }
    }

    public class ShapeFactory
    {
        private readonly List<Shape> prototypes;
        private readonly Random random;

        public ShapeFactory()
        {
            random = new Random();
            prototypes = new List<Shape>
        {
            new Line() {Name = "Линия"},
            new Square() {Name = "Квадрат"},
            new Cross() {Name = "Крест"},
            new SuperLine() {Name = "Супер-линия"}
        };
        }

        public Shape GenerationShape()
        {
            int index = random.Next(prototypes.Count);
            return (Shape)prototypes[index].Clone();
        }
    }

    internal class FactoryMethodPatternPrototype
    {
        static void Main(string[] args)
        {
            ShapeFactory factory = new ShapeFactory();

            for (int i = 0; i < 3; i++)
            {
                Shape shape = factory.GenerationShape();
                Shape clnfigure = (Shape)shape.Clone();

                Console.WriteLine("Оригинал фигуры:");
                shape.Printinf();

                Console.WriteLine("Копия фигуры:");
                clnfigure.Printinf();

                Console.WriteLine(new string('=', 75));
            }
        }
    }
}
