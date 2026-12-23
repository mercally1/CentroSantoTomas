using CentroSantoTomas.Application.Dtos.Maestro;
using CentroSantoTomas.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CentroSantoTomas.WebApi.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class MaestroController(IMaestroService maestroService) : Controller
	{
		[HttpGet]
		public async Task<ActionResult<IEnumerable<MaestroDto>>> GetAllMaestros()
		{
			var maestros = await maestroService.GetAllMaestrosAsync();
			return Ok(maestros);
		}

		[HttpGet("{id:int}")]
		public async Task<ActionResult<MaestroDto>> GetMaestroById(int id)
		{
			var maestro = await maestroService.GetMaestroByIdAsync(id);
			if (maestro == null)
			{
				return NotFound();
			}
			return Ok(maestro);
		}

		[HttpPost]
		public async Task<ActionResult<MaestroDto>> CreateMaestro(MaestroCreateDto maestroDto)
		{
			var createdMaestro = await maestroService.CreateMaestroAsync(maestroDto);
			return CreatedAtAction(nameof(GetMaestroById), new { id = createdMaestro.IdMaestro }, createdMaestro);
		}

		[HttpPut("{id:int}")]
		public async Task<ActionResult> UpdateMaestro(int id, MaestroUpdateDto maestroUpdateDto)
		{
			var updated = await maestroService.UpdateMaestroAsync(id, maestroUpdateDto);
			if (!updated)
			{
				return NotFound();
			}
			return NoContent();
		}
			//TODO: revisar el endpoint delete
		[HttpDelete("{id:int}")]
		public async Task<ActionResult> DeleteMaestro(int id)
		{
			var deleted = await maestroService.DeleteMaestroAsync(id);
			if (!deleted)
			{
				return NotFound();
			}
			return NoContent();
		}
	}
}
