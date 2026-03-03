using LSC.PersonalNotes.Application.DTOs;
using LSC.PersonalNotes.Application.Interfaces;
using LSC.PersonalNotes.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LSC.PersonalNotes.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserProfilesController : ControllerBase
    {
        private readonly INoteAppService _service;
        private readonly IUserClaims userClaims;

        public UserProfilesController(INoteAppService service, IUserClaims userClaims)
        {
            _service = service;
            this.userClaims = userClaims;
        }

        [HttpGet]
        public async Task<IActionResult> GetUserProfiles()
        {
            var userModel = userClaims.GetUserInfo();
            var users = await _service.GetUserProfileByEmailIdAsync(userModel.Email);
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _service.GetUserProfileByIdAsync(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser()
        {
            var userModel = userClaims.GetUserInfo();
            CreateUserProfileDto? dto = new CreateUserProfileDto()
            {
                 Email = userModel.Email,
                 DisplayName = userModel.DisplayName,
                 FirstName = Convert.ToString(userModel.FirstName) ?? "",
                 LastName = Convert.ToString(userModel.LastName)??"",
                 AdObjId = userModel.AdObjId
            };
            var userinfo = await _service.GetUserProfileByEmailIdAsync(userModel.Email);
            if (userinfo != null)
                return Ok(userinfo);

            var created = await _service.CreateUserProfileAsync(dto);
            return Ok(created);
            //CreatedAtAction(nameof(GetUserById), new { id = created.UserId }, created);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserProfileDto dto)
        {
            var success = await _service.UpdateUserProfileAsync(id, dto);
            if (!success) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var success = await _service.DeleteUserProfileAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
