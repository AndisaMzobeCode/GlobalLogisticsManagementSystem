namespace GLMS.Api.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalClients { get; set; }
        public int TotalContracts { get; set; }
        public int TotalRequests { get; set; }

        public List<ChartData> RequestsByStatus { get; set; }
        public List<ChartData> ContractsByStatus { get; set; }
    }

    public class ChartData
    {
        public string Label { get; set; }
        public int Value { get; set; }
    }
}