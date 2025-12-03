namespace AllameDehkhoda.Application.DTO
{
    public class BookReportDTO
    {
        public int Id { get; set; }
        public string ISBN { get; set; }
        public string Title { get; set; }
        public string AutherName { get; set; }
        public int PublishYear { get; set; }
        public int TotalBorrow { get; set; }
        public int ReturnCount { get; set; }
        public int ActiveCount { get; set; }
        public int OverDouCount { get; set; }
    }
}
