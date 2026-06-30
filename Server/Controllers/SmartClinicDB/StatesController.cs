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
    [Route("odata/SmartClinicDB/States")]
    public partial class StatesController : ODataController
    {
        private SmartClinic.Server.Data.SmartClinicDBContext context;

        public StatesController(SmartClinic.Server.Data.SmartClinicDBContext context)
        {
            this.context = context;
        }

    
        [HttpGet]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IEnumerable<SmartClinic.Server.Models.SmartClinicDB.State> GetStates()
        {
            var items = this.context.States.AsQueryable<SmartClinic.Server.Models.SmartClinicDB.State>();
            this.OnStatesRead(ref items);

            return items;
        }

        partial void OnStatesRead(ref IQueryable<SmartClinic.Server.Models.SmartClinicDB.State> items);

        partial void OnStateGet(ref SingleResult<SmartClinic.Server.Models.SmartClinicDB.State> item);

        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        [HttpGet("/odata/SmartClinicDB/States(StateId={StateId})")]
        public SingleResult<SmartClinic.Server.Models.SmartClinicDB.State> GetState(int key)
        {
            var items = this.context.States.Where(i => i.StateId == key);
            var result = SingleResult.Create(items);

            OnStateGet(ref result);

            return result;
        }
        partial void OnStateDeleted(SmartClinic.Server.Models.SmartClinicDB.State item);
        partial void OnAfterStateDeleted(SmartClinic.Server.Models.SmartClinicDB.State item);

        [HttpDelete("/odata/SmartClinicDB/States(StateId={StateId})")]
        public IActionResult DeleteState(int key)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }


                var items = this.context.States
                    .Where(i => i.StateId == key)
                    .Include(i => i.Patients)
                    .AsQueryable();

                items = Data.EntityPatch.ApplyTo<SmartClinic.Server.Models.SmartClinicDB.State>(Request, items);

                var item = items.FirstOrDefault();

                if (item == null)
                {
                    return StatusCode((int)HttpStatusCode.PreconditionFailed);
                }
                this.OnStateDeleted(item);
                this.context.States.Remove(item);
                this.context.SaveChanges();
                this.OnAfterStateDeleted(item);

                return new NoContentResult();

            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return BadRequest(ModelState);
            }
        }

        partial void OnStateUpdated(SmartClinic.Server.Models.SmartClinicDB.State item);
        partial void OnAfterStateUpdated(SmartClinic.Server.Models.SmartClinicDB.State item);

        [HttpPut("/odata/SmartClinicDB/States(StateId={StateId})")]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IActionResult PutState(int key, [FromBody]SmartClinic.Server.Models.SmartClinicDB.State item)
        {
            try
            {
                if(!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var items = this.context.States
                    .Where(i => i.StateId == key)
                    .AsQueryable();

                items = Data.EntityPatch.ApplyTo<SmartClinic.Server.Models.SmartClinicDB.State>(Request, items);

                var firstItem = items.FirstOrDefault();

                if (firstItem == null)
                {
                    return StatusCode((int)HttpStatusCode.PreconditionFailed);
                }
                this.OnStateUpdated(item);
                this.context.States.Update(item);
                this.context.SaveChanges();

                var itemToReturn = this.context.States.Where(i => i.StateId == key);
                Request.QueryString = Request.QueryString.Add("$expand", "Country");
                this.OnAfterStateUpdated(item);
                return new ObjectResult(SingleResult.Create(itemToReturn));
            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return BadRequest(ModelState);
            }
        }

        [HttpPatch("/odata/SmartClinicDB/States(StateId={StateId})")]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IActionResult PatchState(int key, [FromBody]Delta<SmartClinic.Server.Models.SmartClinicDB.State> patch)
        {
            try
            {
                if(!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var items = this.context.States
                    .Where(i => i.StateId == key)
                    .AsQueryable();

                items = Data.EntityPatch.ApplyTo<SmartClinic.Server.Models.SmartClinicDB.State>(Request, items);

                var item = items.FirstOrDefault();

                if (item == null)
                {
                    return StatusCode((int)HttpStatusCode.PreconditionFailed);
                }
                patch.Patch(item);

                this.OnStateUpdated(item);
                this.context.States.Update(item);
                this.context.SaveChanges();

                var itemToReturn = this.context.States.Where(i => i.StateId == key);
                Request.QueryString = Request.QueryString.Add("$expand", "Country");
                this.OnAfterStateUpdated(item);
                return new ObjectResult(SingleResult.Create(itemToReturn));
            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return BadRequest(ModelState);
            }
        }

        partial void OnStateCreated(SmartClinic.Server.Models.SmartClinicDB.State item);
        partial void OnAfterStateCreated(SmartClinic.Server.Models.SmartClinicDB.State item);

        [HttpPost]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IActionResult Post([FromBody] SmartClinic.Server.Models.SmartClinicDB.State item)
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

                this.OnStateCreated(item);
                this.context.States.Add(item);
                this.context.SaveChanges();

                var itemToReturn = this.context.States.Where(i => i.StateId == item.StateId);

                Request.QueryString = Request.QueryString.Add("$expand", "Country");

                this.OnAfterStateCreated(item);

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
