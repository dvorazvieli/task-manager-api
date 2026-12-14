using System.ComponentModel.DataAnnotations;

namespace TasksManagement.core.Models
{
    public class Subject
    {
        [Key]
        public int Id { get; set; }
        public string SubjectName { get; set; }
        public string Day { get; set; }
    }
}
