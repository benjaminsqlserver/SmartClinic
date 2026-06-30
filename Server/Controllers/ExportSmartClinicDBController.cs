using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

using SmartClinic.Server.Data;

namespace SmartClinic.Server.Controllers
{
    public partial class ExportSmartClinicDBController : ExportController
    {
        private readonly SmartClinicDBContext context;
        private readonly SmartClinicDBService service;

        public ExportSmartClinicDBController(SmartClinicDBContext context, SmartClinicDBService service)
        {
            this.service = service;
            this.context = context;
        }

        [HttpGet("/export/SmartClinicDB/hepzibenapps/csv")]
        [HttpGet("/export/SmartClinicDB/hepzibenapps/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportHepzibenAppsToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetHepzibenApps(), Request.Query, false), fileName);
        }

        [HttpGet("/export/SmartClinicDB/hepzibenapps/excel")]
        [HttpGet("/export/SmartClinicDB/hepzibenapps/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportHepzibenAppsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetHepzibenApps(), Request.Query, false), fileName);
        }

        [HttpGet("/export/SmartClinicDB/bloodgroups/csv")]
        [HttpGet("/export/SmartClinicDB/bloodgroups/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportBloodGroupsToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetBloodGroups(), Request.Query, false), fileName);
        }

        [HttpGet("/export/SmartClinicDB/bloodgroups/excel")]
        [HttpGet("/export/SmartClinicDB/bloodgroups/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportBloodGroupsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetBloodGroups(), Request.Query, false), fileName);
        }

        [HttpGet("/export/SmartClinicDB/countries/csv")]
        [HttpGet("/export/SmartClinicDB/countries/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportCountriesToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetCountries(), Request.Query, false), fileName);
        }

        [HttpGet("/export/SmartClinicDB/countries/excel")]
        [HttpGet("/export/SmartClinicDB/countries/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportCountriesToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetCountries(), Request.Query, false), fileName);
        }

        [HttpGet("/export/SmartClinicDB/emergencycontactrelationships/csv")]
        [HttpGet("/export/SmartClinicDB/emergencycontactrelationships/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportEmergencyContactRelationshipsToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetEmergencyContactRelationships(), Request.Query, false), fileName);
        }

        [HttpGet("/export/SmartClinicDB/emergencycontactrelationships/excel")]
        [HttpGet("/export/SmartClinicDB/emergencycontactrelationships/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportEmergencyContactRelationshipsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetEmergencyContactRelationships(), Request.Query, false), fileName);
        }

        [HttpGet("/export/SmartClinicDB/genotypes/csv")]
        [HttpGet("/export/SmartClinicDB/genotypes/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportGenotypesToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetGenotypes(), Request.Query, false), fileName);
        }

        [HttpGet("/export/SmartClinicDB/genotypes/excel")]
        [HttpGet("/export/SmartClinicDB/genotypes/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportGenotypesToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetGenotypes(), Request.Query, false), fileName);
        }

        [HttpGet("/export/SmartClinicDB/genders/csv")]
        [HttpGet("/export/SmartClinicDB/genders/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportGendersToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetGenders(), Request.Query, false), fileName);
        }

        [HttpGet("/export/SmartClinicDB/genders/excel")]
        [HttpGet("/export/SmartClinicDB/genders/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportGendersToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetGenders(), Request.Query, false), fileName);
        }

        [HttpGet("/export/SmartClinicDB/insuranceproviders/csv")]
        [HttpGet("/export/SmartClinicDB/insuranceproviders/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportInsuranceProvidersToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetInsuranceProviders(), Request.Query, false), fileName);
        }

        [HttpGet("/export/SmartClinicDB/insuranceproviders/excel")]
        [HttpGet("/export/SmartClinicDB/insuranceproviders/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportInsuranceProvidersToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetInsuranceProviders(), Request.Query, false), fileName);
        }

        [HttpGet("/export/SmartClinicDB/maritalstatuses/csv")]
        [HttpGet("/export/SmartClinicDB/maritalstatuses/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportMaritalStatusesToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetMaritalStatuses(), Request.Query, false), fileName);
        }

        [HttpGet("/export/SmartClinicDB/maritalstatuses/excel")]
        [HttpGet("/export/SmartClinicDB/maritalstatuses/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportMaritalStatusesToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetMaritalStatuses(), Request.Query, false), fileName);
        }

        [HttpGet("/export/SmartClinicDB/occupations/csv")]
        [HttpGet("/export/SmartClinicDB/occupations/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportOccupationsToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetOccupations(), Request.Query, false), fileName);
        }

        [HttpGet("/export/SmartClinicDB/occupations/excel")]
        [HttpGet("/export/SmartClinicDB/occupations/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportOccupationsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetOccupations(), Request.Query, false), fileName);
        }

        [HttpGet("/export/SmartClinicDB/patients/csv")]
        [HttpGet("/export/SmartClinicDB/patients/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportPatientsToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetPatients(), Request.Query, false), fileName);
        }

        [HttpGet("/export/SmartClinicDB/patients/excel")]
        [HttpGet("/export/SmartClinicDB/patients/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportPatientsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetPatients(), Request.Query, false), fileName);
        }

        [HttpGet("/export/SmartClinicDB/states/csv")]
        [HttpGet("/export/SmartClinicDB/states/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportStatesToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetStates(), Request.Query, false), fileName);
        }

        [HttpGet("/export/SmartClinicDB/states/excel")]
        [HttpGet("/export/SmartClinicDB/states/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportStatesToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetStates(), Request.Query, false), fileName);
        }
    }
}
