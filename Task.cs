using System;

namespace TaskManager
{
    public class Task
    {
        public string Name { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; }

        public Task(string name)
        {
            Name = name;
            IsCompleted = false;
            CreatedAt = DateTime.Now;
        }

        public void Complete() => IsCompleted = true;
        public void Uncomplete() => IsCompleted = false;

        public override string ToString()
        {
            string status = IsCompleted ? "[✓]" : "[ ]";
            return $"{status} {Name}";
        }
    }
}