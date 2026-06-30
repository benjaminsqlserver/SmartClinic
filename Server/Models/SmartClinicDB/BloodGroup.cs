using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SmartClinic.Server.Models.SmartClinicDB
{
    [Table("BloodGroups", Schema = "dbo")]
    public partial class BloodGroup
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
        public byte BloodGroupId { get; set; }

        [Required]
        [MaxLength(10)]
        [ConcurrencyCheck]
        public string Name { get; set; }

        [ConcurrencyCheck]
        public bool IsActive { get; set; }

        public ICollection<Patient> Patients { get; set; }
    }
}