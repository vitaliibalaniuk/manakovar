namespace ManagementKovare.Game.Tasks
{
    public class Quest
    {
        public string Title { get; }
        public string Description { get; }
        public bool IsCompleted { get; set; }

        public Quest(string title, string description)
        {
            Title = title;
            Description = description;
            IsCompleted = false;
        }
    }
}