namespace WeaponAPI.Models
{
    public class Weapon
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Damage { get; set; }
        public int Range { get; set; }

        public Weapon(string name, int damage, int range)
        {
            Name = name;
            Damage = damage;
            Range = range;
        }
        public Weapon() { }

        public override string ToString()
        {
            return "Weapon: " + Name + ", Damage: " + Damage + ", Range: " + Range;
        }
    }
}
