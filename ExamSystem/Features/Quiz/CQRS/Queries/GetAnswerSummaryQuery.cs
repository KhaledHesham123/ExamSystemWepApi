
﻿using ExamSystem.Features.Quiz.DTOS;


using MediatR;

namespace ExamSystem.Features.Quiz.CQRS.Queries
{
    public class GetAnswerSummaryQuery : IRequest<List<QuizAttemptSummaryDto>>
    {
        public Guid StudentId { get; set; }
        public Guid? QuizId { get; set; }
    }
}
