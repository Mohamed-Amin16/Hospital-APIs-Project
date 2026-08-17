using Application.DTOs.Doctor;
using Application.DTOs.Employee;
using Application.Interfaces;
using Domain.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class AssistantsController : ControllerBase
{
    private readonly IAssistantService _assistantService;

    public AssistantsController(IAssistantService assistantService)
    {
        _assistantService = assistantService;
    }

    [HttpPatch("doctors/{doctorId}/assign")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<bool>>> AssignAssistant(int doctorId, int EmpId)
    {
        var result = await _assistantService.AssignAssistantToDoctorAsync(doctorId, EmpId);

        if (!result)
        {
            return NotFound(new ApiResponse<bool>("Doctor or Employee not found, or update failed.", 404, false));
        }

        return Ok(new ApiResponse<bool>(true, "Assistant assigned successfully to the doctor.", 200, true));
    }

    [HttpDelete("doctors/{doctorId}/remove")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<bool>>> RemoveAssistant(int doctorId)
    {
        var result = await _assistantService.RemoveAssistantFromDoctorAsync(doctorId);

        if (!result)
        {
            return NotFound(new ApiResponse<bool>("Doctor not found or update failed.", 404, false));
        }

        return Ok(new ApiResponse<bool>(true, "Assistant removed from the doctor successfully.", 200, true));
    }

    [HttpGet("{employeeId}/doctors")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<DoctorDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<DoctorDto>>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<DoctorDto>>>> GetDoctorsByAssistant(int employeeId)
    {
        var doctors = await _assistantService.GetDoctorsByAssistantAsync(employeeId);

        if (doctors == null)
        {
            return NotFound(new ApiResponse<IReadOnlyList<DoctorDto>>("Assistant not found.", 404, false));
        }

        return Ok(new ApiResponse<IReadOnlyList<DoctorDto>>(doctors, "Doctors retrieved successfully.", 200, true));
    }

    [HttpGet("assistants-list")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<EmployeeAssist>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<EmployeeAssist>>>> GetAssistantsList()
    {
        var assistants = await _assistantService.GetEmployeesByRoleAssistantAsync();

        return Ok(new ApiResponse<IReadOnlyList<EmployeeAssist>>(assistants, "Assistants retrieved successfully.", 200, true));
    }
    [HttpGet("doctors-filter")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<DoctorWithAssistantDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<DoctorWithAssistantDto>>>> GetAllDoctorsWithFilter([FromQuery] bool? hasAssistant)
    {
        var doctors = await _assistantService.GetAllDoctorsWithFilterAsync(hasAssistant);

        return Ok(new ApiResponse<IReadOnlyList<DoctorWithAssistantDto>>(doctors, "Doctors retrieved successfully.", 200, true));
    }
}