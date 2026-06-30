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
    public partial class EditMaritalStatus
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
        public byte MaritalStatusId { get; set; }

        protected override async Task OnInitializedAsync()
        {
            maritalStatus = await SmartClinicDBService.GetMaritalStatusByMaritalStatusId(maritalStatusId:MaritalStatusId);
        }
        protected bool errorVisible;
        protected SmartClinic.Server.Models.SmartClinicDB.MaritalStatus maritalStatus;

        protected async Task FormSubmit()
        {
            try
            {
                var result = await SmartClinicDBService.UpdateMaritalStatus(maritalStatusId:MaritalStatusId, maritalStatus);
                if (result.StatusCode == System.Net.HttpStatusCode.PreconditionFailed)
                {
                     hasChanges = true;
                     canEdit = false;
                     return;
                }
                DialogService.Close(maritalStatus);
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

            maritalStatus = await SmartClinicDBService.GetMaritalStatusByMaritalStatusId(maritalStatusId:MaritalStatusId);
        }
    }
}