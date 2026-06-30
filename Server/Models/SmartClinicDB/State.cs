using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SmartClinic.Server.Models.SmartClinicDB
{
    [Table("States", Schema = "dbo")]
    public partial class State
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
        public int StateId { get; set; }

        [Required]
        [ConcurrencyCheck]
        public int CountryId { get; set; }

        public Country Country { get; set; }

        [Required]
        [MaxLength(100)]
        [ConcurrencyCheck]
        public string Name { get; set; }

        [ConcurrencyCheck]
        public bool IsActive { get; set; }

        public ICollection<Patient> Patients { get; set; }
    }
}