// Controllers/UsuariosController.cs
using Microsoft.AspNetCore.Mvc;
using CrudUsuariosAPI.Models;
using CrudUsuariosAPI.Repositories;

namespace CrudUsuariosAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly UsuarioRepository _usuarioRepo;

        public UsuariosController(UsuarioRepository usuarioRepo)
        {
            _usuarioRepo = usuarioRepo;
        }

        // GET: api/usuarios
        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<Usuario>>>> GetTodos()
        {
            try
            {
                var usuarios = await _usuarioRepo.ObtenerTodos();
                return Ok(new ApiResponse<List<Usuario>>
                {
                    Success = true,
                    Message = "Usuarios obtenidos exitosamente",
                    Data = usuarios
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<List<Usuario>>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                });
            }
        }

        // GET: api/usuarios/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<Usuario>>> GetById(int id)
        {
            try
            {
                var usuario = await _usuarioRepo.ObtenerPorId(id);
                
                if (usuario == null)
                {
                    return NotFound(new ApiResponse<Usuario>
                    {
                        Success = false,
                        Message = $"Usuario con ID {id} no encontrado"
                    });
                }

                return Ok(new ApiResponse<Usuario>
                {
                    Success = true,
                    Message = "Usuario encontrado",
                    Data = usuario
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<Usuario>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                });
            }
        }

        // POST: api/usuarios
        [HttpPost]
        public async Task<ActionResult<ApiResponse<int>>> Crear([FromBody] CrearUsuarioDto dto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.Nombre) || 
                    string.IsNullOrWhiteSpace(dto.Email) || 
                    string.IsNullOrWhiteSpace(dto.Password))
                {
                    return BadRequest(new ApiResponse<int>
                    {
                        Success = false,
                        Message = "Nombre, email y password son obligatorios"
                    });
                }

                if (await _usuarioRepo.ExisteEmail(dto.Email))
                {
                    return BadRequest(new ApiResponse<int>
                    {
                        Success = false,
                        Message = "El email ya está registrado"
                    });
                }

                var usuario = new Usuario
                {
                    Nombre = dto.Nombre,
                    Email = dto.Email,
                    Password = dto.Password
                };

                int userId = await _usuarioRepo.CrearUsuario(usuario, dto.RolesIds);

                return CreatedAtAction(nameof(GetById), new { id = userId }, new ApiResponse<int>
                {
                    Success = true,
                    Message = "Usuario creado exitosamente",
                    Data = userId
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<int>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                });
            }
        }

        // PUT: api/usuarios/5
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> Actualizar(int id, [FromBody] ActualizarUsuarioDto dto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.Nombre) || string.IsNullOrWhiteSpace(dto.Email))
                {
                    return BadRequest(new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Nombre y email son obligatorios"
                    });
                }

                var usuario = await _usuarioRepo.ObtenerPorId(id);
                if (usuario == null)
                {
                    return NotFound(new ApiResponse<bool>
                    {
                        Success = false,
                        Message = $"Usuario con ID {id} no encontrado"
                    });
                }

                bool actualizado = await _usuarioRepo.ActualizarUsuario(id, dto);

                return Ok(new ApiResponse<bool>
                {
                    Success = true,
                    Message = "Usuario actualizado exitosamente",
                    Data = actualizado
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<bool>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                });
            }
        }

        // PUT: api/usuarios/5/roles
        [HttpPut("{id}/roles")]
        public async Task<ActionResult<ApiResponse<bool>>> ActualizarRoles(int id, [FromBody] ActualizarRolesDto dto)
        {
            try
            {
                var usuario = await _usuarioRepo.ObtenerPorId(id);
                if (usuario == null)
                {
                    return NotFound(new ApiResponse<bool>
                    {
                        Success = false,
                        Message = $"Usuario con ID {id} no encontrado"
                    });
                }

                bool actualizado = await _usuarioRepo.ActualizarRoles(id, dto.RolesIds);

                return Ok(new ApiResponse<bool>
                {
                    Success = true,
                    Message = "Roles actualizados exitosamente",
                    Data = actualizado
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<bool>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                });
            }
        }

        // DELETE: api/usuarios/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> Eliminar(int id)
        {
            try
            {
                var usuario = await _usuarioRepo.ObtenerPorId(id);
                if (usuario == null)
                {
                    return NotFound(new ApiResponse<bool>
                    {
                        Success = false,
                        Message = $"Usuario con ID {id} no encontrado"
                    });
                }

                bool eliminado = await _usuarioRepo.EliminarUsuario(id);

                return Ok(new ApiResponse<bool>
                {
                    Success = true,
                    Message = "Usuario eliminado exitosamente",
                    Data = eliminado
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<bool>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                });
            }
        }
    }
}