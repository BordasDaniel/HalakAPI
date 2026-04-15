using HalakAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HalakAPI.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class HorgaszokController : ControllerBase
    {
        [HttpGet("All")]
        public IActionResult GetAll()
        {
            try
            {
                using (var context = new HalakContext())
                {
                    var horgaszok = context.Horgaszoks.ToList();
                    return StatusCode(200, horgaszok);
                }

            } catch (Exception e)
            {
                return StatusCode(400, e.Message);
            }
        }

        [HttpGet("ById/{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                using (var context = new HalakContext())
                {
                    Horgaszok? horgasz = context.Horgaszoks.FirstOrDefault(h => h.Id == id);
                    if (horgasz == null) return NotFound("Nincs ilyen azonosítójú horgász!");
                    return StatusCode(200, horgasz);
                }

            }
            catch (Exception e)
            {
                return StatusCode(400, e.Message);
            }
        }

      
}

}
