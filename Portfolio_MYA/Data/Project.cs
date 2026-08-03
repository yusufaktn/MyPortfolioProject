using System.ComponentModel.DataAnnotations;

namespace Portfolio_MYA.Data
{
    public class Project
    {
        public int ProjectId { get; set; }

        [Required(ErrorMessage ="Proje adı boş geçilemez")]
        public string ProjectName { get; set; }

        [Required(ErrorMessage = "Proje açıklaması boş geçilemez")]
        [StringLength(200)]
        public string Description { get; set; }

        [Required(ErrorMessage = "Proje görseli girilmelidir")]
        public string ImageUrl { get; set; }

        [Required(ErrorMessage = "Proje github url girilmelidir")]
        public string GithubUrl { get; set; }
        public string? LinkedinUrl { get; set; }

        public List<ProjectTechStack>? ProjectTechStacks { get; set; }

    }
}
