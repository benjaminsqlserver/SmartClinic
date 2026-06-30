using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Radzen;
using Radzen.Blazor;

namespace SmartClinic.Client.Pages
{
    public partial class AddPatient
    {
        [Inject]
        protected IJSRuntime JSRuntime { get; set; }

        [Inject]
        protected NavigationManager NavigationManager { get; set; }

        [Inject]
        protected DialogService DialogService { get; set; }

        [Inject]
        protected TooltipService TooltipService { get; set; }

        [Inject]
        protected ContextMenuService ContextMenuService { get; set; }

        [Inject]
        protected NotificationService NotificationService { get; set; }
        [Inject]
        public SmartClinicDBService SmartClinicDBService { get; set; }

        protected override async Task OnInitializedAsync()
        {
            patient = new SmartClinic.Server.Models.SmartClinicDB.Patient();
        }
        protected bool errorVisible;
        protected SmartClinic.Server.Models.SmartClinicDB.Patient patient;

        protected IEnumerable<SmartClinic.Server.Models.SmartClinicDB.Gender> gendersForGenderId;

        protected IEnumerable<SmartClinic.Server.Models.SmartClinicDB.BloodGroup> bloodGroupsForBloodGroupId;

        protected IEnumerable<SmartClinic.Server.Models.SmartClinicDB.Genotype> genotypesForGenotypeId;

        protected IEnumerable<SmartClinic.Server.Models.SmartClinicDB.MaritalStatus> maritalStatusesForMaritalStatusId;

        protected IEnumerable<SmartClinic.Server.Models.SmartClinicDB.Occupation> occupationsForOccupationId;

        protected IEnumerable<SmartClinic.Server.Models.SmartClinicDB.State> statesForStateId;

        protected IEnumerable<SmartClinic.Server.Models.SmartClinicDB.Country> countriesForCountryId;

        protected IEnumerable<SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship> emergencyContactRelationshipsForEmergencyContactRelationshipId;

        protected IEnumerable<SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider> insuranceProvidersForInsuranceProviderId;


        protected int gendersForGenderIdCount;
        protected SmartClinic.Server.Models.SmartClinicDB.Gender gendersForGenderIdValue;
        protected async Task gendersForGenderIdLoadData(LoadDataArgs args)
        {
            try
            {
                var result = await SmartClinicDBService.GetGenders(top: args.Top, skip: args.Skip, count:args.Top != null && args.Skip != null, filter: $"contains(Name, '{(!string.IsNullOrEmpty(args.Filter) ? args.Filter : "")}')", orderby: $"{args.OrderBy}");
                gendersForGenderId = result.Value.AsODataEnumerable();
                gendersForGenderIdCount = result.Count;

                if (!object.Equals(patient.GenderId, null))
                {
                    var valueResult = await SmartClinicDBService.GetGenders(filter: $"GenderId eq {patient.GenderId}");
                    var firstItem = valueResult.Value.FirstOrDefault();
                    if (firstItem != null)
                    {
                        gendersForGenderIdValue = firstItem;
                    }
                }

            }
            catch (System.Exception ex)
            {
                NotificationService.Notify(new NotificationMessage(){ Severity = NotificationSeverity.Error, Summary = $"Error", Detail = $"Unable to load Gender" });
            }
        }

        protected int bloodGroupsForBloodGroupIdCount;
        protected SmartClinic.Server.Models.SmartClinicDB.BloodGroup bloodGroupsForBloodGroupIdValue;
        protected async Task bloodGroupsForBloodGroupIdLoadData(LoadDataArgs args)
        {
            try
            {
                var result = await SmartClinicDBService.GetBloodGroups(top: args.Top, skip: args.Skip, count:args.Top != null && args.Skip != null, filter: $"contains(Name, '{(!string.IsNullOrEmpty(args.Filter) ? args.Filter : "")}')", orderby: $"{args.OrderBy}");
                bloodGroupsForBloodGroupId = result.Value.AsODataEnumerable();
                bloodGroupsForBloodGroupIdCount = result.Count;

                if (!object.Equals(patient.BloodGroupId, null))
                {
                    var valueResult = await SmartClinicDBService.GetBloodGroups(filter: $"BloodGroupId eq {patient.BloodGroupId}");
                    var firstItem = valueResult.Value.FirstOrDefault();
                    if (firstItem != null)
                    {
                        bloodGroupsForBloodGroupIdValue = firstItem;
                    }
                }

            }
            catch (System.Exception ex)
            {
                NotificationService.Notify(new NotificationMessage(){ Severity = NotificationSeverity.Error, Summary = $"Error", Detail = $"Unable to load BloodGroup" });
            }
        }

