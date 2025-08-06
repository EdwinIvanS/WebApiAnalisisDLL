using AnalisisDLL.Infraestructure.Models;

namespace AnalisisDLL.Infraestructure.Dto
{
    public class AnalysisResult
    {
        public string DllName { get; set; }
        public string Namespace { get; set; }
        public List<VulnerabilityInfo> Vulnerabilities { get; set; }
    }
}
