using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SmartClinic.Server.Models.SmartClinicDB
{
    [Table("Countries", Schema = "dbo")]
    public partial class Country
    {

        [NotMapped]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        [JsonPropertyName("@odata.etag")]
        public string ETag
        {
            get;
            set;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CountryId { get; set; }

        [Required]
        [MaxLength(100)]
        [ConcurrencyCheck]
        public string Name { get; set; }

        [MaxLength(2)]
        [ConcurrencyCheck]
        public string IsoCode2 { get; set; }

        [MaxLength(10)]
        [ConcurrencyCheck]
        public string DialingCode { get; set; }

        [ConcurrencyCheck]
        public bool IsActive { get; set; }

        public ICollection<Patient> Patients { get; set; }

        public ICollection<State> States { get; set; }
    }
}