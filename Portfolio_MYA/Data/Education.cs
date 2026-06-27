namespace Portfolio_MYA.Data
{
    public class Education
    {
        public int EducationId { get; set; }
        public string School { get; set; }
        public double  GPA { get; set; } //Not puanı ortalaması (Grade Point Avarage)
        public int  StartDate { get; set; }
        public string? EndDate { get; set; } = "Devam Ediyor";
        public string Description { get; set; } 
        public string Department { get; set; } 

    }
}
