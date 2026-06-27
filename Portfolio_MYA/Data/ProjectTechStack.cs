namespace Portfolio_MYA.Data
{
    public class ProjectTechStack
    {
        public int ProjectTechStackId { get; set; }
        public int ProjectId { get; set; }
        public int TechStackId { get; set; }
        public TechStack TechStack { get; set; }
        public Project Project { get; set; }
    }
}
