using ExamSystem.Features.Diploma.CQRS.Commend;
using ExamSystem.Features.Diploma.CQRS.Queries;
using ExamSystem.Features.Diploma.Dtos;
using ExamSystem.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExamSystem.Features.Diploma.Controller
{
    
    [ApiController]
    [Route("api/[controller]")]
    public class DiplomaController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DiplomaController(IMediator mediator)
        {
            _mediator = mediator;
        }

        //[Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateDiploma([FromForm] DiplomaCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new CreateDiplomaCommand(dto);
            var result = await _mediator.Send(command);

            return Ok(result);
        }


        //[Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult<DiplomaDto>> Update(Guid id, [FromForm] UpdateDiplomaCommand command)
        {
            command.Id = id;

            var result = await _mediator.Send(command);
            return Ok(result);
        }


        //[Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<ActionResult<PaginatedListDto<DiplomaDto>>> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null,
            [FromQuery] string? sortBy = "createdAt",
            [FromQuery] string? sortDir = "desc")
        {
            var q = new GetDiplomasQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                Search = search,
                SortBy = sortBy,
                SortDir = sortDir
            };

            var result = await _mediator.Send(q);
            return Ok(result);
        }


        //[Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _mediator.Send(new DeleteDiplomaCommand(id));
            return NoContent();
        }


        [HttpGet("getAllCategory")] // api/diploma/getAllCategory
        public async Task<ActionResult<IEnumerable<CategoryToReturnDto>>> getAllCategory()
        {
            var categories = await _mediator.Send(new GetAllCategoriesQuery());
            return Ok(categories);

        }



    }
}
