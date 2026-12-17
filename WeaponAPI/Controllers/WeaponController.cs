using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using WeaponAPI.Models;
using WeaponAPI.Repositories;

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
        public ActionResult<IEnumerable<Weapon>> GetAll()
        {
            return Ok(_weaponsRepository.GetAll());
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

        [EnableCors("AdminFrontend")]
        [Authorize(Roles = nameof(Role.Admin))] //HUSK: nameof laver en string af navnet på enumet.
        [HttpPost]
        public ActionResult Add(Weapon weapon)
        {
            _weaponsRepository.Add(weapon);
            return Ok(weapon);
        }

        [EnableCors("AdminFrontend")]
        [Authorize(Roles = nameof(Role.Admin))] //HUSK: nameof laver en string af navnet på enumet.
        [HttpPut("{id}")]
        public ActionResult Update(int id, [FromBody] Weapon weapon)
        {
            var updatedWeapon = _weaponsRepository.Update(id, weapon.Name, weapon.Damage, weapon.Range);
            if (updatedWeapon == null)
            {
                return NotFound();
            }
            return Ok(updatedWeapon);
        }
    }
}
