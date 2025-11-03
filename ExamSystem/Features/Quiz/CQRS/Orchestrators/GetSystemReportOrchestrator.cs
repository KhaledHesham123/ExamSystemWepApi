using ExamSystem.Features.Diploma.CQRS.Queries;
using ExamSystem.Features.Quiz.CQRS.Orchestrators.OrchestratorsContracts;
using ExamSystem.Features.Quiz.CQRS.Queries;
using ExamSystem.Features.Quiz.DTOS;
using MediatR;

namespace ExamSystem.Features.Quiz.CQRS.Orchestrators
{
    public class GetSystemReportOrchestrator:IGetSystemReportOrchestrator
    {
        private readonly IMediator mediator;

        public GetSystemReportOrchestrator( IMediator mediator)
        {
         
            this.mediator = mediator;
        }

        public async Task<SystemReportDto> GetReport()
        {
            var activeQuizzes = await mediator.Send(new getActiveQuizessQuery.getActiveQuizesssQuery());

            var inactiveQuizzes = await mediator.Send(new getInActiveQuizessQuery());

            var mostActiveCategories = await mediator.Send(new GetMostActiveCategories());

            var mostActiveExams = await mediator.Send(new mostActiveExamsQuery());

            var systemreport = new SystemReportDto()
            {
                ActiveQuizess = activeQuizzes.Count(),   // عدد الـ Active
                InactiveQuizess = inactiveQuizzes.Count(), // عدد الـ Inactive
               MostActiveExams = mostActiveExams,
                MostActiveCategories = mostActiveCategories
            };

            return systemreport;
        }
    }
}
