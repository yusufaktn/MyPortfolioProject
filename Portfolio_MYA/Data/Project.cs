namespace Portfolio_MYA.Data
{
    public class Project
    {
        public int ProjectId { get; set; }

        public string ProjectName { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public string GithubUrl { get; set; }
        public string? LinkedinUrl { get; set; }

        public List<ProjectTechStack> ProjectTechStacks { get; set; }

    }
}
