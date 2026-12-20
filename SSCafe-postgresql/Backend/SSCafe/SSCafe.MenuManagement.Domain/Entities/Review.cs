namespace SSCafe.MenuManagement.Domain.Entities
{
    public class Review
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string UserImagePath { get; set; }
        public string Comment { get; set; }
        public int Rating { get; set; }
    }
}
