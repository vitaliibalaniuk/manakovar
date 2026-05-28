using ManagementKovare.Game.Tasks;

namespace ManagementKovare.Game.NPC
{
    public class NPCCharacter
    {
        public string Name { get; set; }
        public bool IsBusy { get; set; }

        public NPCCharacter(string name)
        {
            Name = name;
            IsBusy = false;
        }

        public void AssignTask()
        {
            IsBusy = true;
        }

        public void CompleteTask()
        {
            IsBusy = false;
        }

        public TaskBase CurrentTask { get; set; }

    }
}
