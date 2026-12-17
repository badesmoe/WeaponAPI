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
            var kopi = _weapons;
            return kopi;
        }
        public Weapon? GetById(int id)
        {
            return _weapons.FirstOrDefault(w => w.Id == id);
        }
        public void Add(Weapon weapon)
        {
            weapon.Id = _nextId++;
            _weapons.Add(weapon);
        }
        public Weapon? Update(int id)
        {
            var weapon = GetById(id);
            if (weapon == null)
            {
                return null;
            }
            weapon.Name = weapon.Name;
            weapon.Damage = weapon.Damage;
            weapon.Range = weapon.Range;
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
