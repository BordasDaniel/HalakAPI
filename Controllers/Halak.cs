using HalakAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HalakAPI.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class HalakController : ControllerBase
    {

        [HttpGet("FajMeretTo")]
        public IActionResult FajMeretTo()
        {
            try
            {
                using (var context = new HalakContext())
                {

                    List<HalDTO>? halakDTOList = [.. context.Halaks.Select(hal => new HalDTO
                    {
                        Faj = hal.Faj,
                        MeretCm = hal.MeretCm,
                        ToId = hal.ToId != null ? hal.ToId : null,
                        ToNev = hal.To != null ? hal.To.Nev : null
                    })];
                    return StatusCode(200, halakDTOList);
                }

            }
            catch (Exception e)
            {
                return StatusCode(400, e.Message);
            }
        }

        [HttpPost()]
        public IActionResult PostHal(Halak hal)
        {
            try
            {
                using (var context = new HalakContext())
                {
                    if (hal == null) return StatusCode(400, "Üres objektum nem rögzíthető");
                    context.Halaks.Add(hal);
                    context.SaveChanges();
                    return StatusCode(200, "Sikeres rögzítés");
                }

            }
            catch (Exception e)
            {
                return StatusCode(400, e.Message);
            }
        }

        [HttpPut()]
        public async Task<IActionResult> PutHal(Halak hal)
        {
            try
            {
                using (var context = new HalakContext())
                {
                    if (!context.Halaks.Any(h => h.Id == hal.Id)) return StatusCode(404, "Nincs ilyen azonosítójú hal");
                    context.Halaks.Update(hal);
                    await context.SaveChangesAsync();
                    return StatusCode(200, "Sikeres módosítás");

                }

            }
            catch (Exception e)
            {
                return StatusCode(400, e.Message);
            }
        }


        [HttpDelete()]
        public async Task<IActionResult> DeleteHal(int id)
        {
            try
            {
                using (var context = new HalakContext())
                {
                    Halak? hal = context.Halaks.FirstOrDefault(h => h.Id == id);
                    if (hal == null) return StatusCode(400, "Nincs ilyen azonosítójú hal!");
                    context.Halaks.Remove(hal);
                    await context.SaveChangesAsync();
                    return StatusCode(200, "Sikeres törlés");
                }

            }
            catch (Exception e)
            {
                return StatusCode(400, e.Message);
            }
        }
    }
}
