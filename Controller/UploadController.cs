using AnalisisDLL.Infraestructure.Dto;
//using AnalisisDLL.Infraestructure.Mappers;
using AnalisisDLL.Infraestructure.Models;
using AnalisisDLL.Service.Contract;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AnalisisDLL.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class UploadController : ControllerBase
    {
        private readonly IAnalysisService _analysisService;
        private readonly IReportClientService _reportClientService;
        //private readonly IMapper _mapper;

        public UploadController(IAnalysisService analysisService, IReportClientService reportClientService)
        {
            _analysisService = analysisService;
            _reportClientService = reportClientService;
            //_mapper = mapper;
        }

        [HttpPost("dll")]
        public async Task<IActionResult> UploadFile([FromForm] List<IFormFile> files)
        {
            try
            {
                if (files == null || files.Count == 0)
                    return BadRequest("No se recibieron archivos.");

                if (files.Any(f => !f.FileName.EndsWith(".dll")))
                    return BadRequest("Todos los archivos deben tener extensión .dll.");

                var analysisResult = await _analysisService.AnalyzeDllAsync(files);

                //var analysisResult = _mapper.Map<List<LibraryInfo>>(await _analysisService.AnalyzeDllAsync(files));

                var mappedData = analysisResult.Select(a => new LibraryInfo
                {
                    dllName = a.DllName,
                    nameSpace = a.Namespace,
                    vulnerabilities = a.Vulnerabilities
                }).ToList();

                var reportRequest = new Report
                {
                    UploadData = new AnalysisJson
                    {
                        message = "Archivo procesado",
                        Data = mappedData
                    }
                };

                var pdfBytes = await _reportClientService.GenetatorReportAsync(reportRequest);
                

                return Ok(new 
                { 
                    message = "Archivo procesado", 
                    data = pdfBytes
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] {ex.GetType().Name}: {ex.Message}\n{ex.StackTrace}");

                return StatusCode(500, new
                {
                    error = "Error interno del servidor",
                    details = ex.Message,
                    stack = ex.StackTrace
                });
            }
        }

    }
}
