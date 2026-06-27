namespace Portfolio_MYA.Data
{
    public class TechStack
    {
        public int TechStackId { get; set; }
        public string Name{ get; set; }

        public List<ProjectTechStack> ProjectTechStacks { get; set; }
    }
}
