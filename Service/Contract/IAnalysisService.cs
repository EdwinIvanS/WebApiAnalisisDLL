using AnalisisDLL.Infraestructure.Dto;

namespace AnalisisDLL.Service.Contract
{
    public interface IAnalysisService
    {
        Task<List<AnalysisResult>> AnalyzeDllAsync(List<IFormFile> files);
    }
}
