namespace Portfolio_MYA.Data
{
    public class Experience
    {
        public int ExperienceId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Company {  get; set; }
        public int StartYear {  get; set; }
        public string? EndYear {  get; set; } // Soru işareti koyduğumuz zaman nullable olur. Boş gönderilebilir demek anlamına gelir.

    }
}
