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
    [Route("odata/SmartClinicDB/Occupations")]
    public partial class OccupationsController : ODataController
    {
        private SmartClinic.Server.Data.SmartClinicDBContext context;

        public OccupationsController(SmartClinic.Server.Data.SmartClinicDBContext context)
        {
            this.context = context;
        }

    
        [HttpGet]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IEnumerable<SmartClinic.Server.Models.SmartClinicDB.Occupation> GetOccupations()
        {
            var items = this.context.Occupations.AsQueryable<SmartClinic.Server.Models.SmartClinicDB.Occupation>();
            this.OnOccupationsRead(ref items);

            return items;
        }

        partial void OnOccupationsRead(ref IQueryable<SmartClinic.Server.Models.SmartClinicDB.Occupation> items);

        partial void OnOccupationGet(ref SingleResult<SmartClinic.Server.Models.SmartClinicDB.Occupation> item);

        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        [HttpGet("/odata/SmartClinicDB/Occupations(OccupationId={OccupationId})")]
        public SingleResult<SmartClinic.Server.Models.SmartClinicDB.Occupation> GetOccupation(int key)
        {
            var items = this.context.Occupations.Where(i => i.OccupationId == key);
            var result = SingleResult.Create(items);

            OnOccupationGet(ref result);

            return result;
        }
        partial void OnOccupationDeleted(SmartClinic.Server.Models.SmartClinicDB.Occupation item);
        partial void OnAfterOccupationDeleted(SmartClinic.Server.Models.SmartClinicDB.Occupation item);

        [HttpDelete("/odata/SmartClinicDB/Occupations(OccupationId={OccupationId})")]
        public IActionResult DeleteOccupation(int key)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }


                var items = this.context.Occupations
                    .Where(i => i.OccupationId == key)
                    .Include(i => i.Patients)
                    .AsQueryable();

                items = Data.EntityPatch.ApplyTo<SmartClinic.Server.Models.SmartClinicDB.Occupation>(Request, items);

                var item = items.FirstOrDefault();

                if (item == null)
                {
                    return StatusCode((int)HttpStatusCode.PreconditionFailed);
                }
                this.OnOccupationDeleted(item);
                this.context.Occupations.Remove(item);
                this.context.SaveChanges();
                this.OnAfterOccupationDeleted(item);

                return new NoContentResult();

            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return BadRequest(ModelState);
            }
        }

        partial void OnOccupationUpdated(SmartClinic.Server.Models.SmartClinicDB.Occupation item);
        partial void OnAfterOccupationUpdated(SmartClinic.Server.Models.SmartClinicDB.Occupation item);

        [HttpPut("/odata/SmartClinicDB/Occupations(OccupationId={OccupationId})")]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IActionResult PutOccupation(int key, [FromBody]SmartClinic.Server.Models.SmartClinicDB.Occupation item)
        {
            try
            {
                if(!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var items = this.context.Occupations
                    .Where(i => i.OccupationId == key)
                    .AsQueryable();

                items = Data.EntityPatch.ApplyTo<SmartClinic.Server.Models.SmartClinicDB.Occupation>(Request, items);

                var firstItem = items.FirstOrDefault();

                if (firstItem == null)
                {
                    return StatusCode((int)HttpStatusCode.PreconditionFailed);
                }
                this.OnOccupationUpdated(item);
                this.context.Occupations.Update(item);
                this.context.SaveChanges();

                var itemToReturn = this.context.Occupations.Where(i => i.OccupationId == key);
                
                this.OnAfterOccupationUpdated(item);
                return new ObjectResult(SingleResult.Create(itemToReturn));
            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return BadRequest(ModelState);
            }
        }

        [HttpPatch("/odata/SmartClinicDB/Occupations(OccupationId={OccupationId})")]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IActionResult PatchOccupation(int key, [FromBody]Delta<SmartClinic.Server.Models.SmartClinicDB.Occupation> patch)
        {
            try
            {
                if(!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var items = this.context.Occupations
                    .Where(i => i.OccupationId == key)
                    .AsQueryable();

                items = Data.EntityPatch.ApplyTo<SmartClinic.Server.Models.SmartClinicDB.Occupation>(Request, items);

                var item = items.FirstOrDefault();

                if (item == null)
                {
                    return StatusCode((int)HttpStatusCode.PreconditionFailed);
                }
                patch.Patch(item);

                this.OnOccupationUpdated(item);
                this.context.Occupations.Update(item);
                this.context.SaveChanges();

                var itemToReturn = this.context.Occupations.Where(i => i.OccupationId == key);
                
                this.OnAfterOccupationUpdated(item);
                return new ObjectResult(SingleResult.Create(itemToReturn));
            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return BadRequest(ModelState);
            }
        }

        partial void OnOccupationCreated(SmartClinic.Server.Models.SmartClinicDB.Occupation item);
        partial void OnAfterOccupationCreated(SmartClinic.Server.Models.SmartClinicDB.Occupation item);

        [HttpPost]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IActionResult Post([FromBody] SmartClinic.Server.Models.SmartClinicDB.Occupation item)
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

                this.OnOccupationCreated(item);
                this.context.Occupations.Add(item);
                this.context.SaveChanges();

                var itemToReturn = this.context.Occupations.Where(i => i.OccupationId == item.OccupationId);

                

                this.OnAfterOccupationCreated(item);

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
