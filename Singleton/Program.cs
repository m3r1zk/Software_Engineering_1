using System;
using System.Collections.Generic;

namespace SingletonPattern
{
    public class SingletonPattern
    {
        public static void Main(string[] args)
        {
            var offbuilding = Building.GetInstance();

            offbuilding.CallElevator(7);
            offbuilding.CallElevator(3);
            offbuilding.CallElevator(52);
        }
    }

    public class Building
    {
        private static Building _building;

        private Elevator _elevator;
        private List<Floor> _floors;

        public static Building GetInstance()
        {
            if (_building == null)
            {
                _building = new Building();
            }
            return _building;
        }
        private Building()
        {
            Console.WriteLine("Создано новое здание");
            _elevator = Elevator.GetElevator();
            _floors = new List<Floor>();
            SetFloors();
        }


        private void SetFloors()
        {
            for (int i = 1; i <= 10; i++)
            {
                _floors.Add(new Floor(i));
            }
        }

        public void CallElevator(int floorNumber)
        {
            if (floorNumber < 1 || floorNumber > _floors.Count)
            {
                Console.WriteLine($"Этаж {floorNumber} отсутствует в здании");
                return;
            }

            _elevator.MoveFloor(floorNumber, _floors[floorNumber - 1]);
        }
    }

    public struct Floor
    {
        public int Number { get; }
        public string RoomA { get; }
        public string RoomB { get; }

        public Floor(int number)
        {
            Number = number;
            RoomA = $"Комната {number}A";
            RoomB = $"Комната {number}B";
        }

        public void Rooms()
        {
            Console.WriteLine($"На этаже {Number}: {RoomA}, {RoomB}");
        }
    }
    public class Elevator
    {
        private static Elevator _elevator;
        private int _currentFloor;

        public static Elevator GetElevator()
        {
            if (_elevator == null)
            {
                _elevator = new Elevator();
            }
            return _elevator;
        }

        private Elevator()
        {
            _currentFloor = 1;
            Console.WriteLine("Лифт установлен на 1 этаже");
        }

        public void MoveFloor(int destFloor, Floor floor)
        {
            if (destFloor == _currentFloor)
            {
                Console.WriteLine($"Лифт уже на {_currentFloor} этаже");
                floor.Rooms();
                return;
            }

            Console.WriteLine($"Лифт отправляется с {_currentFloor} на {destFloor} этаж");

            if (destFloor > _currentFloor)
            {
                Console.WriteLine("Движение лифта вверх");
            }
            else
            {
                Console.WriteLine("Движение лифта вниз");
            }

            _currentFloor = destFloor;
            Console.WriteLine($"Лифт прибыл на {_currentFloor} этаж");
            floor.Rooms();
            Console.WriteLine();
        }
    }
}

