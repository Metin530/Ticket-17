using TICKET_17.Models.Base;
namespace TICKET_17.Models
{
    public class Designation : BaseEntity
    {
        public string Name { get; set; }
        public List<Worker>Workers { get; set; }

        public static implicit operator Designation(List<Designation> v)
        {
            throw new NotImplementedException();
        }
    }
}
