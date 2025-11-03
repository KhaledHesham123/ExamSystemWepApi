using ExamSystem.Features.Quiz.CQRS.Commands;
using ExamSystem.Features.Quiz.CQRS.Orchestrators;
using ExamSystem.Features.Quiz.CQRS.Orchestrators.OrchestratorsContracts;
using ExamSystem.Features.Quiz.CQRS.Queries;
using ExamSystem.Features.Quiz.Dtos.Quiz;
using ExamSystem.Features.Quiz.DTOS;
using ExamSystem.Features.Quiz.DTOS.Quiz;
using ExamSystem.Shared;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace ExamSystem.Features.Quiz.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuizController : ControllerBase
    {
        private readonly ILogger<QuizController> _logger;
        private readonly IGetSystemReportOrchestrator getSystemReportOrchestrator;
        private readonly IMediator mediator;

        public QuizController(ILogger<QuizController> logger
            , IGetSystemReportOrchestrator getSystemReportOrchestrator
            ,IMediator mediator)
        {
            _logger = logger;
            this.getSystemReportOrchestrator = getSystemReportOrchestrator;
            this.mediator = mediator;
        }

        [HttpGet("GetSystemReport")] // api/Quiz/GetSystemReport

        public async Task<ActionResult<SystemReportDto>> GetSystemReport()
        {
            var report = await getSystemReportOrchestrator.GetReport();
            return Ok(report);
        }
        [HttpGet("GetQuizzesByCategory")] // api/Quiz/GetQuizzesByCategory?category=Science
        public async Task<ActionResult<PaginatedListDto<QuizTOreturnDto>>> GetQuizzesByCategory(string? category, [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null,
            [FromQuery] string? sortBy = "createdAt",
            [FromQuery] string? sortDir = "desc")
        {
            var Quizzes = await mediator.Send(new CQRS.Queries.GetQuizByCategoryQury(category,pageSize,pageNumber,sortBy,sortDir,search));
            return Ok(Quizzes); 
        }

        [HttpGet("GetAllQuizzes")] // api/Quiz/GetAllQuizzes
        public async Task<ActionResult<PaginatedListDto<QuizTOreturnDto>>> GetAllQuizzes([FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null,
            [FromQuery] string? sortBy = "createdAt",
            [FromQuery] string? sortDir = "desc")
        {
            var Quizzes = await mediator.Send(new CQRS.Queries.GetAllQuizzesQuery(pageSize,pageNumber,sortBy,sortDir,search));
            return Ok(Quizzes);
        }

        [HttpPost("CreateQuiz")]
        public async Task<ActionResult<DTOS.Quiz.RetrunCreateQuizDto>> CreateQuiz([FromForm] CreateQuizDto quizDto)
        {
            var createdQuiz = await mediator.Send(new CQRS.Commands.CreateQuizCommand(quizDto));
            return Ok( createdQuiz);
        }
        [HttpPut("EditQuiz/{id}")]
        public async Task<ActionResult<DTOS.Quiz.RetrunCreateQuizDto>> EditQuiz([FromRoute] Guid id, [FromForm] EditQuizDto editQuizDto)
        {
            var updatedQuiz = await mediator.Send(new CQRS.Commands.EditQuizCommand(id, editQuizDto));
            return Ok(updatedQuiz);
        }

        [HttpPost]
        public async Task<IActionResult> GetQuizById(Guid id)
        {
            var quiz = await mediator.Send(new GetQuizbyidQuiry(id));
            return Ok(quiz);
        }

        [HttpPost("StartQuiz")]
        public async Task<IActionResult> StartQuiz([FromBody] Guid Quizid,Guid Studentid)
        {
            try
            {
                var result = await mediator.Send(new StartQuizOrchestrator(Quizid,Studentid));
                return Ok(new { Message = "Quiz started successfully", QuizId = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }


        [HttpPost("SubmitQuiz")]
        public async Task<IActionResult> SubmitQuiz([FromBody] Guid studentid, Guid Quizid, IEnumerable<SubmitAnswerDto> Answers)
        {
            try
            {
                var score = await mediator.Send(new SubmitQuizOrchestrator(studentid,Quizid,Answers));
                return Ok(new { Message = "Quiz submitted successfully", Score = score });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

    }
}
