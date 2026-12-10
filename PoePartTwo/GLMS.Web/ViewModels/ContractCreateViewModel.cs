using GLMS.Web.Models;
using System.ComponentModel.DataAnnotations;

namespace GLMS.Web.ViewModels
{
    public class ContractCreateViewModel
    {
        [Required]
        public int ClientId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Required]
        public ContractStatus Status { get; set; }

        [Required]
        public string? ServiceLevel { get; set; }

        public IFormFile? SignedAgreement { get; set; }
    }
}