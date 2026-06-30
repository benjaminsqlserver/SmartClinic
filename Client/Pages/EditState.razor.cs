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
    public partial class EditState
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

        [Parameter]
        public int StateId { get; set; }

        protected override async Task OnInitializedAsync()
        {
            state = await SmartClinicDBService.GetStateByStateId(stateId:StateId);
        }
        protected bool errorVisible;
        protected SmartClinic.Server.Models.SmartClinicDB.State state;

        protected IEnumerable<SmartClinic.Server.Models.SmartClinicDB.Country> countriesForCountryId;


        protected int countriesForCountryIdCount;
        protected SmartClinic.Server.Models.SmartClinicDB.Country countriesForCountryIdValue;
        protected async Task countriesForCountryIdLoadData(LoadDataArgs args)
        {
            try
            {
                var result = await SmartClinicDBService.GetCountries(top: args.Top, skip: args.Skip, count:args.Top != null && args.Skip != null, filter: $"contains(Name, '{(!string.IsNullOrEmpty(args.Filter) ? args.Filter : "")}')", orderby: $"{args.OrderBy}");
                countriesForCountryId = result.Value.AsODataEnumerable();
                countriesForCountryIdCount = result.Count;

                if (!object.Equals(state.CountryId, null))
                {
                    var valueResult = await SmartClinicDBService.GetCountries(filter: $"CountryId eq {state.CountryId}");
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
        protected async Task FormSubmit()
        {
            try
            {
                var result = await SmartClinicDBService.UpdateState(stateId:StateId, state);
                if (result.StatusCode == System.Net.HttpStatusCode.PreconditionFailed)
                {
                     hasChanges = true;
                     canEdit = false;
                     return;
                }
                DialogService.Close(state);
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


        protected async Task ReloadButtonClick(MouseEventArgs args)
        {
            hasChanges = false;
            canEdit = true;

            state = await SmartClinicDBService.GetStateByStateId(stateId:StateId);
        }
    }
}