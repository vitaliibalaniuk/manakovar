namespace ManagementKovare.Game.Core
{
    public class Material
    {
        public string Name { get; set; }
        public int Quantity { get; set; }
        public int BasePrice { get; set; }

        public Material(string name, int quantity, int basePrice)
        {
            Name = name;
            Quantity = quantity;
            BasePrice = basePrice;
        }
    }
}
