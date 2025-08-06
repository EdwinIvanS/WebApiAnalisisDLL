
namespace AnalisisDLL.Service.Contract
{
    public interface IReportClientService
    {
        Task<byte[]> GenetatorReportAsync(Object reportJson);
    }
}
