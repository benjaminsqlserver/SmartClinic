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
    [Route("odata/SmartClinicDB/Genotypes")]
    public partial class GenotypesController : ODataController
    {
        private SmartClinic.Server.Data.SmartClinicDBContext context;

        public GenotypesController(SmartClinic.Server.Data.SmartClinicDBContext context)
        {
            this.context = context;
        }

    
        [HttpGet]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IEnumerable<SmartClinic.Server.Models.SmartClinicDB.Genotype> GetGenotypes()
        {
            var items = this.context.Genotypes.AsQueryable<SmartClinic.Server.Models.SmartClinicDB.Genotype>();
            this.OnGenotypesRead(ref items);

            return items;
        }

        partial void OnGenotypesRead(ref IQueryable<SmartClinic.Server.Models.SmartClinicDB.Genotype> items);

        partial void OnGenotypeGet(ref SingleResult<SmartClinic.Server.Models.SmartClinicDB.Genotype> item);

        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        [HttpGet("/odata/SmartClinicDB/Genotypes(GenotypeId={GenotypeId})")]
        public SingleResult<SmartClinic.Server.Models.SmartClinicDB.Genotype> GetGenotype(byte key)
        {
            var items = this.context.Genotypes.Where(i => i.GenotypeId == key);
            var result = SingleResult.Create(items);

            OnGenotypeGet(ref result);

            return result;
        }
        partial void OnGenotypeDeleted(SmartClinic.Server.Models.SmartClinicDB.Genotype item);
        partial void OnAfterGenotypeDeleted(SmartClinic.Server.Models.SmartClinicDB.Genotype item);

        [HttpDelete("/odata/SmartClinicDB/Genotypes(GenotypeId={GenotypeId})")]
        public IActionResult DeleteGenotype(byte key)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }


                var items = this.context.Genotypes
                    .Where(i => i.GenotypeId == key)
                    .Include(i => i.Patients)
                    .AsQueryable();

                items = Data.EntityPatch.ApplyTo<SmartClinic.Server.Models.SmartClinicDB.Genotype>(Request, items);

                var item = items.FirstOrDefault();

                if (item == null)
                {
                    return StatusCode((int)HttpStatusCode.PreconditionFailed);
                }
                this.OnGenotypeDeleted(item);
                this.context.Genotypes.Remove(item);
                this.context.SaveChanges();
                this.OnAfterGenotypeDeleted(item);

                return new NoContentResult();

            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return BadRequest(ModelState);
            }
        }

        partial void OnGenotypeUpdated(SmartClinic.Server.Models.SmartClinicDB.Genotype item);
        partial void OnAfterGenotypeUpdated(SmartClinic.Server.Models.SmartClinicDB.Genotype item);

        [HttpPut("/odata/SmartClinicDB/Genotypes(GenotypeId={GenotypeId})")]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IActionResult PutGenotype(byte key, [FromBody]SmartClinic.Server.Models.SmartClinicDB.Genotype item)
        {
            try
            {
                if(!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var items = this.context.Genotypes
                    .Where(i => i.GenotypeId == key)
                    .AsQueryable();

                items = Data.EntityPatch.ApplyTo<SmartClinic.Server.Models.SmartClinicDB.Genotype>(Request, items);

                var firstItem = items.FirstOrDefault();

                if (firstItem == null)
                {
                    return StatusCode((int)HttpStatusCode.PreconditionFailed);
                }
                this.OnGenotypeUpdated(item);
                this.context.Genotypes.Update(item);
                this.context.SaveChanges();

                var itemToReturn = this.context.Genotypes.Where(i => i.GenotypeId == key);
                
                this.OnAfterGenotypeUpdated(item);
                return new ObjectResult(SingleResult.Create(itemToReturn));
            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return BadRequest(ModelState);
            }
        }

        [HttpPatch("/odata/SmartClinicDB/Genotypes(GenotypeId={GenotypeId})")]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IActionResult PatchGenotype(byte key, [FromBody]Delta<SmartClinic.Server.Models.SmartClinicDB.Genotype> patch)
        {
            try
            {
                if(!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var items = this.context.Genotypes
                    .Where(i => i.GenotypeId == key)
                    .AsQueryable();

                items = Data.EntityPatch.ApplyTo<SmartClinic.Server.Models.SmartClinicDB.Genotype>(Request, items);

                var item = items.FirstOrDefault();

                if (item == null)
                {
                    return StatusCode((int)HttpStatusCode.PreconditionFailed);
                }
                patch.Patch(item);

                this.OnGenotypeUpdated(item);
                this.context.Genotypes.Update(item);
                this.context.SaveChanges();

                var itemToReturn = this.context.Genotypes.Where(i => i.GenotypeId == key);
                
                this.OnAfterGenotypeUpdated(item);
                return new ObjectResult(SingleResult.Create(itemToReturn));
            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return BadRequest(ModelState);
            }
        }

        partial void OnGenotypeCreated(SmartClinic.Server.Models.SmartClinicDB.Genotype item);
        partial void OnAfterGenotypeCreated(SmartClinic.Server.Models.SmartClinicDB.Genotype item);

        [HttpPost]
        [EnableQuery(MaxExpansionDepth=10,MaxAnyAllExpressionDepth=10,MaxNodeCount=1000)]
        public IActionResult Post([FromBody] SmartClinic.Server.Models.SmartClinicDB.Genotype item)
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

                this.OnGenotypeCreated(item);
                this.context.Genotypes.Add(item);
                this.context.SaveChanges();

                var itemToReturn = this.context.Genotypes.Where(i => i.GenotypeId == item.GenotypeId);

                

                this.OnAfterGenotypeCreated(item);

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
