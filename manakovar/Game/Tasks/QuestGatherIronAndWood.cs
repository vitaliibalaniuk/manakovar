using ManagementKovare.Game.NPC;

namespace ManagementKovare.Game.Tasks
{
    public class QuestGatherIronAndWood : TaskBase
    {
        public QuestGatherIronAndWood() : base("Dobycha resursov") { }

        public override void Execute(NPCCharacter npc)
        {
            npc.AssignTask();
            // Моментальное выполнение
            IsCompleted = true;
            npc.CompleteTask();
        }
    }
}
