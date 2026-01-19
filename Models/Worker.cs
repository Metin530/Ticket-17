using TICKET_17.Models.Base; 
namespace TICKET_17.Models
{
    public class Worker : BaseEntity
    {
        public string FulLname { get; set; }
        public Designation Designation { get; set; }
        public string ImageUrl { get; set; }
        public int DesignationId { get; set; }  
        public string Description { get; set; }

    }
}
