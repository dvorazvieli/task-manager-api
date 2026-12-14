using System.ComponentModel.DataAnnotations;

namespace TasksManagement.core.Models
{
    public class TaskItem
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Description { get; set; }
        public DateTime Deadline { get; set; } 
        public int SubjectId { get; set; }
        public Subject? Subject { get; set; }
    }
}
