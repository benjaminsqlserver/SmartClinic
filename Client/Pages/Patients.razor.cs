using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Radzen;
using Radzen.Blazor;

namespace SmartClinic.Client.Pages
{
    public partial class Patients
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

        protected IEnumerable<SmartClinic.Server.Models.SmartClinicDB.Patient> patients;

        protected RadzenDataGrid<SmartClinic.Server.Models.SmartClinicDB.Patient> grid0;
        protected int count;

        protected string search = "";

        [Inject]
        protected SecurityService Security { get; set; }

        // --- Debounce support for the search box ---
        private CancellationTokenSource searchDebounceCts;
        private const int SearchDebounceMilliseconds = 400;

        protected void Search(ChangeEventArgs args)
        {
            search = $"{args.Value}";

            // Cancel any pending debounce timer from a previous keystroke.
            searchDebounceCts?.Cancel();
            searchDebounceCts = new CancellationTokenSource();
            var token = searchDebounceCts.Token;

            _ = DebounceSearch(token);
        }

        private async Task DebounceSearch(CancellationToken token)
        {
            try
            {
                await Task.Delay(SearchDebounceMilliseconds, token);
            }
            catch (TaskCanceledException)
            {
                // A newer keystroke superseded this debounce window; do nothing.
                return;
            }

            if (token.IsCancellationRequested)
            {
                return;
            }

            await InvokeAsync(async () =>
            {
                await grid0.GoToPage(0);
                await grid0.Reload();
            });
        }

        /// <summary>
        /// Builds the tenant-scoping + soft-delete-exclusion clause that must be applied
        /// to every Patients query (grid load and export) to prevent cross-tenant data
        /// leakage and to keep soft-deleted patients out of normal views.
        /// </summary>
        private string BuildBaseFilter()
        {
            var tenantId = Security.User.TenantId;

            // Defensive: a user with no tenant (e.g. a super-admin account) should never
            // see patient data scoped to a specific clinic. Force a filter that returns
            // no rows rather than silently leaking all tenants' data.
            if (tenantId is null)
            {
                return "TenantId eq -1";
            }

            return $"TenantId eq {tenantId} and IsDeleted eq false";
        }

        protected async Task Grid0LoadData(LoadDataArgs args)
        {
            try
            {
                var baseFilter = BuildBaseFilter();

                var searchFilter = $@"(contains(FirstName,""{search}"") or contains(LastName,""{search}"") or contains(MiddleName,""{search}"") or contains(PhoneNumber,""{search}"") or contains(AlternatePhoneNumber,""{search}"") or contains(Email,""{search}"") or contains(AddressLine1,""{search}"") or contains(AddressLine2,""{search}"") or contains(City,""{search}"") or contains(EmergencyContactName,""{search}"") or contains(EmergencyContactPhone,""{search}"") or contains(Allergies,""{search}"") or contains(ChronicConditions,""{search}"") or contains(SurgicalHistory,""{search}"") or contains(CurrentMedications,""{search}"") or contains(InsurancePolicyNumber,""{search}"") or contains(PatientNumber,""{search}"") or contains(NationalIdNumber,""{search}""))";

                var combinedFilter = $"{baseFilter} and {searchFilter} and {(string.IsNullOrEmpty(args.Filter) ? "true" : args.Filter)}";

                var result = await SmartClinicDBService.GetPatients(filter: combinedFilter, expand: "Gender,BloodGroup,Genotype,MaritalStatus,Occupation,State,Country,EmergencyContactRelationship,InsuranceProvider", orderby: $"{args.OrderBy}", top: args.Top, skip: args.Skip, count: args.Top != null && args.Skip != null);
                patients = result.Value.AsODataEnumerable();
                count = result.Count;
            }
            catch (System.Exception ex)
            {
                NotificationService.Notify(new NotificationMessage() { Severity = NotificationSeverity.Error, Summary = $"Error", Detail = $"Unable to load Patients" });
            }
        }

        protected async Task AddButtonClick(MouseEventArgs args)
        {
            await DialogService.OpenAsync<AddPatient>("Add Patient", options: new DialogOptions { Resizable = true, Draggable = true });
            await grid0.Reload();
        }

        protected async Task EditRow(DataGridRowMouseEventArgs<SmartClinic.Server.Models.SmartClinicDB.Patient> args)
        {
            await DialogService.OpenAsync<EditPatient>("Edit Patient", new Dictionary<string, object> { { "PatientId", args.Data.PatientId } }, new DialogOptions { Resizable = true, Draggable = true });
            await grid0.Reload();
        }

        protected async Task EditButtonClick(MouseEventArgs args, SmartClinic.Server.Models.SmartClinicDB.Patient patient)
        {
            await DialogService.OpenAsync<EditPatient>("Edit Patient", new Dictionary<string, object> { { "PatientId", patient.PatientId } }, new DialogOptions { Resizable = true, Draggable = true });
            await grid0.Reload();
        }

        protected async Task GridDeleteButtonClick(MouseEventArgs args, SmartClinic.Server.Models.SmartClinicDB.Patient patient)
        {
            try
            {
                if (await DialogService.Confirm("Are you sure you want to remove this patient record?") == true)
                {
                    // Soft delete: never physically remove a patient row. Flag it instead so
                    // the record remains available for audit/history purposes and any future
                    // clinical entities (appointments, consultations, billing) that reference it.
                    patient.IsDeleted = true;
                    patient.DeletedAt = DateTime.UtcNow;
                    patient.DeletedBy = Security.User.Name;

                    var updateResult = await SmartClinicDBService.UpdatePatient(patientId: patient.PatientId, patient);

                    if (updateResult != null)
                    {
                        await grid0.Reload();
                    }
                }
            }
            catch (Exception ex)
            {
                NotificationService.Notify(new NotificationMessage
                {
                    Severity = NotificationSeverity.Error,
                    Summary = $"Error",
                    Detail = $"Unable to delete Patient"
                });
            }
        }

        protected async Task ExportClick(RadzenSplitButtonItem args)
        {
            var baseFilter = BuildBaseFilter();
            var gridFilter = string.IsNullOrEmpty(grid0.Query.Filter) ? "true" : grid0.Query.Filter;
            var exportFilter = $"{baseFilter} and {gridFilter}";

            if (args?.Value == "csv")
            {
                await SmartClinicDBService.ExportPatientsToCSV(new Query
                {
                    Filter = exportFilter,
                    OrderBy = $"{grid0.Query.OrderBy}",
                    Expand = "Gender,BloodGroup,Genotype,MaritalStatus,Occupation,State,Country,EmergencyContactRelationship,InsuranceProvider",
                    Select = string.Join(",", grid0.ColumnsCollection.Where(c => c.GetVisible() && !string.IsNullOrEmpty(c.Property)).Select(c => c.Property.Contains(".") ? c.Property + " as " + c.Property.Replace(".", "") : c.Property))
                }, "Patients");
            }

            if (args == null || args.Value == "xlsx")
            {
                await SmartClinicDBService.ExportPatientsToExcel(new Query
                {
                    Filter = exportFilter,
                    OrderBy = $"{grid0.Query.OrderBy}",
                    Expand = "Gender,BloodGroup,Genotype,MaritalStatus,Occupation,State,Country,EmergencyContactRelationship,InsuranceProvider",
                    Select = string.Join(",", grid0.ColumnsCollection.Where(c => c.GetVisible() && !string.IsNullOrEmpty(c.Property)).Select(c => c.Property.Contains(".") ? c.Property + " as " + c.Property.Replace(".", "") : c.Property))
                }, "Patients");
            }
        }
    }
}