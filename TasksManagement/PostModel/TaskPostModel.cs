namespace TasksManagement.PostModel
{
    public class TaskPostModel
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public string Description { get; set; }
        public DateTime Deadline { get; set; }
        public int SubjectId { get; set; }
    }
}
