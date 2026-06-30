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
    
        public async Task ExportBloodGroupsToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/bloodgroups/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/bloodgroups/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportBloodGroupsToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/bloodgroups/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/bloodgroups/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnBloodGroupsRead(ref IQueryable<SmartClinic.Server.Models.SmartClinicDB.BloodGroup> items);

        public async Task<IQueryable<SmartClinic.Server.Models.SmartClinicDB.BloodGroup>> GetBloodGroups(Query query = null)
        {
            var items = Context.BloodGroups.AsQueryable();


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

            OnBloodGroupsRead(ref items);

            return await Task.FromResult(items);
        }

        partial void OnBloodGroupGet(SmartClinic.Server.Models.SmartClinicDB.BloodGroup item);
        partial void OnGetBloodGroupByBloodGroupId(ref IQueryable<SmartClinic.Server.Models.SmartClinicDB.BloodGroup> items);


        public async Task<SmartClinic.Server.Models.SmartClinicDB.BloodGroup> GetBloodGroupByBloodGroupId(byte bloodgroupid)
        {
            var items = Context.BloodGroups
                              .AsNoTracking()
                              .Where(i => i.BloodGroupId == bloodgroupid);

 
            OnGetBloodGroupByBloodGroupId(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnBloodGroupGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnBloodGroupCreated(SmartClinic.Server.Models.SmartClinicDB.BloodGroup item);
        partial void OnAfterBloodGroupCreated(SmartClinic.Server.Models.SmartClinicDB.BloodGroup item);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.BloodGroup> CreateBloodGroup(SmartClinic.Server.Models.SmartClinicDB.BloodGroup bloodgroup)
        {
            OnBloodGroupCreated(bloodgroup);

            var existingItem = Context.BloodGroups
                              .Where(i => i.BloodGroupId == bloodgroup.BloodGroupId)
                              .FirstOrDefault();

            if (existingItem != null)
            {
               throw new Exception("Item already available");
            }            

            try
            {
                Context.BloodGroups.Add(bloodgroup);
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(bloodgroup).State = EntityState.Detached;
                throw;
            }

            OnAfterBloodGroupCreated(bloodgroup);

            return bloodgroup;
        }

        public async Task<SmartClinic.Server.Models.SmartClinicDB.BloodGroup> CancelBloodGroupChanges(SmartClinic.Server.Models.SmartClinicDB.BloodGroup item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
              entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
              entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnBloodGroupUpdated(SmartClinic.Server.Models.SmartClinicDB.BloodGroup item);
        partial void OnAfterBloodGroupUpdated(SmartClinic.Server.Models.SmartClinicDB.BloodGroup item);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.BloodGroup> UpdateBloodGroup(byte bloodgroupid, SmartClinic.Server.Models.SmartClinicDB.BloodGroup bloodgroup)
        {
            OnBloodGroupUpdated(bloodgroup);

            var itemToUpdate = Context.BloodGroups
                              .Where(i => i.BloodGroupId == bloodgroup.BloodGroupId)
                              .FirstOrDefault();

            if (itemToUpdate == null)
            {
               throw new Exception("Item no longer available");
            }
                
            var entryToUpdate = Context.Entry(itemToUpdate);
            entryToUpdate.CurrentValues.SetValues(bloodgroup);
            entryToUpdate.State = EntityState.Modified;

            Context.SaveChanges();

            OnAfterBloodGroupUpdated(bloodgroup);

            return bloodgroup;
        }

        partial void OnBloodGroupDeleted(SmartClinic.Server.Models.SmartClinicDB.BloodGroup item);
        partial void OnAfterBloodGroupDeleted(SmartClinic.Server.Models.SmartClinicDB.BloodGroup item);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.BloodGroup> DeleteBloodGroup(byte bloodgroupid)
        {
            var itemToDelete = Context.BloodGroups
                              .Where(i => i.BloodGroupId == bloodgroupid)
                              .Include(i => i.Patients)
                              .FirstOrDefault();

            if (itemToDelete == null)
            {
               throw new Exception("Item no longer available");
            }

            OnBloodGroupDeleted(itemToDelete);


            Context.BloodGroups.Remove(itemToDelete);

            try
            {
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(itemToDelete).State = EntityState.Unchanged;
                throw;
            }

            OnAfterBloodGroupDeleted(itemToDelete);

            return itemToDelete;
        }
    
        public async Task ExportCountriesToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/countries/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/countries/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportCountriesToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/countries/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/countries/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnCountriesRead(ref IQueryable<SmartClinic.Server.Models.SmartClinicDB.Country> items);

        public async Task<IQueryable<SmartClinic.Server.Models.SmartClinicDB.Country>> GetCountries(Query query = null)
        {
            var items = Context.Countries.AsQueryable();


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

            OnCountriesRead(ref items);

            return await Task.FromResult(items);
        }

        partial void OnCountryGet(SmartClinic.Server.Models.SmartClinicDB.Country item);
        partial void OnGetCountryByCountryId(ref IQueryable<SmartClinic.Server.Models.SmartClinicDB.Country> items);


        public async Task<SmartClinic.Server.Models.SmartClinicDB.Country> GetCountryByCountryId(int countryid)
        {
            var items = Context.Countries
                              .AsNoTracking()
                              .Where(i => i.CountryId == countryid);

 
            OnGetCountryByCountryId(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnCountryGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnCountryCreated(SmartClinic.Server.Models.SmartClinicDB.Country item);
        partial void OnAfterCountryCreated(SmartClinic.Server.Models.SmartClinicDB.Country item);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.Country> CreateCountry(SmartClinic.Server.Models.SmartClinicDB.Country country)
        {
            OnCountryCreated(country);

            var existingItem = Context.Countries
                              .Where(i => i.CountryId == country.CountryId)
                              .FirstOrDefault();

            if (existingItem != null)
            {
               throw new Exception("Item already available");
            }            

            try
            {
                Context.Countries.Add(country);
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(country).State = EntityState.Detached;
                throw;
            }

            OnAfterCountryCreated(country);

            return country;
        }

        public async Task<SmartClinic.Server.Models.SmartClinicDB.Country> CancelCountryChanges(SmartClinic.Server.Models.SmartClinicDB.Country item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
              entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
              entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnCountryUpdated(SmartClinic.Server.Models.SmartClinicDB.Country item);
        partial void OnAfterCountryUpdated(SmartClinic.Server.Models.SmartClinicDB.Country item);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.Country> UpdateCountry(int countryid, SmartClinic.Server.Models.SmartClinicDB.Country country)
        {
            OnCountryUpdated(country);

            var itemToUpdate = Context.Countries
                              .Where(i => i.CountryId == country.CountryId)
                              .FirstOrDefault();

            if (itemToUpdate == null)
            {
               throw new Exception("Item no longer available");
            }
                
            var entryToUpdate = Context.Entry(itemToUpdate);
            entryToUpdate.CurrentValues.SetValues(country);
            entryToUpdate.State = EntityState.Modified;

            Context.SaveChanges();

            OnAfterCountryUpdated(country);

            return country;
        }

        partial void OnCountryDeleted(SmartClinic.Server.Models.SmartClinicDB.Country item);
        partial void OnAfterCountryDeleted(SmartClinic.Server.Models.SmartClinicDB.Country item);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.Country> DeleteCountry(int countryid)
        {
            var itemToDelete = Context.Countries
                              .Where(i => i.CountryId == countryid)
                              .Include(i => i.Patients)
                              .Include(i => i.States)
                              .FirstOrDefault();

            if (itemToDelete == null)
            {
               throw new Exception("Item no longer available");
            }

            OnCountryDeleted(itemToDelete);


            Context.Countries.Remove(itemToDelete);

            try
            {
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(itemToDelete).State = EntityState.Unchanged;
                throw;
            }

            OnAfterCountryDeleted(itemToDelete);

            return itemToDelete;
        }
    
        public async Task ExportEmergencyContactRelationshipsToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/emergencycontactrelationships/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/emergencycontactrelationships/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportEmergencyContactRelationshipsToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/emergencycontactrelationships/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/emergencycontactrelationships/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnEmergencyContactRelationshipsRead(ref IQueryable<SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship> items);

        public async Task<IQueryable<SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship>> GetEmergencyContactRelationships(Query query = null)
        {
            var items = Context.EmergencyContactRelationships.AsQueryable();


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

            OnEmergencyContactRelationshipsRead(ref items);

            return await Task.FromResult(items);
        }

        partial void OnEmergencyContactRelationshipGet(SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship item);
        partial void OnGetEmergencyContactRelationshipByEmergencyContactRelationshipId(ref IQueryable<SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship> items);


        public async Task<SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship> GetEmergencyContactRelationshipByEmergencyContactRelationshipId(byte emergencycontactrelationshipid)
        {
            var items = Context.EmergencyContactRelationships
                              .AsNoTracking()
                              .Where(i => i.EmergencyContactRelationshipId == emergencycontactrelationshipid);

 
            OnGetEmergencyContactRelationshipByEmergencyContactRelationshipId(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnEmergencyContactRelationshipGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnEmergencyContactRelationshipCreated(SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship item);
        partial void OnAfterEmergencyContactRelationshipCreated(SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship item);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship> CreateEmergencyContactRelationship(SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship emergencycontactrelationship)
        {
            OnEmergencyContactRelationshipCreated(emergencycontactrelationship);

            var existingItem = Context.EmergencyContactRelationships
                              .Where(i => i.EmergencyContactRelationshipId == emergencycontactrelationship.EmergencyContactRelationshipId)
                              .FirstOrDefault();

            if (existingItem != null)
            {
               throw new Exception("Item already available");
            }            

            try
            {
                Context.EmergencyContactRelationships.Add(emergencycontactrelationship);
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(emergencycontactrelationship).State = EntityState.Detached;
                throw;
            }

            OnAfterEmergencyContactRelationshipCreated(emergencycontactrelationship);

            return emergencycontactrelationship;
        }

        public async Task<SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship> CancelEmergencyContactRelationshipChanges(SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
              entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
              entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnEmergencyContactRelationshipUpdated(SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship item);
        partial void OnAfterEmergencyContactRelationshipUpdated(SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship item);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship> UpdateEmergencyContactRelationship(byte emergencycontactrelationshipid, SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship emergencycontactrelationship)
        {
            OnEmergencyContactRelationshipUpdated(emergencycontactrelationship);

            var itemToUpdate = Context.EmergencyContactRelationships
                              .Where(i => i.EmergencyContactRelationshipId == emergencycontactrelationship.EmergencyContactRelationshipId)
                              .FirstOrDefault();

            if (itemToUpdate == null)
            {
               throw new Exception("Item no longer available");
            }
                
            var entryToUpdate = Context.Entry(itemToUpdate);
            entryToUpdate.CurrentValues.SetValues(emergencycontactrelationship);
            entryToUpdate.State = EntityState.Modified;

            Context.SaveChanges();

            OnAfterEmergencyContactRelationshipUpdated(emergencycontactrelationship);

            return emergencycontactrelationship;
        }

        partial void OnEmergencyContactRelationshipDeleted(SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship item);
        partial void OnAfterEmergencyContactRelationshipDeleted(SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship item);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship> DeleteEmergencyContactRelationship(byte emergencycontactrelationshipid)
        {
            var itemToDelete = Context.EmergencyContactRelationships
                              .Where(i => i.EmergencyContactRelationshipId == emergencycontactrelationshipid)
                              .Include(i => i.Patients)
                              .FirstOrDefault();

            if (itemToDelete == null)
            {
               throw new Exception("Item no longer available");
            }

            OnEmergencyContactRelationshipDeleted(itemToDelete);


            Context.EmergencyContactRelationships.Remove(itemToDelete);

            try
            {
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(itemToDelete).State = EntityState.Unchanged;
                throw;
            }

            OnAfterEmergencyContactRelationshipDeleted(itemToDelete);

            return itemToDelete;
        }
    
        public async Task ExportGenotypesToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/genotypes/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/genotypes/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportGenotypesToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/genotypes/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/genotypes/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnGenotypesRead(ref IQueryable<SmartClinic.Server.Models.SmartClinicDB.Genotype> items);

        public async Task<IQueryable<SmartClinic.Server.Models.SmartClinicDB.Genotype>> GetGenotypes(Query query = null)
        {
            var items = Context.Genotypes.AsQueryable();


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

            OnGenotypesRead(ref items);

            return await Task.FromResult(items);
        }

        partial void OnGenotypeGet(SmartClinic.Server.Models.SmartClinicDB.Genotype item);
        partial void OnGetGenotypeByGenotypeId(ref IQueryable<SmartClinic.Server.Models.SmartClinicDB.Genotype> items);


        public async Task<SmartClinic.Server.Models.SmartClinicDB.Genotype> GetGenotypeByGenotypeId(byte genotypeid)
        {
            var items = Context.Genotypes
                              .AsNoTracking()
                              .Where(i => i.GenotypeId == genotypeid);

 
            OnGetGenotypeByGenotypeId(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnGenotypeGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnGenotypeCreated(SmartClinic.Server.Models.SmartClinicDB.Genotype item);
        partial void OnAfterGenotypeCreated(SmartClinic.Server.Models.SmartClinicDB.Genotype item);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.Genotype> CreateGenotype(SmartClinic.Server.Models.SmartClinicDB.Genotype genotype)
        {
            OnGenotypeCreated(genotype);

            var existingItem = Context.Genotypes
                              .Where(i => i.GenotypeId == genotype.GenotypeId)
                              .FirstOrDefault();

            if (existingItem != null)
            {
               throw new Exception("Item already available");
            }            

            try
            {
                Context.Genotypes.Add(genotype);
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(genotype).State = EntityState.Detached;
                throw;
            }

            OnAfterGenotypeCreated(genotype);

            return genotype;
        }

        public async Task<SmartClinic.Server.Models.SmartClinicDB.Genotype> CancelGenotypeChanges(SmartClinic.Server.Models.SmartClinicDB.Genotype item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
              entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
              entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnGenotypeUpdated(SmartClinic.Server.Models.SmartClinicDB.Genotype item);
        partial void OnAfterGenotypeUpdated(SmartClinic.Server.Models.SmartClinicDB.Genotype item);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.Genotype> UpdateGenotype(byte genotypeid, SmartClinic.Server.Models.SmartClinicDB.Genotype genotype)
        {
            OnGenotypeUpdated(genotype);

            var itemToUpdate = Context.Genotypes
                              .Where(i => i.GenotypeId == genotype.GenotypeId)
                              .FirstOrDefault();

            if (itemToUpdate == null)
            {
               throw new Exception("Item no longer available");
            }
                
            var entryToUpdate = Context.Entry(itemToUpdate);
            entryToUpdate.CurrentValues.SetValues(genotype);
            entryToUpdate.State = EntityState.Modified;

            Context.SaveChanges();

            OnAfterGenotypeUpdated(genotype);

            return genotype;
        }

        partial void OnGenotypeDeleted(SmartClinic.Server.Models.SmartClinicDB.Genotype item);
        partial void OnAfterGenotypeDeleted(SmartClinic.Server.Models.SmartClinicDB.Genotype item);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.Genotype> DeleteGenotype(byte genotypeid)
        {
            var itemToDelete = Context.Genotypes
                              .Where(i => i.GenotypeId == genotypeid)
                              .Include(i => i.Patients)
                              .FirstOrDefault();

            if (itemToDelete == null)
            {
               throw new Exception("Item no longer available");
            }

            OnGenotypeDeleted(itemToDelete);


            Context.Genotypes.Remove(itemToDelete);

            try
            {
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(itemToDelete).State = EntityState.Unchanged;
                throw;
            }

            OnAfterGenotypeDeleted(itemToDelete);

            return itemToDelete;
        }
    
        public async Task ExportGendersToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/genders/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/genders/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportGendersToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/genders/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/genders/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnGendersRead(ref IQueryable<SmartClinic.Server.Models.SmartClinicDB.Gender> items);

        public async Task<IQueryable<SmartClinic.Server.Models.SmartClinicDB.Gender>> GetGenders(Query query = null)
        {
            var items = Context.Genders.AsQueryable();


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

            OnGendersRead(ref items);

            return await Task.FromResult(items);
        }

        partial void OnGenderGet(SmartClinic.Server.Models.SmartClinicDB.Gender item);
        partial void OnGetGenderByGenderId(ref IQueryable<SmartClinic.Server.Models.SmartClinicDB.Gender> items);


        public async Task<SmartClinic.Server.Models.SmartClinicDB.Gender> GetGenderByGenderId(byte genderid)
        {
            var items = Context.Genders
                              .AsNoTracking()
                              .Where(i => i.GenderId == genderid);

 
            OnGetGenderByGenderId(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnGenderGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnGenderCreated(SmartClinic.Server.Models.SmartClinicDB.Gender item);
        partial void OnAfterGenderCreated(SmartClinic.Server.Models.SmartClinicDB.Gender item);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.Gender> CreateGender(SmartClinic.Server.Models.SmartClinicDB.Gender gender)
        {
            OnGenderCreated(gender);

            var existingItem = Context.Genders
                              .Where(i => i.GenderId == gender.GenderId)
                              .FirstOrDefault();

            if (existingItem != null)
            {
               throw new Exception("Item already available");
            }            

            try
            {
                Context.Genders.Add(gender);
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(gender).State = EntityState.Detached;
                throw;
            }

            OnAfterGenderCreated(gender);

            return gender;
        }

        public async Task<SmartClinic.Server.Models.SmartClinicDB.Gender> CancelGenderChanges(SmartClinic.Server.Models.SmartClinicDB.Gender item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
              entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
              entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnGenderUpdated(SmartClinic.Server.Models.SmartClinicDB.Gender item);
        partial void OnAfterGenderUpdated(SmartClinic.Server.Models.SmartClinicDB.Gender item);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.Gender> UpdateGender(byte genderid, SmartClinic.Server.Models.SmartClinicDB.Gender gender)
        {
            OnGenderUpdated(gender);

            var itemToUpdate = Context.Genders
                              .Where(i => i.GenderId == gender.GenderId)
                              .FirstOrDefault();

            if (itemToUpdate == null)
            {
               throw new Exception("Item no longer available");
            }
                
            var entryToUpdate = Context.Entry(itemToUpdate);
            entryToUpdate.CurrentValues.SetValues(gender);
            entryToUpdate.State = EntityState.Modified;

            Context.SaveChanges();

            OnAfterGenderUpdated(gender);

            return gender;
        }

        partial void OnGenderDeleted(SmartClinic.Server.Models.SmartClinicDB.Gender item);
        partial void OnAfterGenderDeleted(SmartClinic.Server.Models.SmartClinicDB.Gender item);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.Gender> DeleteGender(byte genderid)
        {
            var itemToDelete = Context.Genders
                              .Where(i => i.GenderId == genderid)
                              .Include(i => i.Patients)
                              .FirstOrDefault();

            if (itemToDelete == null)
            {
               throw new Exception("Item no longer available");
            }

            OnGenderDeleted(itemToDelete);


            Context.Genders.Remove(itemToDelete);

            try
            {
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(itemToDelete).State = EntityState.Unchanged;
                throw;
            }

            OnAfterGenderDeleted(itemToDelete);

            return itemToDelete;
        }
    
        public async Task ExportInsuranceProvidersToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/insuranceproviders/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/insuranceproviders/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportInsuranceProvidersToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/insuranceproviders/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/insuranceproviders/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnInsuranceProvidersRead(ref IQueryable<SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider> items);

        public async Task<IQueryable<SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider>> GetInsuranceProviders(Query query = null)
        {
            var items = Context.InsuranceProviders.AsQueryable();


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

            OnInsuranceProvidersRead(ref items);

            return await Task.FromResult(items);
        }

        partial void OnInsuranceProviderGet(SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider item);
        partial void OnGetInsuranceProviderByInsuranceProviderId(ref IQueryable<SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider> items);


        public async Task<SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider> GetInsuranceProviderByInsuranceProviderId(int insuranceproviderid)
        {
            var items = Context.InsuranceProviders
                              .AsNoTracking()
                              .Where(i => i.InsuranceProviderId == insuranceproviderid);

 
            OnGetInsuranceProviderByInsuranceProviderId(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnInsuranceProviderGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnInsuranceProviderCreated(SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider item);
        partial void OnAfterInsuranceProviderCreated(SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider item);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider> CreateInsuranceProvider(SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider insuranceprovider)
        {
            OnInsuranceProviderCreated(insuranceprovider);

            var existingItem = Context.InsuranceProviders
                              .Where(i => i.InsuranceProviderId == insuranceprovider.InsuranceProviderId)
                              .FirstOrDefault();

            if (existingItem != null)
            {
               throw new Exception("Item already available");
            }            

            try
            {
                Context.InsuranceProviders.Add(insuranceprovider);
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(insuranceprovider).State = EntityState.Detached;
                throw;
            }

            OnAfterInsuranceProviderCreated(insuranceprovider);

            return insuranceprovider;
        }

        public async Task<SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider> CancelInsuranceProviderChanges(SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
              entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
              entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnInsuranceProviderUpdated(SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider item);
        partial void OnAfterInsuranceProviderUpdated(SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider item);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider> UpdateInsuranceProvider(int insuranceproviderid, SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider insuranceprovider)
        {
            OnInsuranceProviderUpdated(insuranceprovider);

            var itemToUpdate = Context.InsuranceProviders
                              .Where(i => i.InsuranceProviderId == insuranceprovider.InsuranceProviderId)
                              .FirstOrDefault();

            if (itemToUpdate == null)
            {
               throw new Exception("Item no longer available");
            }
                
            var entryToUpdate = Context.Entry(itemToUpdate);
            entryToUpdate.CurrentValues.SetValues(insuranceprovider);
            entryToUpdate.State = EntityState.Modified;

            Context.SaveChanges();

            OnAfterInsuranceProviderUpdated(insuranceprovider);

            return insuranceprovider;
        }

        partial void OnInsuranceProviderDeleted(SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider item);
        partial void OnAfterInsuranceProviderDeleted(SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider item);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider> DeleteInsuranceProvider(int insuranceproviderid)
        {
            var itemToDelete = Context.InsuranceProviders
                              .Where(i => i.InsuranceProviderId == insuranceproviderid)
                              .Include(i => i.Patients)
                              .FirstOrDefault();

            if (itemToDelete == null)
            {
               throw new Exception("Item no longer available");
            }

            OnInsuranceProviderDeleted(itemToDelete);


            Context.InsuranceProviders.Remove(itemToDelete);

            try
            {
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(itemToDelete).State = EntityState.Unchanged;
                throw;
            }

            OnAfterInsuranceProviderDeleted(itemToDelete);

            return itemToDelete;
        }
    
        public async Task ExportMaritalStatusesToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/maritalstatuses/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/maritalstatuses/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportMaritalStatusesToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/maritalstatuses/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/maritalstatuses/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnMaritalStatusesRead(ref IQueryable<SmartClinic.Server.Models.SmartClinicDB.MaritalStatus> items);

        public async Task<IQueryable<SmartClinic.Server.Models.SmartClinicDB.MaritalStatus>> GetMaritalStatuses(Query query = null)
        {
            var items = Context.MaritalStatuses.AsQueryable();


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

            OnMaritalStatusesRead(ref items);

            return await Task.FromResult(items);
        }

        partial void OnMaritalStatusGet(SmartClinic.Server.Models.SmartClinicDB.MaritalStatus item);
        partial void OnGetMaritalStatusByMaritalStatusId(ref IQueryable<SmartClinic.Server.Models.SmartClinicDB.MaritalStatus> items);


        public async Task<SmartClinic.Server.Models.SmartClinicDB.MaritalStatus> GetMaritalStatusByMaritalStatusId(byte maritalstatusid)
        {
            var items = Context.MaritalStatuses
                              .AsNoTracking()
                              .Where(i => i.MaritalStatusId == maritalstatusid);

 
            OnGetMaritalStatusByMaritalStatusId(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnMaritalStatusGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnMaritalStatusCreated(SmartClinic.Server.Models.SmartClinicDB.MaritalStatus item);
        partial void OnAfterMaritalStatusCreated(SmartClinic.Server.Models.SmartClinicDB.MaritalStatus item);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.MaritalStatus> CreateMaritalStatus(SmartClinic.Server.Models.SmartClinicDB.MaritalStatus maritalstatus)
        {
            OnMaritalStatusCreated(maritalstatus);

            var existingItem = Context.MaritalStatuses
                              .Where(i => i.MaritalStatusId == maritalstatus.MaritalStatusId)
                              .FirstOrDefault();

            if (existingItem != null)
            {
               throw new Exception("Item already available");
            }            

            try
            {
                Context.MaritalStatuses.Add(maritalstatus);
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(maritalstatus).State = EntityState.Detached;
                throw;
            }

            OnAfterMaritalStatusCreated(maritalstatus);

            return maritalstatus;
        }

        public async Task<SmartClinic.Server.Models.SmartClinicDB.MaritalStatus> CancelMaritalStatusChanges(SmartClinic.Server.Models.SmartClinicDB.MaritalStatus item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
              entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
              entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnMaritalStatusUpdated(SmartClinic.Server.Models.SmartClinicDB.MaritalStatus item);
        partial void OnAfterMaritalStatusUpdated(SmartClinic.Server.Models.SmartClinicDB.MaritalStatus item);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.MaritalStatus> UpdateMaritalStatus(byte maritalstatusid, SmartClinic.Server.Models.SmartClinicDB.MaritalStatus maritalstatus)
        {
            OnMaritalStatusUpdated(maritalstatus);

            var itemToUpdate = Context.MaritalStatuses
                              .Where(i => i.MaritalStatusId == maritalstatus.MaritalStatusId)
                              .FirstOrDefault();

            if (itemToUpdate == null)
            {
               throw new Exception("Item no longer available");
            }
                
            var entryToUpdate = Context.Entry(itemToUpdate);
            entryToUpdate.CurrentValues.SetValues(maritalstatus);
            entryToUpdate.State = EntityState.Modified;

            Context.SaveChanges();

            OnAfterMaritalStatusUpdated(maritalstatus);

            return maritalstatus;
        }

        partial void OnMaritalStatusDeleted(SmartClinic.Server.Models.SmartClinicDB.MaritalStatus item);
        partial void OnAfterMaritalStatusDeleted(SmartClinic.Server.Models.SmartClinicDB.MaritalStatus item);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.MaritalStatus> DeleteMaritalStatus(byte maritalstatusid)
        {
            var itemToDelete = Context.MaritalStatuses
                              .Where(i => i.MaritalStatusId == maritalstatusid)
                              .Include(i => i.Patients)
                              .FirstOrDefault();

            if (itemToDelete == null)
            {
               throw new Exception("Item no longer available");
            }

            OnMaritalStatusDeleted(itemToDelete);


            Context.MaritalStatuses.Remove(itemToDelete);

            try
            {
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(itemToDelete).State = EntityState.Unchanged;
                throw;
            }

            OnAfterMaritalStatusDeleted(itemToDelete);

            return itemToDelete;
        }
    
        public async Task ExportOccupationsToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/occupations/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/occupations/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportOccupationsToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/occupations/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/occupations/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnOccupationsRead(ref IQueryable<SmartClinic.Server.Models.SmartClinicDB.Occupation> items);

        public async Task<IQueryable<SmartClinic.Server.Models.SmartClinicDB.Occupation>> GetOccupations(Query query = null)
        {
            var items = Context.Occupations.AsQueryable();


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

            OnOccupationsRead(ref items);

            return await Task.FromResult(items);
        }

        partial void OnOccupationGet(SmartClinic.Server.Models.SmartClinicDB.Occupation item);
        partial void OnGetOccupationByOccupationId(ref IQueryable<SmartClinic.Server.Models.SmartClinicDB.Occupation> items);


        public async Task<SmartClinic.Server.Models.SmartClinicDB.Occupation> GetOccupationByOccupationId(int occupationid)
        {
            var items = Context.Occupations
                              .AsNoTracking()
                              .Where(i => i.OccupationId == occupationid);

 
            OnGetOccupationByOccupationId(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnOccupationGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnOccupationCreated(SmartClinic.Server.Models.SmartClinicDB.Occupation item);
        partial void OnAfterOccupationCreated(SmartClinic.Server.Models.SmartClinicDB.Occupation item);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.Occupation> CreateOccupation(SmartClinic.Server.Models.SmartClinicDB.Occupation occupation)
        {
            OnOccupationCreated(occupation);

            var existingItem = Context.Occupations
                              .Where(i => i.OccupationId == occupation.OccupationId)
                              .FirstOrDefault();

            if (existingItem != null)
            {
               throw new Exception("Item already available");
            }            

            try
            {
                Context.Occupations.Add(occupation);
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(occupation).State = EntityState.Detached;
                throw;
            }

            OnAfterOccupationCreated(occupation);

            return occupation;
        }

        public async Task<SmartClinic.Server.Models.SmartClinicDB.Occupation> CancelOccupationChanges(SmartClinic.Server.Models.SmartClinicDB.Occupation item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
              entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
              entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnOccupationUpdated(SmartClinic.Server.Models.SmartClinicDB.Occupation item);
        partial void OnAfterOccupationUpdated(SmartClinic.Server.Models.SmartClinicDB.Occupation item);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.Occupation> UpdateOccupation(int occupationid, SmartClinic.Server.Models.SmartClinicDB.Occupation occupation)
        {
            OnOccupationUpdated(occupation);

            var itemToUpdate = Context.Occupations
                              .Where(i => i.OccupationId == occupation.OccupationId)
                              .FirstOrDefault();

            if (itemToUpdate == null)
            {
               throw new Exception("Item no longer available");
            }
                
            var entryToUpdate = Context.Entry(itemToUpdate);
            entryToUpdate.CurrentValues.SetValues(occupation);
            entryToUpdate.State = EntityState.Modified;

            Context.SaveChanges();

            OnAfterOccupationUpdated(occupation);

            return occupation;
        }

        partial void OnOccupationDeleted(SmartClinic.Server.Models.SmartClinicDB.Occupation item);
        partial void OnAfterOccupationDeleted(SmartClinic.Server.Models.SmartClinicDB.Occupation item);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.Occupation> DeleteOccupation(int occupationid)
        {
            var itemToDelete = Context.Occupations
                              .Where(i => i.OccupationId == occupationid)
                              .Include(i => i.Patients)
                              .FirstOrDefault();

            if (itemToDelete == null)
            {
               throw new Exception("Item no longer available");
            }

            OnOccupationDeleted(itemToDelete);


            Context.Occupations.Remove(itemToDelete);

            try
            {
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(itemToDelete).State = EntityState.Unchanged;
                throw;
            }

            OnAfterOccupationDeleted(itemToDelete);

            return itemToDelete;
        }
    
        public async Task ExportPatientsToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/patients/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/patients/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportPatientsToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/patients/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/patients/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnPatientsRead(ref IQueryable<SmartClinic.Server.Models.SmartClinicDB.Patient> items);

        public async Task<IQueryable<SmartClinic.Server.Models.SmartClinicDB.Patient>> GetPatients(Query query = null)
        {
            var items = Context.Patients.AsQueryable();

            items = items.Include(i => i.BloodGroup);
            items = items.Include(i => i.Country);
            items = items.Include(i => i.EmergencyContactRelationship);
            items = items.Include(i => i.Gender);
            items = items.Include(i => i.Genotype);
            items = items.Include(i => i.InsuranceProvider);
            items = items.Include(i => i.MaritalStatus);
            items = items.Include(i => i.Occupation);
            items = items.Include(i => i.State);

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

            OnPatientsRead(ref items);

            return await Task.FromResult(items);
        }

        partial void OnPatientGet(SmartClinic.Server.Models.SmartClinicDB.Patient item);
        partial void OnGetPatientByPatientId(ref IQueryable<SmartClinic.Server.Models.SmartClinicDB.Patient> items);


        public async Task<SmartClinic.Server.Models.SmartClinicDB.Patient> GetPatientByPatientId(long patientid)
        {
            var items = Context.Patients
                              .AsNoTracking()
                              .Where(i => i.PatientId == patientid);

            items = items.Include(i => i.BloodGroup);
            items = items.Include(i => i.Country);
            items = items.Include(i => i.EmergencyContactRelationship);
            items = items.Include(i => i.Gender);
            items = items.Include(i => i.Genotype);
            items = items.Include(i => i.InsuranceProvider);
            items = items.Include(i => i.MaritalStatus);
            items = items.Include(i => i.Occupation);
            items = items.Include(i => i.State);
 
            OnGetPatientByPatientId(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnPatientGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnPatientCreated(SmartClinic.Server.Models.SmartClinicDB.Patient item);
        partial void OnAfterPatientCreated(SmartClinic.Server.Models.SmartClinicDB.Patient item);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.Patient> CreatePatient(SmartClinic.Server.Models.SmartClinicDB.Patient patient)
        {
            OnPatientCreated(patient);

            var existingItem = Context.Patients
                              .Where(i => i.PatientId == patient.PatientId)
                              .FirstOrDefault();

            if (existingItem != null)
            {
               throw new Exception("Item already available");
            }            

            try
            {
                Context.Patients.Add(patient);
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(patient).State = EntityState.Detached;
                throw;
            }

            OnAfterPatientCreated(patient);

            return patient;
        }

        public async Task<SmartClinic.Server.Models.SmartClinicDB.Patient> CancelPatientChanges(SmartClinic.Server.Models.SmartClinicDB.Patient item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
              entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
              entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnPatientUpdated(SmartClinic.Server.Models.SmartClinicDB.Patient item);
        partial void OnAfterPatientUpdated(SmartClinic.Server.Models.SmartClinicDB.Patient item);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.Patient> UpdatePatient(long patientid, SmartClinic.Server.Models.SmartClinicDB.Patient patient)
        {
            OnPatientUpdated(patient);

            var itemToUpdate = Context.Patients
                              .Where(i => i.PatientId == patient.PatientId)
                              .FirstOrDefault();

            if (itemToUpdate == null)
            {
               throw new Exception("Item no longer available");
            }
                
            var entryToUpdate = Context.Entry(itemToUpdate);
            entryToUpdate.CurrentValues.SetValues(patient);
            entryToUpdate.State = EntityState.Modified;

            Context.SaveChanges();

            OnAfterPatientUpdated(patient);

            return patient;
        }

        partial void OnPatientDeleted(SmartClinic.Server.Models.SmartClinicDB.Patient item);
        partial void OnAfterPatientDeleted(SmartClinic.Server.Models.SmartClinicDB.Patient item);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.Patient> DeletePatient(long patientid)
        {
            var itemToDelete = Context.Patients
                              .Where(i => i.PatientId == patientid)
                              .FirstOrDefault();

            if (itemToDelete == null)
            {
               throw new Exception("Item no longer available");
            }

            OnPatientDeleted(itemToDelete);


            Context.Patients.Remove(itemToDelete);

            try
            {
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(itemToDelete).State = EntityState.Unchanged;
                throw;
            }

            OnAfterPatientDeleted(itemToDelete);

            return itemToDelete;
        }
    
        public async Task ExportStatesToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/states/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/states/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async Task ExportStatesToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/states/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/states/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnStatesRead(ref IQueryable<SmartClinic.Server.Models.SmartClinicDB.State> items);

        public async Task<IQueryable<SmartClinic.Server.Models.SmartClinicDB.State>> GetStates(Query query = null)
        {
            var items = Context.States.AsQueryable();

            items = items.Include(i => i.Country);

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

            OnStatesRead(ref items);

            return await Task.FromResult(items);
        }

        partial void OnStateGet(SmartClinic.Server.Models.SmartClinicDB.State item);
        partial void OnGetStateByStateId(ref IQueryable<SmartClinic.Server.Models.SmartClinicDB.State> items);


        public async Task<SmartClinic.Server.Models.SmartClinicDB.State> GetStateByStateId(int stateid)
        {
            var items = Context.States
                              .AsNoTracking()
                              .Where(i => i.StateId == stateid);

            items = items.Include(i => i.Country);
 
            OnGetStateByStateId(ref items);

            var itemToReturn = items.FirstOrDefault();

            OnStateGet(itemToReturn);

            return await Task.FromResult(itemToReturn);
        }

        partial void OnStateCreated(SmartClinic.Server.Models.SmartClinicDB.State item);
        partial void OnAfterStateCreated(SmartClinic.Server.Models.SmartClinicDB.State item);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.State> CreateState(SmartClinic.Server.Models.SmartClinicDB.State state)
        {
            OnStateCreated(state);

            var existingItem = Context.States
                              .Where(i => i.StateId == state.StateId)
                              .FirstOrDefault();

            if (existingItem != null)
            {
               throw new Exception("Item already available");
            }            

            try
            {
                Context.States.Add(state);
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(state).State = EntityState.Detached;
                throw;
            }

            OnAfterStateCreated(state);

            return state;
        }

        public async Task<SmartClinic.Server.Models.SmartClinicDB.State> CancelStateChanges(SmartClinic.Server.Models.SmartClinicDB.State item)
        {
            var entityToCancel = Context.Entry(item);
            if (entityToCancel.State == EntityState.Modified)
            {
              entityToCancel.CurrentValues.SetValues(entityToCancel.OriginalValues);
              entityToCancel.State = EntityState.Unchanged;
            }

            return item;
        }

        partial void OnStateUpdated(SmartClinic.Server.Models.SmartClinicDB.State item);
        partial void OnAfterStateUpdated(SmartClinic.Server.Models.SmartClinicDB.State item);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.State> UpdateState(int stateid, SmartClinic.Server.Models.SmartClinicDB.State state)
        {
            OnStateUpdated(state);

            var itemToUpdate = Context.States
                              .Where(i => i.StateId == state.StateId)
                              .FirstOrDefault();

            if (itemToUpdate == null)
            {
               throw new Exception("Item no longer available");
            }
                
            var entryToUpdate = Context.Entry(itemToUpdate);
            entryToUpdate.CurrentValues.SetValues(state);
            entryToUpdate.State = EntityState.Modified;

            Context.SaveChanges();

            OnAfterStateUpdated(state);

            return state;
        }

        partial void OnStateDeleted(SmartClinic.Server.Models.SmartClinicDB.State item);
        partial void OnAfterStateDeleted(SmartClinic.Server.Models.SmartClinicDB.State item);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.State> DeleteState(int stateid)
        {
            var itemToDelete = Context.States
                              .Where(i => i.StateId == stateid)
                              .Include(i => i.Patients)
                              .FirstOrDefault();

            if (itemToDelete == null)
            {
               throw new Exception("Item no longer available");
            }

            OnStateDeleted(itemToDelete);


            Context.States.Remove(itemToDelete);

            try
            {
                Context.SaveChanges();
            }
            catch
            {
                Context.Entry(itemToDelete).State = EntityState.Unchanged;
                throw;
            }

            OnAfterStateDeleted(itemToDelete);

            return itemToDelete;
        }
        }
}