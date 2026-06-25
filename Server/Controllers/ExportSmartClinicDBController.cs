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
    }
}
