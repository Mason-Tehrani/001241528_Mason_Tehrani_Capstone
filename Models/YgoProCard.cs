using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _001241528_Mason_Tehrani_Capstone.Models
{
    public class YgoProCard
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)] //needed to prevent the database from generating its own id, using the ones provided by api
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string HumanReadableType { get; set; }
        public string Desc { get; set; }
        public string? pend_desc { get; set; }
        public int? Atk { get; set; }
        public int? Def { get; set; }
        public int? Level { get; set; }
        public int? Linkval { get; set; }
        public int? scale { get; set; }
        public string Race { get; set; }
        public string? Attribute { get; set; }
        public List<string> card_sets { get; set; }
        public List<int> card_images { get; set; }


    }
}
