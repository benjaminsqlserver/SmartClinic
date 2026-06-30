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
    [Route("odata/SmartClinicDB/MaritalStatuses")]
    public partial class MaritalStatusesController : ODataController
    {
        private SmartClinic.Server.Data.SmartClinicDBContext context;

        public MaritalStatusesController(SmartClinic.Server.Data.SmartClinicDBContext context)
        {
            this.context = context;
        }

    
        [HttpGet]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IEnumerable<SmartClinic.Server.Models.SmartClinicDB.MaritalStatus> GetMaritalStatuses()
        {
            var items = this.context.MaritalStatuses.AsQueryable<SmartClinic.Server.Models.SmartClinicDB.MaritalStatus>();
            this.OnMaritalStatusesRead(ref items);

            return items;
        }

        partial void OnMaritalStatusesRead(ref IQueryable<SmartClinic.Server.Models.SmartClinicDB.MaritalStatus> items);

        partial void OnMaritalStatusGet(ref SingleResult<SmartClinic.Server.Models.SmartClinicDB.MaritalStatus> item);

        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        [HttpGet("/odata/SmartClinicDB/MaritalStatuses(MaritalStatusId={MaritalStatusId})")]
        public SingleResult<SmartClinic.Server.Models.SmartClinicDB.MaritalStatus> GetMaritalStatus(byte key)
        {
            var items = this.context.MaritalStatuses.Where(i => i.MaritalStatusId == key);
            var result = SingleResult.Create(items);

            OnMaritalStatusGet(ref result);

            return result;
        }
        partial void OnMaritalStatusDeleted(SmartClinic.Server.Models.SmartClinicDB.MaritalStatus item);
        partial void OnAfterMaritalStatusDeleted(SmartClinic.Server.Models.SmartClinicDB.MaritalStatus item);

        [HttpDelete("/odata/SmartClinicDB/MaritalStatuses(MaritalStatusId={MaritalStatusId})")]
        public IActionResult DeleteMaritalStatus(byte key)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }


                var items = this.context.MaritalStatuses
                    .Where(i => i.MaritalStatusId == key)
                    .Include(i => i.Patients)
                    .AsQueryable();

                items = Data.EntityPatch.ApplyTo<SmartClinic.Server.Models.SmartClinicDB.MaritalStatus>(Request, items);

                var item = items.FirstOrDefault();

                if (item == null)
                {
                    return StatusCode((int)HttpStatusCode.PreconditionFailed);
                }
                this.OnMaritalStatusDeleted(item);
                this.context.MaritalStatuses.Remove(item);
                this.context.SaveChanges();
                this.OnAfterMaritalStatusDeleted(item);

                return new NoContentResult();

            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return BadRequest(ModelState);
            }
        }

        partial void OnMaritalStatusUpdated(SmartClinic.Server.Models.SmartClinicDB.MaritalStatus item);
        partial void OnAfterMaritalStatusUpdated(SmartClinic.Server.Models.SmartClinicDB.MaritalStatus item);

        [HttpPut("/odata/SmartClinicDB/MaritalStatuses(MaritalStatusId={MaritalStatusId})")]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IActionResult PutMaritalStatus(byte key, [FromBody]SmartClinic.Server.Models.SmartClinicDB.MaritalStatus item)
        {
            try
            {
                if(!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var items = this.context.MaritalStatuses
                    .Where(i => i.MaritalStatusId == key)
                    .AsQueryable();

                items = Data.EntityPatch.ApplyTo<SmartClinic.Server.Models.SmartClinicDB.MaritalStatus>(Request, items);

                var firstItem = items.FirstOrDefault();

                if (firstItem == null)
                {
                    return StatusCode((int)HttpStatusCode.PreconditionFailed);
                }
                this.OnMaritalStatusUpdated(item);
                this.context.MaritalStatuses.Update(item);
                this.context.SaveChanges();

                var itemToReturn = this.context.MaritalStatuses.Where(i => i.MaritalStatusId == key);
                
                this.OnAfterMaritalStatusUpdated(item);
                return new ObjectResult(SingleResult.Create(itemToReturn));
            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return BadRequest(ModelState);
            }
        }

        [HttpPatch("/odata/SmartClinicDB/MaritalStatuses(MaritalStatusId={MaritalStatusId})")]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IActionResult PatchMaritalStatus(byte key, [FromBody]Delta<SmartClinic.Server.Models.SmartClinicDB.MaritalStatus> patch)
        {
            try
            {
                if(!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var items = this.context.MaritalStatuses
                    .Where(i => i.MaritalStatusId == key)
                    .AsQueryable();

                items = Data.EntityPatch.ApplyTo<SmartClinic.Server.Models.SmartClinicDB.MaritalStatus>(Request, items);

                var item = items.FirstOrDefault();

                if (item == null)
                {
                    return StatusCode((int)HttpStatusCode.PreconditionFailed);
                }
                patch.Patch(item);

                this.OnMaritalStatusUpdated(item);
                this.context.MaritalStatuses.Update(item);
                this.context.SaveChanges();

                var itemToReturn = this.context.MaritalStatuses.Where(i => i.MaritalStatusId == key);
                
                this.OnAfterMaritalStatusUpdated(item);
                return new ObjectResult(SingleResult.Create(itemToReturn));
            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return BadRequest(ModelState);
            }
        }

        partial void OnMaritalStatusCreated(SmartClinic.Server.Models.SmartClinicDB.MaritalStatus item);
        partial void OnAfterMaritalStatusCreated(SmartClinic.Server.Models.SmartClinicDB.MaritalStatus item);

        [HttpPost]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IActionResult Post([FromBody] SmartClinic.Server.Models.SmartClinicDB.MaritalStatus item)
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

                this.OnMaritalStatusCreated(item);
                this.context.MaritalStatuses.Add(item);
                this.context.SaveChanges();

                var itemToReturn = this.context.MaritalStatuses.Where(i => i.MaritalStatusId == item.MaritalStatusId);

                

                this.OnAfterMaritalStatusCreated(item);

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
