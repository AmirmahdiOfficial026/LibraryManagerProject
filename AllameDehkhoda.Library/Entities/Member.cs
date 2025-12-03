namespace AllameDehkhoda.Domain.Entities
{
    public class Member : BaseEntity
    {
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string SocialSecurityNumber { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public DateTime RegisterDate { get; set; }
        public List<Borrow> Borrrows { get; set; }
    }
}
