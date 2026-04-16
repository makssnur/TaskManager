using System;
using System.Collections.Generic;

namespace TaskManager
{
    public class TaskManagerApp
    {
        private List<Task> _tasks = new List<Task>();
        private Stack<ICommand> _undoStack = new Stack<ICommand>();
        private Stack<ICommand> _redoStack = new Stack<ICommand>();

        public void AddTask(string name)
        {
            var cmd = new AddTaskCommand(_tasks, new Task(name));
            cmd.Execute();
            _undoStack.Push(cmd);
            _redoStack.Clear();
            Console.WriteLine($"✅ Добавлено: {name}");
        }

        public void CompleteTask(int index)
        {
            if (index >= 0 && index < _tasks.Count)
            {
                var cmd = new CompleteTaskCommand(_tasks, index);
                cmd.Execute();
                _undoStack.Push(cmd);
                _redoStack.Clear();
                Console.WriteLine($" Выполнено: {_tasks[index].Name}");
            }
        }

        public void DeleteTask(int index)
        {
            if (index >= 0 && index < _tasks.Count)
            {
                var cmd = new DeleteTaskCommand(_tasks, index);
                cmd.Execute();
                _undoStack.Push(cmd);
                _redoStack.Clear();
                Console.WriteLine($"🗑️ Удалено: {_tasks[index].Name}");
            }
        }

        public void Undo()
        {
            if (_undoStack.Count > 0)
            {
                var cmd = _undoStack.Pop();
                cmd.Undo();
                _redoStack.Push(cmd);
                Console.WriteLine($" Отменено: {cmd.GetDescription()}");
            }
            else Console.WriteLine(" Нечего отменять");
        }

        public void Redo()
        {
            if (_redoStack.Count > 0)
            {
                var cmd = _redoStack.Pop();
                cmd.Execute();
                _undoStack.Push(cmd);
                Console.WriteLine($" Повторено: {cmd.GetDescription()}");
            }
            else Console.WriteLine(" Нечего повторять");
        }

        public void ShowTasks()
        {
            Console.WriteLine("\n СПИСОК ЗАДАЧ ");
            if (_tasks.Count == 0) Console.WriteLine("Задач нет");
            else for (int i = 0; i < _tasks.Count; i++)
                    Console.WriteLine($"{i + 1}. {_tasks[i]}");
            Console.WriteLine("====================\n");
        }
    }
}