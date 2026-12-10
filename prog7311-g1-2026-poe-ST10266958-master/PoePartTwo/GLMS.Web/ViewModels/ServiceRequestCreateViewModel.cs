using GLMS.Web.Models;
using System.ComponentModel.DataAnnotations;

namespace GLMS.Web.ViewModels
{
    public class ServiceRequestCreateViewModel
    {
        [Required]
        public int ContractId { get; set; }

        [Required]
        public string? Description { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal CostUSD { get; set; }

        public decimal CostZAR { get; set; }

        public ServiceRequestStatus Status { get; set; }
    }
}