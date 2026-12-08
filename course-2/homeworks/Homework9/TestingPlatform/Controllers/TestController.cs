using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TestingPlatform.API.Requests.Test;
using TestingPlatform.API.Responses;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Infrastructure.Repositories;
using TestingPlatform.Domain.Enum;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace TestingPlatform.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class TestController(ITestRepository testRepository, IMapper mapper) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAllTests([FromQuery] bool? IsPublic, [FromQuery] List<int> groupIds, [FromQuery] List<int> studentId)
        {
            var tests = await testRepository.GetAllTests(IsPublic, groupIds, studentId);
            return Ok(mapper.Map<IEnumerable<TestResponse>>(tests));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetTestById(int id)
        {
            var test = await testRepository.GetTestById(id);
            return Ok(mapper.Map<TestResponse>(test));
        }

        [HttpGet("manage")]
        [Authorize(Roles = "Manager")]
        [ProducesResponseType(typeof(IEnumerable<TestResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTestsForManager([FromQuery] bool? isPublic, [FromQuery] List<int> groupIds, [FromQuery] List<int> studentIds)
        {
            var userId = HttpContext.User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            var tests = await testRepository.GetAllTests(isPublic, groupIds, studentIds);

            return Ok(mapper.Map<IEnumerable<TestResponse>>(tests));
        }

        [HttpPost]
        [Authorize(Roles = "Manager")]
        [ProducesResponseType(typeof(IEnumerable<TestResponse>), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateTest([FromBody] CreateTestRequest test)
        {
            var testDto = new TestDto()
            {
                Title = test.Title,
                Description = test.Description,
                IsRepeatable = test.IsRepeatable,
                Type = test.Type,
                PublishedAt = test.PublishedAt,
                Deadline = test.Deadline,
                DurationMinutes = test.DurationMinutes,
                IsPublic = test.IsPublic,
                PassingScore = test.PassingScore,
                MaxAttempts = test.MaxAttempts
            };
            var testId = await testRepository.CreateTest(testDto);
            return StatusCode(StatusCodes.Status201Created, new { Id = testId });
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Manager")]
        [ProducesResponseType(typeof(IEnumerable<TestResponse>), StatusCodes.Status204NoContent)]
        public async Task<IActionResult> UpdateTest([FromBody] UpdateTestRequest test)
        {
            await testRepository.UpdateTest(mapper.Map<TestDto>(test));
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Manager")]
        [ProducesResponseType(typeof(IEnumerable<TestResponse>), StatusCodes.Status204NoContent)]
        public async Task<IActionResult> DeleteTest([FromRoute] int id)
        {
            await testRepository.DeleteTest(id);
            return NoContent();
        }
    }
}