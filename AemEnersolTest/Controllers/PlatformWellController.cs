using AemEnersolTest.Interfaces;
using AemEnersolTest.Models.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace AemEnersolTest.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class PlatformWellController : ControllerBase
    {
        private readonly IPlatformWellService _platformWell;

        public PlatformWellController(IPlatformWellService platformWell)
        {
            _platformWell = platformWell ?? throw new ArgumentNullException(nameof(platformWell));
        }

        [HttpPost]
        [ActionName("SyncPlatformWellActual")]
        [Route("SyncPlatformWellActual")]
        public async Task<IActionResult> SyncPlatformWellActual()
        {
            try
            {
                DTOSyncResult result = await _platformWell.SyncPlatformWell(PlatformWellSource.Actual);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message, innerException = ex.InnerException?.Message });
            }
        }

        [HttpPost]
        [ActionName("SyncPlatformWellDummy")]
        [Route("SyncPlatformWellDummy")]
        public async Task<IActionResult> SyncPlatformWellDummy()
        {
            try
            {
                DTOSyncResult result = await _platformWell.SyncPlatformWell(PlatformWellSource.Dummy);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message, innerException = ex.InnerException?.Message });
            }
        }

        [HttpGet]
        [ActionName("GetPlatformWellList")]
        [Route("GetPlatformWellList")]
        public async Task<IActionResult> GetPlatformWellList()
        {
            try
            {
                IEnumerable<DTOPlatformList> result = await _platformWell.GetPlatformWellList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An unknown error has occurred!", innerException = ex.InnerException?.Message });
            }
        }
    }
}
