using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using WebApplication3.Services;
using RouteAttribute = Microsoft.AspNetCore.Components.RouteAttribute;

namespace WebApplication3.Controllers
{
    [Route("api/prescriptions")]
    [ApiController]
    public class PrescriptionController : ControllerBase
    {
        private readonly IDbService _dbService;

        public PrescriptionController(IDbService dbService)
        {
            _dbService = dbService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPrescriptionWithMedicamentsAsync(int id) 
        {
            try
            {
                var result = await _dbService.GetPrescriptionWithMedicamentsAsync(id);

                return Ok(result);
            }
            catch (Exception ex)
            {
                string errorMessage = "Couldn't find data. More info : " + ex.Message;
                return NotFound(errorMessage);
            }
        }
    }
}
