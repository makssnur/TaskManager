using System;
using System.Collections.Generic;

namespace TaskManager
{
    public interface ICommand
    {
        void Execute();
        void Undo();
        string GetDescription();
    }

    public class AddTaskCommand : ICommand
    {
        private List<Task> _tasks;
        private Task _task;

        public AddTaskCommand(List<Task> tasks, Task task)
        {
            _tasks = tasks;
            _task = task;
        }

        public void Execute() => _tasks.Add(_task);
        public void Undo() => _tasks.Remove(_task);
        public string GetDescription() => $"Добавлена задача: {_task.Name}";
    }

    public class CompleteTaskCommand : ICommand
    {
        private List<Task> _tasks;
        private int _index;
        private bool _wasCompleted;

        public CompleteTaskCommand(List<Task> tasks, int index)
        {
            _tasks = tasks;
            _index = index;
        }

        public void Execute()
        {
            if (_index < _tasks.Count)
            {
                _wasCompleted = _tasks[_index].IsCompleted;
                _tasks[_index].Complete();
            }
        }

        public void Undo()
        {
            if (_index < _tasks.Count && !_wasCompleted)
                _tasks[_index].Uncomplete();
        }

        public string GetDescription() => $"Выполнена задача: {_tasks[_index].Name}";
    }

    public class DeleteTaskCommand : ICommand
    {
        private List<Task> _tasks;
        private int _index;
        private Task _deletedTask;

        public DeleteTaskCommand(List<Task> tasks, int index)
        {
            _tasks = tasks;
            _index = index;
        }

        public void Execute()
        {
            if (_index < _tasks.Count)
            {
                _deletedTask = _tasks[_index];
                _tasks.RemoveAt(_index);
            }
        }

        public void Undo()
        {
            if (_deletedTask != null)
                _tasks.Insert(_index, _deletedTask);
        }

        public string GetDescription() => $"Удалена задача: {_deletedTask?.Name}";
    }
}