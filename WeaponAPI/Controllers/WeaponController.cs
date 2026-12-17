using Microsoft.AspNetCore.Mvc;
using WeaponAPI.Repositories;
using WeaponAPI.Models;

namespace WeaponAPI.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class WeaponController : ControllerBase
    {
        private readonly WeaponsRepository _weaponsRepository;
        public WeaponController(WeaponsRepository weaponsRepository)
        {
            _weaponsRepository = weaponsRepository;
        }

        [HttpGet]
        public IEnumerable<Weapon> GetAll()
        {
            return _weaponsRepository.GetAll();
        }

        [HttpGet("{id}")]
        public ActionResult GetById(int id)
        {
            var weapon = _weaponsRepository.GetById(id);
            if (weapon == null)
            {
                return NotFound();
            }
            return Ok(weapon);
        }

        [HttpPost]
        public ActionResult Add(Weapon weapon)
        {
            _weaponsRepository.Add(weapon);
            return Ok(weapon);
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id)
        {
            var weapon = _weaponsRepository.Update(id);
            if (weapon == null)
            {
                return NotFound();
            }
            return Ok(weapon);
        }
    }
}
