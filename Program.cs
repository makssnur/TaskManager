using System;

namespace TaskManager
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(" УПРАВЛЕНИЕ ЗАДАЧАМИ \n");
            var app = new TaskManagerApp();

            // Примеры задач для демонстрации
            app.AddTask("Купить продукты");
            app.AddTask("Сделать ДЗ");
            app.AddTask("Позвонить маме");

            bool exit = false;
            while (!exit)
            {
                app.ShowTasks();
                Console.WriteLine("1 - Добавить | 2 - Выполнить | 3 - Удалить");
                Console.WriteLine("4 - Отменить | 5 - Повторить | 0 - Выход");
                Console.Write("Выбери: ");

                string choice = Console.ReadLine();
                if (choice == "1")
                {
                    Console.Write("Название: ");
                    string name = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(name)) app.AddTask(name);
                }
                else if (choice == "2")
                {
                    Console.Write("Номер задачи: ");
                    if (int.TryParse(Console.ReadLine(), out int num)) app.CompleteTask(num - 1);
                }
                else if (choice == "3")
                {
                    Console.Write("Номер задачи: ");
                    if (int.TryParse(Console.ReadLine(), out int num)) app.DeleteTask(num - 1);
                }
                else if (choice == "4") app.Undo();
                else if (choice == "5") app.Redo();
                else if (choice == "0") exit = true;
                else Console.WriteLine(" Неверный выбор");

                Console.WriteLine("\nНажми любую клавишу...");
                Console.ReadKey();
                Console.Clear();
            }
            Console.WriteLine("До свидания!");
        }
    }
}
//Готово
