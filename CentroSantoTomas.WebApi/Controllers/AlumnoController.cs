using CentroSantoTomas.Application.Dtos.Alumno;
using CentroSantoTomas.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CentroSantoTomas.WebApi.Controllers
{

	[ApiController]
	[Route("api/[controller]")]
	public class AlumnoController(IAlumnoService alumnoService) : Controller
	{
		[HttpGet]
		public async Task<ActionResult<IEnumerable<AlumnoDto>>> GetAllAlumnos()
		{
			var alumnos = await alumnoService.GetAllAlumnosAsync();
			return Ok(alumnos);
		}

		[HttpGet("{id:int}")]
		public async Task<ActionResult<AlumnoDto>> GetAlumnoById(int id)
		{
			var alumno = await alumnoService.GetAlumnoByIdAsync(id);
			if (alumno == null)
			{
				return NotFound();
			}
			return Ok(alumno);
		}

		[HttpPost]
		public async Task<ActionResult<AlumnoDto>> CreateAlumno(AlumnoCreateDto alumnoDto)
		{
			var createdAlumno = await alumnoService.CreateAlumnoAsync(alumnoDto);
			return CreatedAtAction(nameof(GetAlumnoById), new { id = createdAlumno.IdAlumno }, createdAlumno);
		}

		[HttpPut("{id:int}")]
		public async Task<ActionResult> UpdateAlumno(int id, AlumnoUpdateDto alumnoUpdateDto)
		{
			var updated = await alumnoService.UpdateAlumnoAsync(id, alumnoUpdateDto);
			if (!updated)
			{
				return NotFound();
			}
			return NoContent();
		}

		[HttpDelete("{id}")]
		public async Task<ActionResult> DeleteAlumno(int id)
		{
			var deleted = await alumnoService.DeleteAlumnoAsync(id);
			if (!deleted)
			{
				return NotFound();
			}
			return NoContent();
		}
	}
}
