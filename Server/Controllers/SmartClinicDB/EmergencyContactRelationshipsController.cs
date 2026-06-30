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
    [Route("odata/SmartClinicDB/EmergencyContactRelationships")]
    public partial class EmergencyContactRelationshipsController : ODataController
    {
        private SmartClinic.Server.Data.SmartClinicDBContext context;

        public EmergencyContactRelationshipsController(SmartClinic.Server.Data.SmartClinicDBContext context)
        {
            this.context = context;
        }

    
        [HttpGet]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IEnumerable<SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship> GetEmergencyContactRelationships()
        {
            var items = this.context.EmergencyContactRelationships.AsQueryable<SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship>();
            this.OnEmergencyContactRelationshipsRead(ref items);

            return items;
        }

        partial void OnEmergencyContactRelationshipsRead(ref IQueryable<SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship> items);

        partial void OnEmergencyContactRelationshipGet(ref SingleResult<SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship> item);

        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        [HttpGet("/odata/SmartClinicDB/EmergencyContactRelationships(EmergencyContactRelationshipId={EmergencyContactRelationshipId})")]
        public SingleResult<SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship> GetEmergencyContactRelationship(byte key)
        {
            var items = this.context.EmergencyContactRelationships.Where(i => i.EmergencyContactRelationshipId == key);
            var result = SingleResult.Create(items);

            OnEmergencyContactRelationshipGet(ref result);

            return result;
        }
        partial void OnEmergencyContactRelationshipDeleted(SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship item);
        partial void OnAfterEmergencyContactRelationshipDeleted(SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship item);

        [HttpDelete("/odata/SmartClinicDB/EmergencyContactRelationships(EmergencyContactRelationshipId={EmergencyContactRelationshipId})")]
        public IActionResult DeleteEmergencyContactRelationship(byte key)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }


                var items = this.context.EmergencyContactRelationships
                    .Where(i => i.EmergencyContactRelationshipId == key)
                    .Include(i => i.Patients)
                    .AsQueryable();

                items = Data.EntityPatch.ApplyTo<SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship>(Request, items);

                var item = items.FirstOrDefault();

                if (item == null)
                {
                    return StatusCode((int)HttpStatusCode.PreconditionFailed);
                }
                this.OnEmergencyContactRelationshipDeleted(item);
                this.context.EmergencyContactRelationships.Remove(item);
                this.context.SaveChanges();
                this.OnAfterEmergencyContactRelationshipDeleted(item);

                return new NoContentResult();

            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return BadRequest(ModelState);
            }
        }

        partial void OnEmergencyContactRelationshipUpdated(SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship item);
        partial void OnAfterEmergencyContactRelationshipUpdated(SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship item);

        [HttpPut("/odata/SmartClinicDB/EmergencyContactRelationships(EmergencyContactRelationshipId={EmergencyContactRelationshipId})")]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IActionResult PutEmergencyContactRelationship(byte key, [FromBody]SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship item)
        {
            try
            {
                if(!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var items = this.context.EmergencyContactRelationships
                    .Where(i => i.EmergencyContactRelationshipId == key)
                    .AsQueryable();

                items = Data.EntityPatch.ApplyTo<SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship>(Request, items);

                var firstItem = items.FirstOrDefault();

                if (firstItem == null)
                {
                    return StatusCode((int)HttpStatusCode.PreconditionFailed);
                }
                this.OnEmergencyContactRelationshipUpdated(item);
                this.context.EmergencyContactRelationships.Update(item);
                this.context.SaveChanges();

                var itemToReturn = this.context.EmergencyContactRelationships.Where(i => i.EmergencyContactRelationshipId == key);
                
                this.OnAfterEmergencyContactRelationshipUpdated(item);
                return new ObjectResult(SingleResult.Create(itemToReturn));
            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return BadRequest(ModelState);
            }
        }

        [HttpPatch("/odata/SmartClinicDB/EmergencyContactRelationships(EmergencyContactRelationshipId={EmergencyContactRelationshipId})")]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IActionResult PatchEmergencyContactRelationship(byte key, [FromBody]Delta<SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship> patch)
        {
            try
            {
                if(!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var items = this.context.EmergencyContactRelationships
                    .Where(i => i.EmergencyContactRelationshipId == key)
                    .AsQueryable();

                items = Data.EntityPatch.ApplyTo<SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship>(Request, items);

                var item = items.FirstOrDefault();

                if (item == null)
                {
                    return StatusCode((int)HttpStatusCode.PreconditionFailed);
                }
                patch.Patch(item);

                this.OnEmergencyContactRelationshipUpdated(item);
                this.context.EmergencyContactRelationships.Update(item);
                this.context.SaveChanges();

                var itemToReturn = this.context.EmergencyContactRelationships.Where(i => i.EmergencyContactRelationshipId == key);
                
                this.OnAfterEmergencyContactRelationshipUpdated(item);
                return new ObjectResult(SingleResult.Create(itemToReturn));
            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return BadRequest(ModelState);
            }
        }

        partial void OnEmergencyContactRelationshipCreated(SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship item);
        partial void OnAfterEmergencyContactRelationshipCreated(SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship item);

        [HttpPost]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IActionResult Post([FromBody] SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship item)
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

                this.OnEmergencyContactRelationshipCreated(item);
                this.context.EmergencyContactRelationships.Add(item);
                this.context.SaveChanges();

                var itemToReturn = this.context.EmergencyContactRelationships.Where(i => i.EmergencyContactRelationshipId == item.EmergencyContactRelationshipId);

                

                this.OnAfterEmergencyContactRelationshipCreated(item);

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
