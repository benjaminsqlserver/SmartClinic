using System;
using System.Data;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Components;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Radzen;

using SmartClinic.Server.Data;

namespace SmartClinic.Server
{
    public partial class SmartClinicDBService
    {
        SmartClinicDBContext Context
        {
           get
           {
             return this.context;
           }
        }

        private readonly SmartClinicDBContext context;
        private readonly NavigationManager navigationManager;

        public SmartClinicDBService(SmartClinicDBContext context, NavigationManager navigationManager)
        {
            this.context = context;
            this.navigationManager = navigationManager;
        }

        public void Reset() => Context.ChangeTracker.Entries().Where(e => e.Entity != null).ToList().ForEach(e => e.State = EntityState.Detached);

        public void ApplyQuery<T>(ref IQueryable<T> items, Query query = null)
        {
            if (query != null)
            {
                if (!string.IsNullOrEmpty(query.Filter))
                {
                    if (query.FilterParameters != null)
                    {
                        items = items.Where(query.Filter, query.FilterParameters);
                    }
                    else
                    {
                        items = items.Where(query.Filter);
                    }
                }

                if (!string.IsNullOrEmpty(query.OrderBy))
                {
                    items = items.OrderBy(query.OrderBy);
                }

                if (query.Skip.HasValue)
                {
                    items = items.Skip(query.Skip.Value);
                }

                if (query.Top.HasValue)
                {
                    items = items.Take(query.Top.Value);
                }
            }
        }


        public async Task ExportHepzibenAppsToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/hepzibenapps/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/hepzibenapps/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportHepzibenAppsToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/hepzibenapps/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/hepzibenapps/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnHepzibenAppsRead(ref IQueryable<SmartClinic.Server.Models.SmartClinicDB.HepzibenApp> items);

        public async Task<IQueryable<SmartClinic.Server.Models.SmartClinicDB.HepzibenApp>> GetHepzibenApps(Query query = null)
        {
            var items = Context.HepzibenApps.AsQueryable();


            if (query != null)
            {
                if (!string.IsNullOrEmpty(query.Expand))
                {
                    var propertiesToExpand = query.Expand.Split(',');
                    foreach(var p in propertiesToExpand)
                    {
                        items = items.Include(p.Trim());
                    }
                }

                ApplyQuery(ref items, query);
            }

            OnHepzibenAppsRead(ref items);

            return await Task.FromResult(items);
        }

        partial void OnHepzibenAppGet(SmartClinic.Server.Models.SmartClinicDB.HepzibenApp item);
        partial void OnGetHepzibenAppByAppId(ref IQueryable<SmartClinic.Server.Models.SmartClinicDB.HepzibenApp> items);


        public async Task<SmartClinic.Server.Models.SmartClinicDB.HepzibenApp> GetHepzibenAppByAppId(long appid)
        {
            var items = Context.HepzibenApps
                              .AsNoTracking()
                              .Where(i => i.AppId == appid);

 
            OnGetHepzibenAppByAppId(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnHepzibenAppGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnHepzibenAppCreated(SmartClinic.Server.Models.SmartClinicDB.HepzibenApp item);
        partial void OnAfterHepzibenAppCreated(SmartClinic.Server.Models.SmartClinicDB.HepzibenApp item);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.HepzibenApp> CreateHepzibenApp(SmartClinic.Server.Models.SmartClinicDB.HepzibenApp hepzibenapp)
        {
            OnHepzibenAppCreated(hepzibenapp);

            var existingItem = Context.HepzibenApps
                              .Where(i => i.AppId == hepzibenapp.AppId)
                              .FirstOrDefault();

            if (existingItem != null)
            {
               throw new Exception("Item already available");
            }            

            try
            {
                Context.HepzibenApps.Add(hepzibenapp);
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(hepzibenapp).State = EntityState.Detached;
                throw;
            }

            OnAfterHepzibenAppCreated(hepzibenapp);

            return hepzibenapp;
        }

        public async Task<SmartClinic.Server.Models.SmartClinicDB.HepzibenApp> CancelHepzibenAppChanges(SmartClinic.Server.Models.SmartClinicDB.HepzibenApp item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
              entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
              entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnHepzibenAppUpdated(SmartClinic.Server.Models.SmartClinicDB.HepzibenApp item);
        partial void OnAfterHepzibenAppUpdated(SmartClinic.Server.Models.SmartClinicDB.HepzibenApp item);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.HepzibenApp> UpdateHepzibenApp(long appid, SmartClinic.Server.Models.SmartClinicDB.HepzibenApp hepzibenapp)
        {
            OnHepzibenAppUpdated(hepzibenapp);

            var itemToUpdate = Context.HepzibenApps
                              .Where(i => i.AppId == hepzibenapp.AppId)
                              .FirstOrDefault();

            if (itemToUpdate == null)
            {
               throw new Exception("Item no longer available");
            }
                
            var entryToUpdate = Context.Entry(itemToUpdate);
            entryToUpdate.CurrentValues.SetValues(hepzibenapp);
            entryToUpdate.State = EntityState.Modified;

            Context.SaveChanges();

            OnAfterHepzibenAppUpdated(hepzibenapp);

            return hepzibenapp;
        }

        partial void OnHepzibenAppDeleted(SmartClinic.Server.Models.SmartClinicDB.HepzibenApp item);
        partial void OnAfterHepzibenAppDeleted(SmartClinic.Server.Models.SmartClinicDB.HepzibenApp item);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.HepzibenApp> DeleteHepzibenApp(long appid)
        {
            var itemToDelete = Context.HepzibenApps
                              .Where(i => i.AppId == appid)
                              .FirstOrDefault();

            if (itemToDelete == null)
            {
               throw new Exception("Item no longer available");
            }

            OnHepzibenAppDeleted(itemToDelete);


            Context.HepzibenApps.Remove(itemToDelete);

            try
            {
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(itemToDelete).State = EntityState.Unchanged;
                throw;
            }

            OnAfterHepzibenAppDeleted(itemToDelete);

            return itemToDelete;
        }
        }
}