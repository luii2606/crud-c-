// Controllers/RolesController.cs
using Microsoft.AspNetCore.Mvc;
using CrudUsuariosAPI.Models;
using CrudUsuariosAPI.Repositories;

namespace CrudUsuariosAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RolesController : ControllerBase
    {
        private readonly RolRepository _rolRepo;

        public RolesController(RolRepository rolRepo)
        {
            _rolRepo = rolRepo;
        }

        // GET: api/roles
        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<Rol>>>> GetTodos()
        {
            try
            {
                var roles = await _rolRepo.ObtenerTodos();
                return Ok(new ApiResponse<List<Rol>>
                {
                    Success = true,
                    Message = "Roles obtenidos exitosamente",
                    Data = roles
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<List<Rol>>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                });
            }
        }

        // GET: api/roles/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<Rol>>> GetById(int id)
        {
            try
            {
                var rol = await _rolRepo.ObtenerPorId(id);
                
                if (rol == null)
                {
                    return NotFound(new ApiResponse<Rol>
                    {
                        Success = false,
                        Message = $"Rol con ID {id} no encontrado"
                    });
                }

                return Ok(new ApiResponse<Rol>
                {
                    Success = true,
                    Message = "Rol encontrado",
                    Data = rol
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<Rol>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                });
            }
        }
    }
}