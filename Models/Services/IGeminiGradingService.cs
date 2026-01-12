using System.Threading.Tasks;
using ExamSystem.Models;

namespace ExamSystem.Services
{
    public interface IGeminiGradingService
    {
        Task<EssayGradingResult> GradeEssayAsync(string questionContent, string studentAnswer, int maxScore);
    }
}
