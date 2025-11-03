using ExamSystem.Features.Diploma.CQRS.Queries;
using ExamSystem.Features.Diploma.Dtos;
using ExamSystem.Features.Quiz.CQRS.Queries;
using ExamSystem.Features.Quiz.DTOS;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;



namespace ExamSystem.Features.Identity.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Student")]
    public class StudentController : ControllerBase
    {
        private readonly IMediator _mediator;

        public StudentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("diplomas")]

        public async Task<ActionResult<List<DiplomaDto>>> GetDiplomas()
        {
            return Ok(await _mediator.Send(new GetDiplomasQuery()));
        }

        //[HttpGet("quizzes/{diplomaId}")]

        //public async Task<ActionResult<List<QuizDto>>> GetQuizzes(Guid diplomaId)
        //{
        //    return Ok(await _mediator.Send(new GetQuizzesQuery { DiplomaId = diplomaId }));
        //}

        [HttpGet("quizattempt/{StudentId}/{QuizId}")]


        public async Task<ActionResult<List<QuizAttemptSummaryDto>>> GetAnswers(Guid studentId, Guid quizId)
        {
            return Ok(await _mediator.Send(new GetAnswerSummaryQuery { StudentId = studentId, QuizId = quizId }));
        }



        [HttpGet("{studentId}/answers")]
        public async Task<IActionResult> GetAnswers(Guid studentId, [FromQuery] Guid? quizId)
        {
            var query = new GetAnswerSummaryQuery
            {
                StudentId = studentId,
                QuizId = quizId
            };

            var result = await _mediator.Send(query);
            return Ok(result);
        }



    }
}
