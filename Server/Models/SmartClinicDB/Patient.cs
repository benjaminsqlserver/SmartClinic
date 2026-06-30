using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SmartClinic.Server.Models.SmartClinicDB
{
    [Table("Patients", Schema = "dbo")]
    public partial class Patient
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
        public long PatientId { get; set; }

        [Required]
        [ConcurrencyCheck]
        public int TenantId { get; set; }

        [Required]
        [MaxLength(100)]
        [ConcurrencyCheck]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(100)]
        [ConcurrencyCheck]
        public string LastName { get; set; }

        [MaxLength(100)]
        [ConcurrencyCheck]
        public string MiddleName { get; set; }

        [Required]
        [ConcurrencyCheck]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [ConcurrencyCheck]
        public byte GenderId { get; set; }

        public Gender Gender { get; set; }

        [ConcurrencyCheck]
        public byte? BloodGroupId { get; set; }

        public BloodGroup BloodGroup { get; set; }

        [ConcurrencyCheck]
        public byte? GenotypeId { get; set; }

        public Genotype Genotype { get; set; }

        [ConcurrencyCheck]
        public byte? MaritalStatusId { get; set; }

        public MaritalStatus MaritalStatus { get; set; }

        [ConcurrencyCheck]
        public int? OccupationId { get; set; }

        public Occupation Occupation { get; set; }

        [Required]
        [MaxLength(30)]
        [ConcurrencyCheck]
        public string PhoneNumber { get; set; }

        [MaxLength(30)]
        [ConcurrencyCheck]
        public string AlternatePhoneNumber { get; set; }

        [MaxLength(256)]
        [ConcurrencyCheck]
        public string Email { get; set; }

        [MaxLength(200)]
        [ConcurrencyCheck]
        public string AddressLine1 { get; set; }

        [MaxLength(200)]
        [ConcurrencyCheck]
        public string AddressLine2 { get; set; }

        [MaxLength(100)]
        [ConcurrencyCheck]
        public string City { get; set; }

        [ConcurrencyCheck]
        public int? StateId { get; set; }

        public State State { get; set; }

        [ConcurrencyCheck]
        public int? CountryId { get; set; }

        public Country Country { get; set; }

        [MaxLength(150)]
        [ConcurrencyCheck]
        public string EmergencyContactName { get; set; }

        [MaxLength(30)]
        [ConcurrencyCheck]
        public string EmergencyContactPhone { get; set; }

        [ConcurrencyCheck]
        public byte? EmergencyContactRelationshipId { get; set; }

        public EmergencyContactRelationship EmergencyContactRelationship { get; set; }

        [ConcurrencyCheck]
        public string Allergies { get; set; }

        [ConcurrencyCheck]
        public string ChronicConditions { get; set; }

        [ConcurrencyCheck]
        public string SurgicalHistory { get; set; }

        [ConcurrencyCheck]
        public string CurrentMedications { get; set; }

        [ConcurrencyCheck]
        public bool HasInsurance { get; set; }

        [ConcurrencyCheck]
        public int? InsuranceProviderId { get; set; }

        public InsuranceProvider InsuranceProvider { get; set; }

        [MaxLength(100)]
        [ConcurrencyCheck]
        public string InsurancePolicyNumber { get; set; }

        [ConcurrencyCheck]
        public DateTime? InsuranceExpiryDate { get; set; }

        [Required]
        [MaxLength(30)]
        [ConcurrencyCheck]
        public string PatientNumber { get; set; }

        [MaxLength(50)]
        [ConcurrencyCheck]
        public string NationalIdNumber { get; set; }

        [ConcurrencyCheck]
        public string PatientPhoto { get; set; }

        [ConcurrencyCheck]
        public DateTime CreatedAt { get; set; }

        [MaxLength(450)]
        [ConcurrencyCheck]
        public string CreatedBy { get; set; }

        [ConcurrencyCheck]
        public DateTime? ModifiedAt { get; set; }

        [MaxLength(450)]
        [ConcurrencyCheck]
        public string ModifiedBy { get; set; }

        [ConcurrencyCheck]
        public bool IsDeleted { get; set; }

        [ConcurrencyCheck]
        public DateTime? DeletedAt { get; set; }

        [MaxLength(450)]
        [ConcurrencyCheck]
        public string DeletedBy { get; set; }
    }
}