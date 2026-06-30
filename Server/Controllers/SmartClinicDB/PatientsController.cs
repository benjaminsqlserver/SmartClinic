using System;
using System.Net;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.AspNetCore.OData.Results;
using Microsoft.AspNetCore.OData.Deltas;
using Microsoft.AspNetCore.OData.Formatter;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace SmartClinic.Server.Controllers.SmartClinicDB
{
    [Route("odata/SmartClinicDB/Patients")]
    public partial class PatientsController : ODataController
    {
        private SmartClinic.Server.Data.SmartClinicDBContext context;

        public PatientsController(SmartClinic.Server.Data.SmartClinicDBContext context)
        {
            this.context = context;
        }

    
        [HttpGet]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IEnumerable<SmartClinic.Server.Models.SmartClinicDB.Patient> GetPatients()
        {
            var items = this.context.Patients.AsQueryable<SmartClinic.Server.Models.SmartClinicDB.Patient>();
            this.OnPatientsRead(ref items);

            return items;
        }

        partial void OnPatientsRead(ref IQueryable<SmartClinic.Server.Models.SmartClinicDB.Patient> items);

        partial void OnPatientGet(ref SingleResult<SmartClinic.Server.Models.SmartClinicDB.Patient> item);

        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        [HttpGet("/odata/SmartClinicDB/Patients(PatientId={PatientId})")]
        public SingleResult<SmartClinic.Server.Models.SmartClinicDB.Patient> GetPatient(long key)
        {
            var items = this.context.Patients.Where(i => i.PatientId == key);
            var result = SingleResult.Create(items);

            OnPatientGet(ref result);

            return result;
        }
        partial void OnPatientDeleted(SmartClinic.Server.Models.SmartClinicDB.Patient item);
        partial void OnAfterPatientDeleted(SmartClinic.Server.Models.SmartClinicDB.Patient item);

        [HttpDelete("/odata/SmartClinicDB/Patients(PatientId={PatientId})")]
        public IActionResult DeletePatient(long key)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }


                var items = this.context.Patients
                    .Where(i => i.PatientId == key)
                    .AsQueryable();

                items = Data.EntityPatch.ApplyTo<SmartClinic.Server.Models.SmartClinicDB.Patient>(Request, items);

                var item = items.FirstOrDefault();

                if (item == null)
                {
                    return StatusCode((int)HttpStatusCode.PreconditionFailed);
                }
                this.OnPatientDeleted(item);
                this.context.Patients.Remove(item);
                this.context.SaveChanges();
                this.OnAfterPatientDeleted(item);

                return new NoContentResult();

            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return BadRequest(ModelState);
            }
        }

        partial void OnPatientUpdated(SmartClinic.Server.Models.SmartClinicDB.Patient item);
        partial void OnAfterPatientUpdated(SmartClinic.Server.Models.SmartClinicDB.Patient item);

        [HttpPut("/odata/SmartClinicDB/Patients(PatientId={PatientId})")]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IActionResult PutPatient(long key, [FromBody]SmartClinic.Server.Models.SmartClinicDB.Patient item)
        {
            try
            {
                if(!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var items = this.context.Patients
                    .Where(i => i.PatientId == key)
                    .AsQueryable();

                items = Data.EntityPatch.ApplyTo<SmartClinic.Server.Models.SmartClinicDB.Patient>(Request, items);

                var firstItem = items.FirstOrDefault();

                if (firstItem == null)
                {
                    return StatusCode((int)HttpStatusCode.PreconditionFailed);
                }
                this.OnPatientUpdated(item);
                this.context.Patients.Update(item);
                this.context.SaveChanges();

                var itemToReturn = this.context.Patients.Where(i => i.PatientId == key);
                Request.QueryString = Request.QueryString.Add("$expand", "BloodGroup,Country,EmergencyContactRelationship,Gender,Genotype,InsuranceProvider,MaritalStatus,Occupation,State,AspNetTenant");
                this.OnAfterPatientUpdated(item);
                return new ObjectResult(SingleResult.Create(itemToReturn));
            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return BadRequest(ModelState);
            }
        }

        [HttpPatch("/odata/SmartClinicDB/Patients(PatientId={PatientId})")]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IActionResult PatchPatient(long key, [FromBody]Delta<SmartClinic.Server.Models.SmartClinicDB.Patient> patch)
        {
            try
            {
                if(!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var items = this.context.Patients
                    .Where(i => i.PatientId == key)
                    .AsQueryable();

                items = Data.EntityPatch.ApplyTo<SmartClinic.Server.Models.SmartClinicDB.Patient>(Request, items);

                var item = items.FirstOrDefault();

                if (item == null)
                {
                    return StatusCode((int)HttpStatusCode.PreconditionFailed);
                }
                patch.Patch(item);

                this.OnPatientUpdated(item);
                this.context.Patients.Update(item);
                this.context.SaveChanges();

                var itemToReturn = this.context.Patients.Where(i => i.PatientId == key);
                Request.QueryString = Request.QueryString.Add("$expand", "BloodGroup,Country,EmergencyContactRelationship,Gender,Genotype,InsuranceProvider,MaritalStatus,Occupation,State,AspNetTenant");
                this.OnAfterPatientUpdated(item);
                return new ObjectResult(SingleResult.Create(itemToReturn));
            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return BadRequest(ModelState);
            }
        }

        partial void OnPatientCreated(SmartClinic.Server.Models.SmartClinicDB.Patient item);
        partial void OnAfterPatientCreated(SmartClinic.Server.Models.SmartClinicDB.Patient item);

        [HttpPost]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IActionResult Post([FromBody] SmartClinic.Server.Models.SmartClinicDB.Patient item)
        {
            try
            {
                if(!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (item == null)
                {
                    return BadRequest();
                }

                this.OnPatientCreated(item);
                this.context.Patients.Add(item);
                this.context.SaveChanges();

                var itemToReturn = this.context.Patients.Where(i => i.PatientId == item.PatientId);

                Request.QueryString = Request.QueryString.Add("$expand", "BloodGroup,Country,EmergencyContactRelationship,Gender,Genotype,InsuranceProvider,MaritalStatus,Occupation,State,AspNetTenant");

                this.OnAfterPatientCreated(item);

                return new ObjectResult(SingleResult.Create(itemToReturn))
                {
                    StatusCode = 201
                };
            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return BadRequest(ModelState);
            }
        }
    }
}
