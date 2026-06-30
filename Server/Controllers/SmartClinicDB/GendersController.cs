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
    [Route("odata/SmartClinicDB/Genders")]
    public partial class GendersController : ODataController
    {
        private SmartClinic.Server.Data.SmartClinicDBContext context;

        public GendersController(SmartClinic.Server.Data.SmartClinicDBContext context)
        {
            this.context = context;
        }

    
        [HttpGet]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IEnumerable<SmartClinic.Server.Models.SmartClinicDB.Gender> GetGenders()
        {
            var items = this.context.Genders.AsQueryable<SmartClinic.Server.Models.SmartClinicDB.Gender>();
            this.OnGendersRead(ref items);

            return items;
        }

        partial void OnGendersRead(ref IQueryable<SmartClinic.Server.Models.SmartClinicDB.Gender> items);

        partial void OnGenderGet(ref SingleResult<SmartClinic.Server.Models.SmartClinicDB.Gender> item);

        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        [HttpGet("/odata/SmartClinicDB/Genders(GenderId={GenderId})")]
        public SingleResult<SmartClinic.Server.Models.SmartClinicDB.Gender> GetGender(byte key)
        {
            var items = this.context.Genders.Where(i => i.GenderId == key);
            var result = SingleResult.Create(items);

            OnGenderGet(ref result);

            return result;
        }
        partial void OnGenderDeleted(SmartClinic.Server.Models.SmartClinicDB.Gender item);
        partial void OnAfterGenderDeleted(SmartClinic.Server.Models.SmartClinicDB.Gender item);

        [HttpDelete("/odata/SmartClinicDB/Genders(GenderId={GenderId})")]
        public IActionResult DeleteGender(byte key)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }


                var items = this.context.Genders
                    .Where(i => i.GenderId == key)
                    .Include(i => i.Patients)
                    .AsQueryable();

                items = Data.EntityPatch.ApplyTo<SmartClinic.Server.Models.SmartClinicDB.Gender>(Request, items);

                var item = items.FirstOrDefault();

                if (item == null)
                {
                    return StatusCode((int)HttpStatusCode.PreconditionFailed);
                }
                this.OnGenderDeleted(item);
                this.context.Genders.Remove(item);
                this.context.SaveChanges();
                this.OnAfterGenderDeleted(item);

                return new NoContentResult();

            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return BadRequest(ModelState);
            }
        }

        partial void OnGenderUpdated(SmartClinic.Server.Models.SmartClinicDB.Gender item);
        partial void OnAfterGenderUpdated(SmartClinic.Server.Models.SmartClinicDB.Gender item);

        [HttpPut("/odata/SmartClinicDB/Genders(GenderId={GenderId})")]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IActionResult PutGender(byte key, [FromBody]SmartClinic.Server.Models.SmartClinicDB.Gender item)
        {
            try
            {
                if(!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var items = this.context.Genders
                    .Where(i => i.GenderId == key)
                    .AsQueryable();

                items = Data.EntityPatch.ApplyTo<SmartClinic.Server.Models.SmartClinicDB.Gender>(Request, items);

                var firstItem = items.FirstOrDefault();

                if (firstItem == null)
                {
                    return StatusCode((int)HttpStatusCode.PreconditionFailed);
                }
                this.OnGenderUpdated(item);
                this.context.Genders.Update(item);
                this.context.SaveChanges();

                var itemToReturn = this.context.Genders.Where(i => i.GenderId == key);
                
                this.OnAfterGenderUpdated(item);
                return new ObjectResult(SingleResult.Create(itemToReturn));
            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return BadRequest(ModelState);
            }
        }

        [HttpPatch("/odata/SmartClinicDB/Genders(GenderId={GenderId})")]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IActionResult PatchGender(byte key, [FromBody]Delta<SmartClinic.Server.Models.SmartClinicDB.Gender> patch)
        {
            try
            {
                if(!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var items = this.context.Genders
                    .Where(i => i.GenderId == key)
                    .AsQueryable();

                items = Data.EntityPatch.ApplyTo<SmartClinic.Server.Models.SmartClinicDB.Gender>(Request, items);

                var item = items.FirstOrDefault();

                if (item == null)
                {
                    return StatusCode((int)HttpStatusCode.PreconditionFailed);
                }
                patch.Patch(item);

                this.OnGenderUpdated(item);
                this.context.Genders.Update(item);
                this.context.SaveChanges();

                var itemToReturn = this.context.Genders.Where(i => i.GenderId == key);
                
                this.OnAfterGenderUpdated(item);
                return new ObjectResult(SingleResult.Create(itemToReturn));
            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return BadRequest(ModelState);
            }
        }

        partial void OnGenderCreated(SmartClinic.Server.Models.SmartClinicDB.Gender item);
        partial void OnAfterGenderCreated(SmartClinic.Server.Models.SmartClinicDB.Gender item);

        [HttpPost]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IActionResult Post([FromBody] SmartClinic.Server.Models.SmartClinicDB.Gender item)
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

                this.OnGenderCreated(item);
                this.context.Genders.Add(item);
                this.context.SaveChanges();

                var itemToReturn = this.context.Genders.Where(i => i.GenderId == item.GenderId);

                

                this.OnAfterGenderCreated(item);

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
