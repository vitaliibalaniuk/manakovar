using System.Collections.Generic;

namespace ManagementKovare.Game.Core
{
    public class Blacksmith
    {
        public string Name { get; set; }
        public List<Material> Inventory { get; set; } = new();
        public int Gold { get; set; } = 100;

        public Blacksmith(string name)
        {
            Name = name;
        }
        public bool PayGold(int amount)
        {
            if (Gold >= amount)
            {
                Gold -= amount;
                return true;
            }
            return false;
        }


        public void AddMaterial(Material material)
        {
            var existing = Inventory.Find(m => m.Name == material.Name);
            if (existing != null)
                existing.Quantity += material.Quantity;
            else
                Inventory.Add(material);
        }

        public bool SpendGold(int amount)
        {
            if (Gold >= amount)
            {
                Gold -= amount;
                return true;
            }
            return false;
        }

        public void EarnGold(int amount)
        {
            Gold += amount;
        }
    }
}
