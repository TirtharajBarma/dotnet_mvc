using System.ComponentModel.DataAnnotations.Schema;

namespace pagination.Models
{
    [Table("college master")]
    public class CollegeMaster
    {
        public long id { get; set; }           // bigint → long
        public string? name { get; set; }
        public string? Dob { get; set; }       // varchar in DB, not DateTime
        public int? pincode { get; set; }      // int in DB, not string
        public string? address { get; set; }
        public string? gender { get; set; }
        public int? m1 { get; set; }
        public int? m2 { get; set; }
        public int? m3 { get; set; }
        public int? m4 { get; set; }
        public string? grade { get; set; }
        public long? phoneNo { get; set; }     // bigint → long
        public string? department { get; set; }
        public string? photo { get; set; }     // was missing
    }
}
