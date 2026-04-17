using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TaskAppBackend.Models
{
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }

        public string Username { get; set; }
        public string Password { get; set; }
        [JsonIgnore]
        public List<Task> Tasks { get; set; } = new List<Task>();
        [JsonIgnore]
        public List<Note> Notes { get; set; } = new List<Note>();
    }
}
