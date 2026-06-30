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
    [Route("odata/SmartClinicDB/BloodGroups")]
    public partial class BloodGroupsController : ODataController
    {
        private SmartClinic.Server.Data.SmartClinicDBContext context;

        public BloodGroupsController(SmartClinic.Server.Data.SmartClinicDBContext context)
        {
            this.context = context;
        }

    
        [HttpGet]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IEnumerable<SmartClinic.Server.Models.SmartClinicDB.BloodGroup> GetBloodGroups()
        {
            var items = this.context.BloodGroups.AsQueryable<SmartClinic.Server.Models.SmartClinicDB.BloodGroup>();
            this.OnBloodGroupsRead(ref items);

            return items;
        }

        partial void OnBloodGroupsRead(ref IQueryable<SmartClinic.Server.Models.SmartClinicDB.BloodGroup> items);

        partial void OnBloodGroupGet(ref SingleResult<SmartClinic.Server.Models.SmartClinicDB.BloodGroup> item);

        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        [HttpGet("/odata/SmartClinicDB/BloodGroups(BloodGroupId={BloodGroupId})")]
        public SingleResult<SmartClinic.Server.Models.SmartClinicDB.BloodGroup> GetBloodGroup(byte key)
        {
            var items = this.context.BloodGroups.Where(i => i.BloodGroupId == key);
            var result = SingleResult.Create(items);

            OnBloodGroupGet(ref result);

            return result;
        }
        partial void OnBloodGroupDeleted(SmartClinic.Server.Models.SmartClinicDB.BloodGroup item);
        partial void OnAfterBloodGroupDeleted(SmartClinic.Server.Models.SmartClinicDB.BloodGroup item);

        [HttpDelete("/odata/SmartClinicDB/BloodGroups(BloodGroupId={BloodGroupId})")]
        public IActionResult DeleteBloodGroup(byte key)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }


                var items = this.context.BloodGroups
                    .Where(i => i.BloodGroupId == key)
                    .Include(i => i.Patients)
                    .AsQueryable();

                items = Data.EntityPatch.ApplyTo<SmartClinic.Server.Models.SmartClinicDB.BloodGroup>(Request, items);

                var item = items.FirstOrDefault();

                if (item == null)
                {
                    return StatusCode((int)HttpStatusCode.PreconditionFailed);
                }
                this.OnBloodGroupDeleted(item);
                this.context.BloodGroups.Remove(item);
                this.context.SaveChanges();
                this.OnAfterBloodGroupDeleted(item);

                return new NoContentResult();

            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return BadRequest(ModelState);
            }
        }

        partial void OnBloodGroupUpdated(SmartClinic.Server.Models.SmartClinicDB.BloodGroup item);
        partial void OnAfterBloodGroupUpdated(SmartClinic.Server.Models.SmartClinicDB.BloodGroup item);

        [HttpPut("/odata/SmartClinicDB/BloodGroups(BloodGroupId={BloodGroupId})")]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IActionResult PutBloodGroup(byte key, [FromBody]SmartClinic.Server.Models.SmartClinicDB.BloodGroup item)
        {
            try
            {
                if(!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var items = this.context.BloodGroups
                    .Where(i => i.BloodGroupId == key)
                    .AsQueryable();

                items = Data.EntityPatch.ApplyTo<SmartClinic.Server.Models.SmartClinicDB.BloodGroup>(Request, items);

                var firstItem = items.FirstOrDefault();

                if (firstItem == null)
                {
                    return StatusCode((int)HttpStatusCode.PreconditionFailed);
                }
                this.OnBloodGroupUpdated(item);
                this.context.BloodGroups.Update(item);
                this.context.SaveChanges();

                var itemToReturn = this.context.BloodGroups.Where(i => i.BloodGroupId == key);
                
                this.OnAfterBloodGroupUpdated(item);
                return new ObjectResult(SingleResult.Create(itemToReturn));
            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return BadRequest(ModelState);
            }
        }

        [HttpPatch("/odata/SmartClinicDB/BloodGroups(BloodGroupId={BloodGroupId})")]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IActionResult PatchBloodGroup(byte key, [FromBody]Delta<SmartClinic.Server.Models.SmartClinicDB.BloodGroup> patch)
        {
            try
            {
                if(!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var items = this.context.BloodGroups
                    .Where(i => i.BloodGroupId == key)
                    .AsQueryable();

                items = Data.EntityPatch.ApplyTo<SmartClinic.Server.Models.SmartClinicDB.BloodGroup>(Request, items);

                var item = items.FirstOrDefault();

                if (item == null)
                {
                    return StatusCode((int)HttpStatusCode.PreconditionFailed);
                }
                patch.Patch(item);

                this.OnBloodGroupUpdated(item);
                this.context.BloodGroups.Update(item);
                this.context.SaveChanges();

                var itemToReturn = this.context.BloodGroups.Where(i => i.BloodGroupId == key);
                
                this.OnAfterBloodGroupUpdated(item);
                return new ObjectResult(SingleResult.Create(itemToReturn));
            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return BadRequest(ModelState);
            }
        }

        partial void OnBloodGroupCreated(SmartClinic.Server.Models.SmartClinicDB.BloodGroup item);
        partial void OnAfterBloodGroupCreated(SmartClinic.Server.Models.SmartClinicDB.BloodGroup item);

        [HttpPost]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IActionResult Post([FromBody] SmartClinic.Server.Models.SmartClinicDB.BloodGroup item)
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

                this.OnBloodGroupCreated(item);
                this.context.BloodGroups.Add(item);
                this.context.SaveChanges();

                var itemToReturn = this.context.BloodGroups.Where(i => i.BloodGroupId == item.BloodGroupId);

                

                this.OnAfterBloodGroupCreated(item);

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
