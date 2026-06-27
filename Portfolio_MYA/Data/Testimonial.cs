namespace Portfolio_MYA.Data
{
    public class Testimonial
    {
        public int TestimonialId { get; set; }
        public double Score { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Title { get; set; }
        public string Company { get; set; }
        public string Comments { get; set; }
        public string? ProfileImageUrl { get; set; }
    }
}

