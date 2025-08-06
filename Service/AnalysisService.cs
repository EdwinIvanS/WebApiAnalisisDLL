using AnalisisDLL.Infraestructure.Dto;
using AnalisisDLL.Infraestructure.Models;
using AnalisisDLL.Service.Contract;
using Microsoft.Extensions.Configuration;
using Mono.Cecil;
using System.Text.Json;

namespace AnalisisDLL.Service
{
    public class AnalysisService : IAnalysisService
    {
        private readonly DllAnalyzer _dllAnalyzer;
        private readonly VulnerabilityChecker _vulnerabilityChecker;

        public AnalysisService(DllAnalyzer dllAnalyzer, VulnerabilityChecker vulnerabilityChecker)
        {
            _dllAnalyzer = dllAnalyzer;
            _vulnerabilityChecker = vulnerabilityChecker;
        }

        public async Task<List<AnalysisResult>> AnalyzeDllAsync(List<IFormFile> files)
        {
            var allResults = new List<AnalysisResult>();

            foreach (var file in files)
            {
                // Guardar archivo temporalmente
                var tempPath = Path.GetTempFileName();
                using (var stream = File.Create(tempPath))
                {
                    await file.CopyToAsync(stream);
                }

                try
                {
                    // Extraer namespaces
                    var namespaces = _dllAnalyzer.ExtractReferencedAssemblies(tempPath);

                    foreach (var (name, version) in namespaces)
                    {
                        // Buscar vulnerabilidades por cada namespace
                        var vulnerabilities = await _vulnerabilityChecker.CheckVulnerabilitiesAsync(name, version);

                        allResults.Add(new AnalysisResult
                        {
                            DllName = file.FileName,
                            Namespace = $"{name}, Version={version}",
                            Vulnerabilities = vulnerabilities
                        });
                    }
                }
                finally
                {
                    // Eliminar el archivo temporal incluso si ocurre un error
                    if (File.Exists(tempPath))
                        File.Delete(tempPath);
                }
            }

            return allResults;
        }
    }
}