        protected int genotypesForGenotypeIdCount;
        protected SmartClinic.Server.Models.SmartClinicDB.Genotype genotypesForGenotypeIdValue;
        protected async Task genotypesForGenotypeIdLoadData(LoadDataArgs args)
        {
            try
            {
                var result = await SmartClinicDBService.GetGenotypes(top: args.Top, skip: args.Skip, count:args.Top != null && args.Skip != null, filter: $"contains(Name, '{(!string.IsNullOrEmpty(args.Filter) ? args.Filter : "")}')", orderby: $"{args.OrderBy}");
                genotypesForGenotypeId = result.Value.AsODataEnumerable();
                genotypesForGenotypeIdCount = result.Count;

                if (!object.Equals(patient.GenotypeId, null))
                {
                    var valueResult = await SmartClinicDBService.GetGenotypes(filter: $"GenotypeId eq {patient.GenotypeId}");
                    var firstItem = valueResult.Value.FirstOrDefault();
                    if (firstItem != null)
                    {
                        genotypesForGenotypeIdValue = firstItem;
                    }
                }

            }
            catch (System.Exception ex)
            {
                NotificationService.Notify(new NotificationMessage(){ Severity = NotificationSeverity.Error, Summary = $"Error", Detail = $"Unable to load Genotype" });
            }
        }

        protected int maritalStatusesForMaritalStatusIdCount;
        protected SmartClinic.Server.Models.SmartClinicDB.MaritalStatus maritalStatusesForMaritalStatusIdValue;
        protected async Task maritalStatusesForMaritalStatusIdLoadData(LoadDataArgs args)
        {
            try
            {
                var result = await SmartClinicDBService.GetMaritalStatuses(top: args.Top, skip: args.Skip, count:args.Top != null && args.Skip != null, filter: $"contains(Name, '{(!string.IsNullOrEmpty(args.Filter) ? args.Filter : "")}')", orderby: $"{args.OrderBy}");
                maritalStatusesForMaritalStatusId = result.Value.AsODataEnumerable();
                maritalStatusesForMaritalStatusIdCount = result.Count;

                if (!object.Equals(patient.MaritalStatusId, null))
                {
                    var valueResult = await SmartClinicDBService.GetMaritalStatuses(filter: $"MaritalStatusId eq {patient.MaritalStatusId}");
                    var firstItem = valueResult.Value.FirstOrDefault();
                    if (firstItem != null)
                    {
                        maritalStatusesForMaritalStatusIdValue = firstItem;
                    }
                }

            }
            catch (System.Exception ex)
            {
                NotificationService.Notify(new NotificationMessage(){ Severity = NotificationSeverity.Error, Summary = $"Error", Detail = $"Unable to load MaritalStatus" });
            }
        }

        protected int occupationsForOccupationIdCount;
        protected SmartClinic.Server.Models.SmartClinicDB.Occupation occupationsForOccupationIdValue;
        protected async Task occupationsForOccupationIdLoadData(LoadDataArgs args)
        {
            try
            {
                var result = await SmartClinicDBService.GetOccupations(top: args.Top, skip: args.Skip, count:args.Top != null && args.Skip != null, filter: $"contains(Name, '{(!string.IsNullOrEmpty(args.Filter) ? args.Filter : "")}')", orderby: $"{args.OrderBy}");
                occupationsForOccupationId = result.Value.AsODataEnumerable();
                occupationsForOccupationIdCount = result.Count;

                if (!object.Equals(patient.OccupationId, null))
                {
                    var valueResult = await SmartClinicDBService.GetOccupations(filter: $"OccupationId eq {patient.OccupationId}");
                    var firstItem = valueResult.Value.FirstOrDefault();
                    if (firstItem != null)
                    {
                        occupationsForOccupationIdValue = firstItem;
                    }
                }

            }
            catch (System.Exception ex)
            {
                NotificationService.Notify(new NotificationMessage(){ Severity = NotificationSeverity.Error, Summary = $"Error", Detail = $"Unable to load Occupation" });
            }
        }

        protected int statesForStateIdCount;
        protected SmartClinic.Server.Models.SmartClinicDB.State statesForStateIdValue;
        protected async Task statesForStateIdLoadData(LoadDataArgs args)
        {
            try
            {
                var result = await SmartClinicDBService.GetStates(top: args.Top, skip: args.Skip, count:args.Top != null && args.Skip != null, filter: $"contains(Name, '{(!string.IsNullOrEmpty(args.Filter) ? args.Filter : "")}')", orderby: $"{args.OrderBy}");
                statesForStateId = result.Value.AsODataEnumerable();
                statesForStateIdCount = result.Count;

                if (!object.Equals(patient.StateId, null))
                {
                    var valueResult = await SmartClinicDBService.GetStates(filter: $"StateId eq {patient.StateId}");
                    var firstItem = valueResult.Value.FirstOrDefault();
                    if (firstItem != null)
                    {
                        statesForStateIdValue = firstItem;
                    }
                }

            }
            catch (System.Exception ex)
            {
                NotificationService.Notify(new NotificationMessage(){ Severity = NotificationSeverity.Error, Summary = $"Error", Detail = $"Unable to load State" });
            }
        }

