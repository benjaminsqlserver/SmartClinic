using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SmartClinic.Server.Models.SmartClinicDB
{
    [Table("HepzibenApps", Schema = "dbo")]
    public partial class HepzibenApp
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
        [Column("AppID")]
        public long AppId { get; set; }

        [Required]
        [ConcurrencyCheck]
        public string AppName { get; set; }

        [ConcurrencyCheck]
        public string DeployedUrl { get; set; }
    }
}