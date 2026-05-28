using ManagementKovare.Game.NPC;

namespace ManagementKovare.Game.Tasks
{
    public abstract class TaskBase
    {
        public string Name { get; set; }
        public bool IsCompleted { get; set; }

        public TaskBase(string name)
        {
            Name = name;
            IsCompleted = false;
        }

        public abstract void Execute(NPCCharacter npc);
    }
}
