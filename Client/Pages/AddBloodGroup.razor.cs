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
    public partial class AddBloodGroup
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
            bloodGroup = new SmartClinic.Server.Models.SmartClinicDB.BloodGroup();
        }
        protected bool errorVisible;
        protected SmartClinic.Server.Models.SmartClinicDB.BloodGroup bloodGroup;

        protected async Task FormSubmit()
        {
            try
            {
                var result = await SmartClinicDBService.CreateBloodGroup(bloodGroup);
                DialogService.Close(bloodGroup);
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