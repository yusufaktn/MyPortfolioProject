using System.ComponentModel.DataAnnotations;

namespace Portfolio_MYA.Data
{
    public class Skills
    {
        [Key]
        public int SkillId { get; set; }
        public string Name { get; set; }
        public bool Status { get; set; }
    }
}
