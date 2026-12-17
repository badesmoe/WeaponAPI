using WeaponAPI.Models; 

namespace WeaponAPI.Repositories
{
    public class WeaponsRepository
    {
        private readonly List<Weapon> _weapons;
        private int _nextId;
        public WeaponsRepository()
        {
            _weapons = new List<Weapon>();
            _nextId = 1;
        }
        public IEnumerable<Weapon> GetAll()
        {
            return new List<Weapon>(_weapons);
        }
        public Weapon? GetById(int id)
        {
            return _weapons.FirstOrDefault(w => w.Id == id);
        }
        public Weapon Add(Weapon weapon)
        {
            weapon.Id = _nextId++;
            _weapons.Add(weapon);
            return weapon;
        }
        public Weapon? Update(int id, string? name, int? damage, int? range)
        {
            var weapon = GetById(id);
            if (weapon == null)
            {
                return null;
            }
            weapon.Name = name ?? weapon.Name;
            weapon.Damage = damage ?? weapon.Damage;
            weapon.Range = range ?? weapon.Range;
            return weapon;
        }
        public Weapon? DeleteWeapon(int id)
        {
            var weapon = GetById(id);
            if (weapon == null)
            {
                return null;
            }
            _weapons.Remove(weapon);
            return weapon;
        }
    }
}
