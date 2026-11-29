using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TestingPlatform.API.Requests.Test;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Infrastructure.Repositories;
using TestingPlatform.Domain.Enum;
using TestingPlatform.API.Responses.Test;

namespace TestingPlatform.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController(ITestRepository testRepository, IMapper mapper) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAllTests([FromQuery] bool? IsPublic, [FromQuery] List<int> groupIds, [FromQuery] List<int> studentId)
        {
            var tests = await testRepository.GetAllTests(IsPublic, groupIds, studentId);
            return Ok(mapper.Map<IEnumerable<TestResponse>>(tests));
        }

        [HttpGet("manage")]
        public async Task<IActionResult> GetAllForManager()
        {
            var tests = await testRepository.GetAllTests(null, new List<int>(), new List<int>());
            return Ok(mapper.Map<IEnumerable<TestForManagerResponse>>(tests));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetTestById(int id)
        {
            var test = await testRepository.GetTestById(id);
            return Ok(mapper.Map<TestResponse>(test));
        }

        [HttpGet("{id:int}/manage")]
        public async Task<IActionResult> GetForManagerById(int id)
        {
            var test = await testRepository.GetTestById(id);
            return Ok(mapper.Map<TestForManagerResponse>(test));
        }

        [HttpGet("{id:int}/student")]
        public async Task<IActionResult> GetForStudentById(int id)
        {
            var test = await testRepository.GetTestById(id);

            return Ok(mapper.Map<TestForStudentResponse>(test));
        }

        [HttpPost]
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
        public async Task<IActionResult> UpdateTest([FromBody] UpdateTestRequest test)
        {
            await testRepository.UpdateTest(mapper.Map<TestDto>(test));
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteTest([FromRoute] int id)
        {
            await testRepository.DeleteTest(id);
            return NoContent();
        }
    }
}