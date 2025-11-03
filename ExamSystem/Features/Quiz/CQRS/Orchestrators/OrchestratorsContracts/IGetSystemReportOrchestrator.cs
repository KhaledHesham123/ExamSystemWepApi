using ExamSystem.Features.Quiz.DTOS;

namespace ExamSystem.Features.Quiz.CQRS.Orchestrators.OrchestratorsContracts
{
    public interface IGetSystemReportOrchestrator
    {
        public Task<SystemReportDto> GetReport();

    }
}
