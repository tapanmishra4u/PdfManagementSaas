using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PdfManagement.Application.Common.Models;
using PdfManagement.Domain.Entities;
using PdfManagement.Domain.Interfaces;

namespace PdfManagement.Api.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [Authorize] // Should be limited to Admins eventually
    public class AuditLogsController : ControllerBase
    {
        private readonly IAuditLogRepository _auditLogRepository;

        public AuditLogsController(IAuditLogRepository auditLogRepository)
        {
            _auditLogRepository = auditLogRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetRecentLogs([FromQuery] int count = 50)
        {
            var logs = await _auditLogRepository.GetRecentLogsAsync(count);
            return Ok(ApiResponse<IEnumerable<AuditLog>>.SuccessResponse(logs));
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserLogs(Guid userId)
        {
            var logs = await _auditLogRepository.GetLogsByUserIdAsync(userId);
            return Ok(ApiResponse<IEnumerable<AuditLog>>.SuccessResponse(logs));
        }
    }
}
