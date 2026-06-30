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
    [Route("odata/SmartClinicDB/InsuranceProviders")]
    public partial class InsuranceProvidersController : ODataController
    {
        private SmartClinic.Server.Data.SmartClinicDBContext context;

        public InsuranceProvidersController(SmartClinic.Server.Data.SmartClinicDBContext context)
        {
            this.context = context;
        }

    
        [HttpGet]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IEnumerable<SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider> GetInsuranceProviders()
        {
            var items = this.context.InsuranceProviders.AsQueryable<SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider>();
            this.OnInsuranceProvidersRead(ref items);

            return items;
        }

        partial void OnInsuranceProvidersRead(ref IQueryable<SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider> items);

        partial void OnInsuranceProviderGet(ref SingleResult<SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider> item);

        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        [HttpGet("/odata/SmartClinicDB/InsuranceProviders(InsuranceProviderId={InsuranceProviderId})")]
        public SingleResult<SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider> GetInsuranceProvider(int key)
        {
            var items = this.context.InsuranceProviders.Where(i => i.InsuranceProviderId == key);
            var result = SingleResult.Create(items);

            OnInsuranceProviderGet(ref result);

            return result;
        }
        partial void OnInsuranceProviderDeleted(SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider item);
        partial void OnAfterInsuranceProviderDeleted(SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider item);

        [HttpDelete("/odata/SmartClinicDB/InsuranceProviders(InsuranceProviderId={InsuranceProviderId})")]
        public IActionResult DeleteInsuranceProvider(int key)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }


                var items = this.context.InsuranceProviders
                    .Where(i => i.InsuranceProviderId == key)
                    .Include(i => i.Patients)
                    .AsQueryable();

                items = Data.EntityPatch.ApplyTo<SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider>(Request, items);

                var item = items.FirstOrDefault();

                if (item == null)
                {
                    return StatusCode((int)HttpStatusCode.PreconditionFailed);
                }
                this.OnInsuranceProviderDeleted(item);
                this.context.InsuranceProviders.Remove(item);
                this.context.SaveChanges();
                this.OnAfterInsuranceProviderDeleted(item);

                return new NoContentResult();

            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return BadRequest(ModelState);
            }
        }

        partial void OnInsuranceProviderUpdated(SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider item);
        partial void OnAfterInsuranceProviderUpdated(SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider item);

        [HttpPut("/odata/SmartClinicDB/InsuranceProviders(InsuranceProviderId={InsuranceProviderId})")]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IActionResult PutInsuranceProvider(int key, [FromBody]SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider item)
        {
            try
            {
                if(!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var items = this.context.InsuranceProviders
                    .Where(i => i.InsuranceProviderId == key)
                    .AsQueryable();

                items = Data.EntityPatch.ApplyTo<SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider>(Request, items);

                var firstItem = items.FirstOrDefault();

                if (firstItem == null)
                {
                    return StatusCode((int)HttpStatusCode.PreconditionFailed);
                }
                this.OnInsuranceProviderUpdated(item);
                this.context.InsuranceProviders.Update(item);
                this.context.SaveChanges();

                var itemToReturn = this.context.InsuranceProviders.Where(i => i.InsuranceProviderId == key);
                
                this.OnAfterInsuranceProviderUpdated(item);
                return new ObjectResult(SingleResult.Create(itemToReturn));
            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return BadRequest(ModelState);
            }
        }

        [HttpPatch("/odata/SmartClinicDB/InsuranceProviders(InsuranceProviderId={InsuranceProviderId})")]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IActionResult PatchInsuranceProvider(int key, [FromBody]Delta<SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider> patch)
        {
            try
            {
                if(!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var items = this.context.InsuranceProviders
                    .Where(i => i.InsuranceProviderId == key)
                    .AsQueryable();

                items = Data.EntityPatch.ApplyTo<SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider>(Request, items);

                var item = items.FirstOrDefault();

                if (item == null)
                {
                    return StatusCode((int)HttpStatusCode.PreconditionFailed);
                }
                patch.Patch(item);

                this.OnInsuranceProviderUpdated(item);
                this.context.InsuranceProviders.Update(item);
                this.context.SaveChanges();

                var itemToReturn = this.context.InsuranceProviders.Where(i => i.InsuranceProviderId == key);
                
                this.OnAfterInsuranceProviderUpdated(item);
                return new ObjectResult(SingleResult.Create(itemToReturn));
            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return BadRequest(ModelState);
            }
        }

        partial void OnInsuranceProviderCreated(SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider item);
        partial void OnAfterInsuranceProviderCreated(SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider item);

        [HttpPost]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IActionResult Post([FromBody] SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider item)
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

                this.OnInsuranceProviderCreated(item);
                this.context.InsuranceProviders.Add(item);
                this.context.SaveChanges();

                var itemToReturn = this.context.InsuranceProviders.Where(i => i.InsuranceProviderId == item.InsuranceProviderId);

                

                this.OnAfterInsuranceProviderCreated(item);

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