        protected int countriesForCountryIdCount;
        protected SmartClinic.Server.Models.SmartClinicDB.Country countriesForCountryIdValue;
        protected async Task countriesForCountryIdLoadData(LoadDataArgs args)
        {
            try
            {
                var result = await SmartClinicDBService.GetCountries(top: args.Top, skip: args.Skip, count:args.Top != null && args.Skip != null, filter: $"contains(Name, '{(!string.IsNullOrEmpty(args.Filter) ? args.Filter : "")}')", orderby: $"{args.OrderBy}");
                countriesForCountryId = result.Value.AsODataEnumerable();
                countriesForCountryIdCount = result.Count;

                if (!object.Equals(patient.CountryId, null))
                {
                    var valueResult = await SmartClinicDBService.GetCountries(filter: $"CountryId eq {patient.CountryId}");
                    var firstItem = valueResult.Value.FirstOrDefault();
                    if (firstItem != null)
                    {
                        countriesForCountryIdValue = firstItem;
                    }
                }

            }
            catch (System.Exception ex)
            {
                NotificationService.Notify(new NotificationMessage(){ Severity = NotificationSeverity.Error, Summary = $"Error", Detail = $"Unable to load Country" });
            }
        }

        protected int emergencyContactRelationshipsForEmergencyContactRelationshipIdCount;
        protected SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship emergencyContactRelationshipsForEmergencyContactRelationshipIdValue;
        protected async Task emergencyContactRelationshipsForEmergencyContactRelationshipIdLoadData(LoadDataArgs args)
        {
            try
            {
                var result = await SmartClinicDBService.GetEmergencyContactRelationships(top: args.Top, skip: args.Skip, count:args.Top != null && args.Skip != null, filter: $"contains(Name, '{(!string.IsNullOrEmpty(args.Filter) ? args.Filter : "")}')", orderby: $"{args.OrderBy}");
                emergencyContactRelationshipsForEmergencyContactRelationshipId = result.Value.AsODataEnumerable();
                emergencyContactRelationshipsForEmergencyContactRelationshipIdCount = result.Count;

                if (!object.Equals(patient.EmergencyContactRelationshipId, null))
                {
                    var valueResult = await SmartClinicDBService.GetEmergencyContactRelationships(filter: $"EmergencyContactRelationshipId eq {patient.EmergencyContactRelationshipId}");
                    var firstItem = valueResult.Value.FirstOrDefault();
                    if (firstItem != null)
                    {
                        emergencyContactRelationshipsForEmergencyContactRelationshipIdValue = firstItem;
                    }
                }

            }
            catch (System.Exception ex)
            {
                NotificationService.Notify(new NotificationMessage(){ Severity = NotificationSeverity.Error, Summary = $"Error", Detail = $"Unable to load EmergencyContactRelationship" });
            }
        }

        protected int insuranceProvidersForInsuranceProviderIdCount;
        protected SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider insuranceProvidersForInsuranceProviderIdValue;
        protected async Task insuranceProvidersForInsuranceProviderIdLoadData(LoadDataArgs args)
        {
            try
            {
                var result = await SmartClinicDBService.GetInsuranceProviders(top: args.Top, skip: args.Skip, count:args.Top != null && args.Skip != null, filter: $"contains(Name, '{(!string.IsNullOrEmpty(args.Filter) ? args.Filter : "")}')", orderby: $"{args.OrderBy}");
                insuranceProvidersForInsuranceProviderId = result.Value.AsODataEnumerable();
                insuranceProvidersForInsuranceProviderIdCount = result.Count;

                if (!object.Equals(patient.InsuranceProviderId, null))
                {
                    var valueResult = await SmartClinicDBService.GetInsuranceProviders(filter: $"InsuranceProviderId eq {patient.InsuranceProviderId}");
                    var firstItem = valueResult.Value.FirstOrDefault();
                    if (firstItem != null)
                    {
                        insuranceProvidersForInsuranceProviderIdValue = firstItem;
                    }
                }

            }
            catch (System.Exception ex)
            {
                NotificationService.Notify(new NotificationMessage(){ Severity = NotificationSeverity.Error, Summary = $"Error", Detail = $"Unable to load InsuranceProvider" });
            }
        }
        protected async Task FormSubmit()
        {
            try
            {
                if (Security.User.TenantId is null)
                {
                    errorVisible = true;
                    NotificationService.Notify(new NotificationMessage
                    {
                        Severity = NotificationSeverity.Error,
                        Summary = "Error",
                        Detail = "Your account is not associated with a clinic (tenant). Cannot register a patient."
                    });
                    return;
                }
                patient.TenantId = Security.User.TenantId.Value;
                patient.CreatedAt = DateTime.UtcNow;
                patient.CreatedBy = Security.User.Name;
                patient.ModifiedAt = null;
                patient.ModifiedBy = null;
                patient.IsDeleted = false;
                patient.DeletedAt = null;
                patient.DeletedBy = null;
                var result = await SmartClinicDBService.CreatePatient(patient);
                DialogService.Close(patient);
            }
            catch (Exception ex)
            {
                errorVisible = true;
            }
        }

        protected async Task CancelButtonClick(MouseEventArgs args)
        {
            DialogService.Close(null);
        }


        protected bool hasChanges = false;
        protected bool canEdit = true;

        [Inject]
        protected SecurityService Security { get; set; }
    }
}