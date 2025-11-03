using ExamSystem.Features.Question.CQRS.Commend;
using ExamSystem.Features.Question.CQRS.Orchestrators;
using ExamSystem.Features.Question.CQRS.Orchestrators.OrchestratorsContracts;
using ExamSystem.Features.Question.Dtos;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExamSystem.Features.Question.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuestionController : ControllerBase
    {
        private readonly IDeleteQuestionOrchestrator _deleteQuestionOrchestrator;
        private readonly IMediator _mediator;

        public QuestionController(IDeleteQuestionOrchestrator deleteQuestionOrchestrator,IMediator mediator)
        {
            this._deleteQuestionOrchestrator = deleteQuestionOrchestrator;
            this._mediator = mediator;
        }

        [HttpDelete("DeleteQuestion")] // api/Question/DeleteQuestion/{id}
        public async Task<IActionResult> DeleteQuestion([FromQuery] Guid id)
        {
            var result = await _deleteQuestionOrchestrator.DeleteQuestionAsync(id);
            if (result)
            {
                return Ok(new { Message = "Question deleted successfully." });
            }
            else
            {
                return NotFound(new { Message = "Question not found." });
            }
        }

        [HttpPut("EditQuestion")] // api/Question/EditQuestion
        public async Task<IActionResult> EditQuestion([FromBody] EditQuestionDto editQuestionDto) // Replace 'object' with the actual DTO type
        {
            try
            {
                var Result= await _mediator.Send(new EditQuestionCommend (editQuestionDto));
                return Ok(Result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                  new { Message = "An error occurred while editing the question", Details = ex.Message });

            }
            
           
        }

       

        [HttpPost("AddQuestion")] // api/Question/AddQuestion
        public async Task<IActionResult> AddQuestion([FromBody] AddQuistionDto dto)
        {
            try
            {
                // ✅ نستخدم الأوركستريتور
                var result = await _mediator.Send(new AddQuestionOrchestrator(dto));

                return Ok(new
                {
                    Success = true,
                    Message = "Question created successfully!",
                    Data = result
                });
            }
            catch (ArgumentException ex)
            {
                // ✅ أخطاء تحقق من الإدخال (validation)
                return BadRequest(new
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            
        }
    }
}
