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
    [Route("odata/SmartClinicDB/HepzibenApps")]
    public partial class HepzibenAppsController : ODataController
    {
        private SmartClinic.Server.Data.SmartClinicDBContext context;

        public HepzibenAppsController(SmartClinic.Server.Data.SmartClinicDBContext context)
        {
            this.context = context;
        }

    
        [HttpGet]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IEnumerable<SmartClinic.Server.Models.SmartClinicDB.HepzibenApp> GetHepzibenApps()
        {
            var items = this.context.HepzibenApps.AsQueryable<SmartClinic.Server.Models.SmartClinicDB.HepzibenApp>();
            this.OnHepzibenAppsRead(ref items);

            return items;
        }

        partial void OnHepzibenAppsRead(ref IQueryable<SmartClinic.Server.Models.SmartClinicDB.HepzibenApp> items);

        partial void OnHepzibenAppGet(ref SingleResult<SmartClinic.Server.Models.SmartClinicDB.HepzibenApp> item);

        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        [HttpGet("/odata/SmartClinicDB/HepzibenApps(AppId={AppId})")]
        public SingleResult<SmartClinic.Server.Models.SmartClinicDB.HepzibenApp> GetHepzibenApp(long key)
        {
            var items = this.context.HepzibenApps.Where(i => i.AppId == key);
            var result = SingleResult.Create(items);

            OnHepzibenAppGet(ref result);

            return result;
        }
        partial void OnHepzibenAppDeleted(SmartClinic.Server.Models.SmartClinicDB.HepzibenApp item);
        partial void OnAfterHepzibenAppDeleted(SmartClinic.Server.Models.SmartClinicDB.HepzibenApp item);

        [HttpDelete("/odata/SmartClinicDB/HepzibenApps(AppId={AppId})")]
        public IActionResult DeleteHepzibenApp(long key)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }


                var items = this.context.HepzibenApps
                    .Where(i => i.AppId == key)
                    .AsQueryable();

                items = Data.EntityPatch.ApplyTo<SmartClinic.Server.Models.SmartClinicDB.HepzibenApp>(Request, items);

                var item = items.FirstOrDefault();

                if (item == null)
                {
                    return StatusCode((int)HttpStatusCode.PreconditionFailed);
                }
                this.OnHepzibenAppDeleted(item);
                this.context.HepzibenApps.Remove(item);
                this.context.SaveChanges();
                this.OnAfterHepzibenAppDeleted(item);

                return new NoContentResult();

            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return BadRequest(ModelState);
            }
        }

        partial void OnHepzibenAppUpdated(SmartClinic.Server.Models.SmartClinicDB.HepzibenApp item);
        partial void OnAfterHepzibenAppUpdated(SmartClinic.Server.Models.SmartClinicDB.HepzibenApp item);

        [HttpPut("/odata/SmartClinicDB/HepzibenApps(AppId={AppId})")]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IActionResult PutHepzibenApp(long key, [FromBody]SmartClinic.Server.Models.SmartClinicDB.HepzibenApp item)
        {
            try
            {
                if(!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var items = this.context.HepzibenApps
                    .Where(i => i.AppId == key)
                    .AsQueryable();

                items = Data.EntityPatch.ApplyTo<SmartClinic.Server.Models.SmartClinicDB.HepzibenApp>(Request, items);

                var firstItem = items.FirstOrDefault();

                if (firstItem == null)
                {
                    return StatusCode((int)HttpStatusCode.PreconditionFailed);
                }
                this.OnHepzibenAppUpdated(item);
                this.context.HepzibenApps.Update(item);
                this.context.SaveChanges();

                var itemToReturn = this.context.HepzibenApps.Where(i => i.AppId == key);
                
                this.OnAfterHepzibenAppUpdated(item);
                return new ObjectResult(SingleResult.Create(itemToReturn));
            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return BadRequest(ModelState);
            }
        }

        [HttpPatch("/odata/SmartClinicDB/HepzibenApps(AppId={AppId})")]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IActionResult PatchHepzibenApp(long key, [FromBody]Delta<SmartClinic.Server.Models.SmartClinicDB.HepzibenApp> patch)
        {
            try
            {
                if(!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var items = this.context.HepzibenApps
                    .Where(i => i.AppId == key)
                    .AsQueryable();

                items = Data.EntityPatch.ApplyTo<SmartClinic.Server.Models.SmartClinicDB.HepzibenApp>(Request, items);

                var item = items.FirstOrDefault();

                if (item == null)
                {
                    return StatusCode((int)HttpStatusCode.PreconditionFailed);
                }
                patch.Patch(item);

                this.OnHepzibenAppUpdated(item);
                this.context.HepzibenApps.Update(item);
                this.context.SaveChanges();

                var itemToReturn = this.context.HepzibenApps.Where(i => i.AppId == key);
                
                this.OnAfterHepzibenAppUpdated(item);
                return new ObjectResult(SingleResult.Create(itemToReturn));
            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return BadRequest(ModelState);
            }
        }

        partial void OnHepzibenAppCreated(SmartClinic.Server.Models.SmartClinicDB.HepzibenApp item);
        partial void OnAfterHepzibenAppCreated(SmartClinic.Server.Models.SmartClinicDB.HepzibenApp item);

        [HttpPost]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IActionResult Post([FromBody] SmartClinic.Server.Models.SmartClinicDB.HepzibenApp item)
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

                this.OnHepzibenAppCreated(item);
                this.context.HepzibenApps.Add(item);
                this.context.SaveChanges();

                var itemToReturn = this.context.HepzibenApps.Where(i => i.AppId == item.AppId);

                

                this.OnAfterHepzibenAppCreated(item);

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
