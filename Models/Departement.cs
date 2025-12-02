using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace Models
{
    public class Departement
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="le nom est obligatoire")]
        [StringLength(100,ErrorMessage ="le nom ne peut pas depasser 100 caracteres")]
        public string Name {get; set;}
        public DateTime DateCreation {get;set;}=DateTime.Now;
        public bool isActive {get;set;}=false;
    }
}