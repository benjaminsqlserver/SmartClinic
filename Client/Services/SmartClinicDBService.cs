
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Web;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using Radzen;

namespace SmartClinic.Client
{
    public partial class SmartClinicDBService
    {
        private readonly HttpClient httpClient;
        private readonly Uri baseUri;
        private readonly NavigationManager navigationManager;

        public SmartClinicDBService(NavigationManager navigationManager, HttpClient httpClient, IConfiguration configuration)
        {
            this.httpClient = httpClient;

            this.navigationManager = navigationManager;
            this.baseUri = new Uri($"{navigationManager.BaseUri}odata/SmartClinicDB/");
        }


        public async System.Threading.Tasks.Task ExportHepzibenAppsToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/hepzibenapps/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/hepzibenapps/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async System.Threading.Tasks.Task ExportHepzibenAppsToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/hepzibenapps/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/hepzibenapps/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnGetHepzibenApps(HttpRequestMessage requestMessage);

        public async Task<Radzen.ODataServiceResult<SmartClinic.Server.Models.SmartClinicDB.HepzibenApp>> GetHepzibenApps(Query query)
        {
            return await GetHepzibenApps(filter:$"{query.Filter}", orderby:$"{query.OrderBy}", top:query.Top, skip:query.Skip, count:query.Top != null && query.Skip != null);
        }

        public async Task<Radzen.ODataServiceResult<SmartClinic.Server.Models.SmartClinicDB.HepzibenApp>> GetHepzibenApps(string filter = default(string), string orderby = default(string), string expand = default(string), int? top = default(int?), int? skip = default(int?), bool? count = default(bool?), string format = default(string), string select = default(string), string apply = default(string))
        {
            var uri = new Uri(baseUri, $"HepzibenApps");
            uri = Radzen.ODataExtensions.GetODataUri(uri: uri, filter:filter, top:top, skip:skip, orderby:orderby, expand:expand, select:select, count:count, apply:apply);

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, uri);

            OnGetHepzibenApps(httpRequestMessage);

            var response = await httpClient.SendAsync(httpRequestMessage);

            return await Radzen.HttpResponseMessageExtensions.ReadAsync<Radzen.ODataServiceResult<SmartClinic.Server.Models.SmartClinicDB.HepzibenApp>>(response);
        }

        partial void OnCreateHepzibenApp(HttpRequestMessage requestMessage);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.HepzibenApp> CreateHepzibenApp(SmartClinic.Server.Models.SmartClinicDB.HepzibenApp hepzibenApp = default(SmartClinic.Server.Models.SmartClinicDB.HepzibenApp))
        {
            var uri = new Uri(baseUri, $"HepzibenApps");

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, uri);

            httpRequestMessage.Content = new StringContent(Radzen.ODataJsonSerializer.Serialize(hepzibenApp), Encoding.UTF8, "application/json");

            OnCreateHepzibenApp(httpRequestMessage);

            var response = await httpClient.SendAsync(httpRequestMessage);

            return await Radzen.HttpResponseMessageExtensions.ReadAsync<SmartClinic.Server.Models.SmartClinicDB.HepzibenApp>(response);
        }

        partial void OnDeleteHepzibenApp(HttpRequestMessage requestMessage);

        public async Task<HttpResponseMessage> DeleteHepzibenApp(long appId = default(long))
        {
            var uri = new Uri(baseUri, $"HepzibenApps({appId})");

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Delete, uri);

            OnDeleteHepzibenApp(httpRequestMessage);

            return await httpClient.SendAsync(httpRequestMessage);
        }

        partial void OnGetHepzibenAppByAppId(HttpRequestMessage requestMessage);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.HepzibenApp> GetHepzibenAppByAppId(string expand = default(string), long appId = default(long))
        {
            var uri = new Uri(baseUri, $"HepzibenApps({appId})");

            uri = Radzen.ODataExtensions.GetODataUri(uri: uri, filter:null, top:null, skip:null, orderby:null, expand:expand, select:null, count:null);

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, uri);

            OnGetHepzibenAppByAppId(httpRequestMessage);

            var response = await httpClient.SendAsync(httpRequestMessage);

            return await Radzen.HttpResponseMessageExtensions.ReadAsync<SmartClinic.Server.Models.SmartClinicDB.HepzibenApp>(response);
        }

        partial void OnUpdateHepzibenApp(HttpRequestMessage requestMessage);
        
        public async Task<HttpResponseMessage> UpdateHepzibenApp(long appId = default(long), SmartClinic.Server.Models.SmartClinicDB.HepzibenApp hepzibenApp = default(SmartClinic.Server.Models.SmartClinicDB.HepzibenApp))
        {
            var uri = new Uri(baseUri, $"HepzibenApps({appId})");

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Patch, uri);

            httpRequestMessage.Headers.Add("If-Match", hepzibenApp.ETag);    

            httpRequestMessage.Content = new StringContent(Radzen.ODataJsonSerializer.Serialize(hepzibenApp), Encoding.UTF8, "application/json");

            OnUpdateHepzibenApp(httpRequestMessage);

            return await httpClient.SendAsync(httpRequestMessage);
        }

        public async System.Threading.Tasks.Task ExportBloodGroupsToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/bloodgroups/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/bloodgroups/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async System.Threading.Tasks.Task ExportBloodGroupsToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/bloodgroups/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/bloodgroups/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnGetBloodGroups(HttpRequestMessage requestMessage);

        public async Task<Radzen.ODataServiceResult<SmartClinic.Server.Models.SmartClinicDB.BloodGroup>> GetBloodGroups(Query query)
        {
            return await GetBloodGroups(filter:$"{query.Filter}", orderby:$"{query.OrderBy}", top:query.Top, skip:query.Skip, count:query.Top != null && query.Skip != null);
        }

        public async Task<Radzen.ODataServiceResult<SmartClinic.Server.Models.SmartClinicDB.BloodGroup>> GetBloodGroups(string filter = default(string), string orderby = default(string), string expand = default(string), int? top = default(int?), int? skip = default(int?), bool? count = default(bool?), string format = default(string), string select = default(string), string apply = default(string))
        {
            var uri = new Uri(baseUri, $"BloodGroups");
            uri = Radzen.ODataExtensions.GetODataUri(uri: uri, filter:filter, top:top, skip:skip, orderby:orderby, expand:expand, select:select, count:count, apply:apply);

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, uri);

            OnGetBloodGroups(httpRequestMessage);

            var response = await httpClient.SendAsync(httpRequestMessage);

            return await Radzen.HttpResponseMessageExtensions.ReadAsync<Radzen.ODataServiceResult<SmartClinic.Server.Models.SmartClinicDB.BloodGroup>>(response);
        }

        partial void OnCreateBloodGroup(HttpRequestMessage requestMessage);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.BloodGroup> CreateBloodGroup(SmartClinic.Server.Models.SmartClinicDB.BloodGroup bloodGroup = default(SmartClinic.Server.Models.SmartClinicDB.BloodGroup))
        {
            var uri = new Uri(baseUri, $"BloodGroups");

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, uri);

            httpRequestMessage.Content = new StringContent(Radzen.ODataJsonSerializer.Serialize(bloodGroup), Encoding.UTF8, "application/json");

            OnCreateBloodGroup(httpRequestMessage);

            var response = await httpClient.SendAsync(httpRequestMessage);

            return await Radzen.HttpResponseMessageExtensions.ReadAsync<SmartClinic.Server.Models.SmartClinicDB.BloodGroup>(response);
        }

        partial void OnDeleteBloodGroup(HttpRequestMessage requestMessage);

        public async Task<HttpResponseMessage> DeleteBloodGroup(byte bloodGroupId = default(byte))
        {
            var uri = new Uri(baseUri, $"BloodGroups({bloodGroupId})");

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Delete, uri);

            OnDeleteBloodGroup(httpRequestMessage);

            return await httpClient.SendAsync(httpRequestMessage);
        }

        partial void OnGetBloodGroupByBloodGroupId(HttpRequestMessage requestMessage);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.BloodGroup> GetBloodGroupByBloodGroupId(string expand = default(string), byte bloodGroupId = default(byte))
        {
            var uri = new Uri(baseUri, $"BloodGroups({bloodGroupId})");

            uri = Radzen.ODataExtensions.GetODataUri(uri: uri, filter:null, top:null, skip:null, orderby:null, expand:expand, select:null, count:null);

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, uri);

            OnGetBloodGroupByBloodGroupId(httpRequestMessage);

            var response = await httpClient.SendAsync(httpRequestMessage);

            return await Radzen.HttpResponseMessageExtensions.ReadAsync<SmartClinic.Server.Models.SmartClinicDB.BloodGroup>(response);
        }

        partial void OnUpdateBloodGroup(HttpRequestMessage requestMessage);
        
        public async Task<HttpResponseMessage> UpdateBloodGroup(byte bloodGroupId = default(byte), SmartClinic.Server.Models.SmartClinicDB.BloodGroup bloodGroup = default(SmartClinic.Server.Models.SmartClinicDB.BloodGroup))
        {
            var uri = new Uri(baseUri, $"BloodGroups({bloodGroupId})");

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Patch, uri);

            httpRequestMessage.Headers.Add("If-Match", bloodGroup.ETag);    

            httpRequestMessage.Content = new StringContent(Radzen.ODataJsonSerializer.Serialize(bloodGroup), Encoding.UTF8, "application/json");

            OnUpdateBloodGroup(httpRequestMessage);

            return await httpClient.SendAsync(httpRequestMessage);
        }

        public async System.Threading.Tasks.Task ExportCountriesToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/countries/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/countries/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async System.Threading.Tasks.Task ExportCountriesToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/countries/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/countries/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnGetCountries(HttpRequestMessage requestMessage);

        public async Task<Radzen.ODataServiceResult<SmartClinic.Server.Models.SmartClinicDB.Country>> GetCountries(Query query)
        {
            return await GetCountries(filter:$"{query.Filter}", orderby:$"{query.OrderBy}", top:query.Top, skip:query.Skip, count:query.Top != null && query.Skip != null);
        }

        public async Task<Radzen.ODataServiceResult<SmartClinic.Server.Models.SmartClinicDB.Country>> GetCountries(string filter = default(string), string orderby = default(string), string expand = default(string), int? top = default(int?), int? skip = default(int?), bool? count = default(bool?), string format = default(string), string select = default(string), string apply = default(string))
        {
            var uri = new Uri(baseUri, $"Countries");
            uri = Radzen.ODataExtensions.GetODataUri(uri: uri, filter:filter, top:top, skip:skip, orderby:orderby, expand:expand, select:select, count:count, apply:apply);

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, uri);

            OnGetCountries(httpRequestMessage);

            var response = await httpClient.SendAsync(httpRequestMessage);

            return await Radzen.HttpResponseMessageExtensions.ReadAsync<Radzen.ODataServiceResult<SmartClinic.Server.Models.SmartClinicDB.Country>>(response);
        }

        partial void OnCreateCountry(HttpRequestMessage requestMessage);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.Country> CreateCountry(SmartClinic.Server.Models.SmartClinicDB.Country country = default(SmartClinic.Server.Models.SmartClinicDB.Country))
        {
            var uri = new Uri(baseUri, $"Countries");

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, uri);

            httpRequestMessage.Content = new StringContent(Radzen.ODataJsonSerializer.Serialize(country), Encoding.UTF8, "application/json");

            OnCreateCountry(httpRequestMessage);

            var response = await httpClient.SendAsync(httpRequestMessage);

            return await Radzen.HttpResponseMessageExtensions.ReadAsync<SmartClinic.Server.Models.SmartClinicDB.Country>(response);
        }

        partial void OnDeleteCountry(HttpRequestMessage requestMessage);

        public async Task<HttpResponseMessage> DeleteCountry(int countryId = default(int))
        {
            var uri = new Uri(baseUri, $"Countries({countryId})");

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Delete, uri);

            OnDeleteCountry(httpRequestMessage);

            return await httpClient.SendAsync(httpRequestMessage);
        }

        partial void OnGetCountryByCountryId(HttpRequestMessage requestMessage);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.Country> GetCountryByCountryId(string expand = default(string), int countryId = default(int))
        {
            var uri = new Uri(baseUri, $"Countries({countryId})");

            uri = Radzen.ODataExtensions.GetODataUri(uri: uri, filter:null, top:null, skip:null, orderby:null, expand:expand, select:null, count:null);

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, uri);

            OnGetCountryByCountryId(httpRequestMessage);

            var response = await httpClient.SendAsync(httpRequestMessage);

            return await Radzen.HttpResponseMessageExtensions.ReadAsync<SmartClinic.Server.Models.SmartClinicDB.Country>(response);
        }

        partial void OnUpdateCountry(HttpRequestMessage requestMessage);
        
        public async Task<HttpResponseMessage> UpdateCountry(int countryId = default(int), SmartClinic.Server.Models.SmartClinicDB.Country country = default(SmartClinic.Server.Models.SmartClinicDB.Country))
        {
            var uri = new Uri(baseUri, $"Countries({countryId})");

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Patch, uri);

            httpRequestMessage.Headers.Add("If-Match", country.ETag);    

            httpRequestMessage.Content = new StringContent(Radzen.ODataJsonSerializer.Serialize(country), Encoding.UTF8, "application/json");

            OnUpdateCountry(httpRequestMessage);

            return await httpClient.SendAsync(httpRequestMessage);
        }

        public async System.Threading.Tasks.Task ExportEmergencyContactRelationshipsToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/emergencycontactrelationships/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/emergencycontactrelationships/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async System.Threading.Tasks.Task ExportEmergencyContactRelationshipsToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/emergencycontactrelationships/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/emergencycontactrelationships/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnGetEmergencyContactRelationships(HttpRequestMessage requestMessage);

        public async Task<Radzen.ODataServiceResult<SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship>> GetEmergencyContactRelationships(Query query)
        {
            return await GetEmergencyContactRelationships(filter:$"{query.Filter}", orderby:$"{query.OrderBy}", top:query.Top, skip:query.Skip, count:query.Top != null && query.Skip != null);
        }

        public async Task<Radzen.ODataServiceResult<SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship>> GetEmergencyContactRelationships(string filter = default(string), string orderby = default(string), string expand = default(string), int? top = default(int?), int? skip = default(int?), bool? count = default(bool?), string format = default(string), string select = default(string), string apply = default(string))
        {
            var uri = new Uri(baseUri, $"EmergencyContactRelationships");
            uri = Radzen.ODataExtensions.GetODataUri(uri: uri, filter:filter, top:top, skip:skip, orderby:orderby, expand:expand, select:select, count:count, apply:apply);

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, uri);

            OnGetEmergencyContactRelationships(httpRequestMessage);

            var response = await httpClient.SendAsync(httpRequestMessage);

            return await Radzen.HttpResponseMessageExtensions.ReadAsync<Radzen.ODataServiceResult<SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship>>(response);
        }

        partial void OnCreateEmergencyContactRelationship(HttpRequestMessage requestMessage);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship> CreateEmergencyContactRelationship(SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship emergencyContactRelationship = default(SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship))
        {
            var uri = new Uri(baseUri, $"EmergencyContactRelationships");

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, uri);

            httpRequestMessage.Content = new StringContent(Radzen.ODataJsonSerializer.Serialize(emergencyContactRelationship), Encoding.UTF8, "application/json");

            OnCreateEmergencyContactRelationship(httpRequestMessage);

            var response = await httpClient.SendAsync(httpRequestMessage);

            return await Radzen.HttpResponseMessageExtensions.ReadAsync<SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship>(response);
        }

        partial void OnDeleteEmergencyContactRelationship(HttpRequestMessage requestMessage);

        public async Task<HttpResponseMessage> DeleteEmergencyContactRelationship(byte emergencyContactRelationshipId = default(byte))
        {
            var uri = new Uri(baseUri, $"EmergencyContactRelationships({emergencyContactRelationshipId})");

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Delete, uri);

            OnDeleteEmergencyContactRelationship(httpRequestMessage);

            return await httpClient.SendAsync(httpRequestMessage);
        }

        partial void OnGetEmergencyContactRelationshipByEmergencyContactRelationshipId(HttpRequestMessage requestMessage);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship> GetEmergencyContactRelationshipByEmergencyContactRelationshipId(string expand = default(string), byte emergencyContactRelationshipId = default(byte))
        {
            var uri = new Uri(baseUri, $"EmergencyContactRelationships({emergencyContactRelationshipId})");

            uri = Radzen.ODataExtensions.GetODataUri(uri: uri, filter:null, top:null, skip:null, orderby:null, expand:expand, select:null, count:null);

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, uri);

            OnGetEmergencyContactRelationshipByEmergencyContactRelationshipId(httpRequestMessage);

            var response = await httpClient.SendAsync(httpRequestMessage);

            return await Radzen.HttpResponseMessageExtensions.ReadAsync<SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship>(response);
        }

        partial void OnUpdateEmergencyContactRelationship(HttpRequestMessage requestMessage);
        
        public async Task<HttpResponseMessage> UpdateEmergencyContactRelationship(byte emergencyContactRelationshipId = default(byte), SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship emergencyContactRelationship = default(SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship))
        {
            var uri = new Uri(baseUri, $"EmergencyContactRelationships({emergencyContactRelationshipId})");

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Patch, uri);

            httpRequestMessage.Headers.Add("If-Match", emergencyContactRelationship.ETag);    

            httpRequestMessage.Content = new StringContent(Radzen.ODataJsonSerializer.Serialize(emergencyContactRelationship), Encoding.UTF8, "application/json");

            OnUpdateEmergencyContactRelationship(httpRequestMessage);

            return await httpClient.SendAsync(httpRequestMessage);
        }

        public async System.Threading.Tasks.Task ExportGenotypesToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/genotypes/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/genotypes/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async System.Threading.Tasks.Task ExportGenotypesToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/genotypes/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/genotypes/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnGetGenotypes(HttpRequestMessage requestMessage);

        public async Task<Radzen.ODataServiceResult<SmartClinic.Server.Models.SmartClinicDB.Genotype>> GetGenotypes(Query query)
        {
            return await GetGenotypes(filter:$"{query.Filter}", orderby:$"{query.OrderBy}", top:query.Top, skip:query.Skip, count:query.Top != null && query.Skip != null);
        }

        public async Task<Radzen.ODataServiceResult<SmartClinic.Server.Models.SmartClinicDB.Genotype>> GetGenotypes(string filter = default(string), string orderby = default(string), string expand = default(string), int? top = default(int?), int? skip = default(int?), bool? count = default(bool?), string format = default(string), string select = default(string), string apply = default(string))
        {
            var uri = new Uri(baseUri, $"Genotypes");
            uri = Radzen.ODataExtensions.GetODataUri(uri: uri, filter:filter, top:top, skip:skip, orderby:orderby, expand:expand, select:select, count:count, apply:apply);

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, uri);

            OnGetGenotypes(httpRequestMessage);

            var response = await httpClient.SendAsync(httpRequestMessage);

            return await Radzen.HttpResponseMessageExtensions.ReadAsync<Radzen.ODataServiceResult<SmartClinic.Server.Models.SmartClinicDB.Genotype>>(response);
        }

        partial void OnCreateGenotype(HttpRequestMessage requestMessage);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.Genotype> CreateGenotype(SmartClinic.Server.Models.SmartClinicDB.Genotype genotype = default(SmartClinic.Server.Models.SmartClinicDB.Genotype))
        {
            var uri = new Uri(baseUri, $"Genotypes");

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, uri);

            httpRequestMessage.Content = new StringContent(Radzen.ODataJsonSerializer.Serialize(genotype), Encoding.UTF8, "application/json");

            OnCreateGenotype(httpRequestMessage);

            var response = await httpClient.SendAsync(httpRequestMessage);

            return await Radzen.HttpResponseMessageExtensions.ReadAsync<SmartClinic.Server.Models.SmartClinicDB.Genotype>(response);
        }

        partial void OnDeleteGenotype(HttpRequestMessage requestMessage);

        public async Task<HttpResponseMessage> DeleteGenotype(byte genotypeId = default(byte))
        {
            var uri = new Uri(baseUri, $"Genotypes({genotypeId})");

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Delete, uri);

            OnDeleteGenotype(httpRequestMessage);

            return await httpClient.SendAsync(httpRequestMessage);
        }

        partial void OnGetGenotypeByGenotypeId(HttpRequestMessage requestMessage);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.Genotype> GetGenotypeByGenotypeId(string expand = default(string), byte genotypeId = default(byte))
        {
            var uri = new Uri(baseUri, $"Genotypes({genotypeId})");

            uri = Radzen.ODataExtensions.GetODataUri(uri: uri, filter:null, top:null, skip:null, orderby:null, expand:expand, select:null, count:null);

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, uri);

            OnGetGenotypeByGenotypeId(httpRequestMessage);

            var response = await httpClient.SendAsync(httpRequestMessage);

            return await Radzen.HttpResponseMessageExtensions.ReadAsync<SmartClinic.Server.Models.SmartClinicDB.Genotype>(response);
        }

        partial void OnUpdateGenotype(HttpRequestMessage requestMessage);
        
        public async Task<HttpResponseMessage> UpdateGenotype(byte genotypeId = default(byte), SmartClinic.Server.Models.SmartClinicDB.Genotype genotype = default(SmartClinic.Server.Models.SmartClinicDB.Genotype))
        {
            var uri = new Uri(baseUri, $"Genotypes({genotypeId})");

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Patch, uri);

            httpRequestMessage.Headers.Add("If-Match", genotype.ETag);    

            httpRequestMessage.Content = new StringContent(Radzen.ODataJsonSerializer.Serialize(genotype), Encoding.UTF8, "application/json");

            OnUpdateGenotype(httpRequestMessage);

            return await httpClient.SendAsync(httpRequestMessage);
        }

        public async System.Threading.Tasks.Task ExportGendersToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/genders/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/genders/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async System.Threading.Tasks.Task ExportGendersToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/genders/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/genders/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnGetGenders(HttpRequestMessage requestMessage);

        public async Task<Radzen.ODataServiceResult<SmartClinic.Server.Models.SmartClinicDB.Gender>> GetGenders(Query query)
        {
            return await GetGenders(filter:$"{query.Filter}", orderby:$"{query.OrderBy}", top:query.Top, skip:query.Skip, count:query.Top != null && query.Skip != null);
        }

        public async Task<Radzen.ODataServiceResult<SmartClinic.Server.Models.SmartClinicDB.Gender>> GetGenders(string filter = default(string), string orderby = default(string), string expand = default(string), int? top = default(int?), int? skip = default(int?), bool? count = default(bool?), string format = default(string), string select = default(string), string apply = default(string))
        {
            var uri = new Uri(baseUri, $"Genders");
            uri = Radzen.ODataExtensions.GetODataUri(uri: uri, filter:filter, top:top, skip:skip, orderby:orderby, expand:expand, select:select, count:count, apply:apply);

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, uri);

            OnGetGenders(httpRequestMessage);

            var response = await httpClient.SendAsync(httpRequestMessage);

            return await Radzen.HttpResponseMessageExtensions.ReadAsync<Radzen.ODataServiceResult<SmartClinic.Server.Models.SmartClinicDB.Gender>>(response);
        }

        partial void OnCreateGender(HttpRequestMessage requestMessage);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.Gender> CreateGender(SmartClinic.Server.Models.SmartClinicDB.Gender gender = default(SmartClinic.Server.Models.SmartClinicDB.Gender))
        {
            var uri = new Uri(baseUri, $"Genders");

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, uri);

            httpRequestMessage.Content = new StringContent(Radzen.ODataJsonSerializer.Serialize(gender), Encoding.UTF8, "application/json");

            OnCreateGender(httpRequestMessage);

            var response = await httpClient.SendAsync(httpRequestMessage);

            return await Radzen.HttpResponseMessageExtensions.ReadAsync<SmartClinic.Server.Models.SmartClinicDB.Gender>(response);
        }

        partial void OnDeleteGender(HttpRequestMessage requestMessage);

        public async Task<HttpResponseMessage> DeleteGender(byte genderId = default(byte))
        {
            var uri = new Uri(baseUri, $"Genders({genderId})");

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Delete, uri);

            OnDeleteGender(httpRequestMessage);

            return await httpClient.SendAsync(httpRequestMessage);
        }

        partial void OnGetGenderByGenderId(HttpRequestMessage requestMessage);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.Gender> GetGenderByGenderId(string expand = default(string), byte genderId = default(byte))
        {
            var uri = new Uri(baseUri, $"Genders({genderId})");

            uri = Radzen.ODataExtensions.GetODataUri(uri: uri, filter:null, top:null, skip:null, orderby:null, expand:expand, select:null, count:null);

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, uri);

            OnGetGenderByGenderId(httpRequestMessage);

            var response = await httpClient.SendAsync(httpRequestMessage);

            return await Radzen.HttpResponseMessageExtensions.ReadAsync<SmartClinic.Server.Models.SmartClinicDB.Gender>(response);
        }

        partial void OnUpdateGender(HttpRequestMessage requestMessage);
        
        public async Task<HttpResponseMessage> UpdateGender(byte genderId = default(byte), SmartClinic.Server.Models.SmartClinicDB.Gender gender = default(SmartClinic.Server.Models.SmartClinicDB.Gender))
        {
            var uri = new Uri(baseUri, $"Genders({genderId})");

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Patch, uri);

            httpRequestMessage.Headers.Add("If-Match", gender.ETag);    

            httpRequestMessage.Content = new StringContent(Radzen.ODataJsonSerializer.Serialize(gender), Encoding.UTF8, "application/json");

            OnUpdateGender(httpRequestMessage);

            return await httpClient.SendAsync(httpRequestMessage);
        }

        public async System.Threading.Tasks.Task ExportInsuranceProvidersToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/insuranceproviders/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/insuranceproviders/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async System.Threading.Tasks.Task ExportInsuranceProvidersToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/insuranceproviders/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/insuranceproviders/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnGetInsuranceProviders(HttpRequestMessage requestMessage);

        public async Task<Radzen.ODataServiceResult<SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider>> GetInsuranceProviders(Query query)
        {
            return await GetInsuranceProviders(filter:$"{query.Filter}", orderby:$"{query.OrderBy}", top:query.Top, skip:query.Skip, count:query.Top != null && query.Skip != null);
        }

        public async Task<Radzen.ODataServiceResult<SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider>> GetInsuranceProviders(string filter = default(string), string orderby = default(string), string expand = default(string), int? top = default(int?), int? skip = default(int?), bool? count = default(bool?), string format = default(string), string select = default(string), string apply = default(string))
        {
            var uri = new Uri(baseUri, $"InsuranceProviders");
            uri = Radzen.ODataExtensions.GetODataUri(uri: uri, filter:filter, top:top, skip:skip, orderby:orderby, expand:expand, select:select, count:count, apply:apply);

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, uri);

            OnGetInsuranceProviders(httpRequestMessage);

            var response = await httpClient.SendAsync(httpRequestMessage);

            return await Radzen.HttpResponseMessageExtensions.ReadAsync<Radzen.ODataServiceResult<SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider>>(response);
        }

        partial void OnCreateInsuranceProvider(HttpRequestMessage requestMessage);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider> CreateInsuranceProvider(SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider insuranceProvider = default(SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider))
        {
            var uri = new Uri(baseUri, $"InsuranceProviders");

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, uri);

            httpRequestMessage.Content = new StringContent(Radzen.ODataJsonSerializer.Serialize(insuranceProvider), Encoding.UTF8, "application/json");

            OnCreateInsuranceProvider(httpRequestMessage);

            var response = await httpClient.SendAsync(httpRequestMessage);

            return await Radzen.HttpResponseMessageExtensions.ReadAsync<SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider>(response);
        }

        partial void OnDeleteInsuranceProvider(HttpRequestMessage requestMessage);

        public async Task<HttpResponseMessage> DeleteInsuranceProvider(int insuranceProviderId = default(int))
        {
            var uri = new Uri(baseUri, $"InsuranceProviders({insuranceProviderId})");

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Delete, uri);

            OnDeleteInsuranceProvider(httpRequestMessage);

            return await httpClient.SendAsync(httpRequestMessage);
        }

        partial void OnGetInsuranceProviderByInsuranceProviderId(HttpRequestMessage requestMessage);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider> GetInsuranceProviderByInsuranceProviderId(string expand = default(string), int insuranceProviderId = default(int))
        {
            var uri = new Uri(baseUri, $"InsuranceProviders({insuranceProviderId})");

            uri = Radzen.ODataExtensions.GetODataUri(uri: uri, filter:null, top:null, skip:null, orderby:null, expand:expand, select:null, count:null);

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, uri);

            OnGetInsuranceProviderByInsuranceProviderId(httpRequestMessage);

            var response = await httpClient.SendAsync(httpRequestMessage);

            return await Radzen.HttpResponseMessageExtensions.ReadAsync<SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider>(response);
        }

        partial void OnUpdateInsuranceProvider(HttpRequestMessage requestMessage);
        
        public async Task<HttpResponseMessage> UpdateInsuranceProvider(int insuranceProviderId = default(int), SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider insuranceProvider = default(SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider))
        {
            var uri = new Uri(baseUri, $"InsuranceProviders({insuranceProviderId})");

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Patch, uri);

            httpRequestMessage.Headers.Add("If-Match", insuranceProvider.ETag);    

            httpRequestMessage.Content = new StringContent(Radzen.ODataJsonSerializer.Serialize(insuranceProvider), Encoding.UTF8, "application/json");

            OnUpdateInsuranceProvider(httpRequestMessage);

            return await httpClient.SendAsync(httpRequestMessage);
        }

        public async System.Threading.Tasks.Task ExportMaritalStatusesToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/maritalstatuses/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/maritalstatuses/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async System.Threading.Tasks.Task ExportMaritalStatusesToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/maritalstatuses/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/maritalstatuses/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnGetMaritalStatuses(HttpRequestMessage requestMessage);

        public async Task<Radzen.ODataServiceResult<SmartClinic.Server.Models.SmartClinicDB.MaritalStatus>> GetMaritalStatuses(Query query)
        {
            return await GetMaritalStatuses(filter:$"{query.Filter}", orderby:$"{query.OrderBy}", top:query.Top, skip:query.Skip, count:query.Top != null && query.Skip != null);
        }

        public async Task<Radzen.ODataServiceResult<SmartClinic.Server.Models.SmartClinicDB.MaritalStatus>> GetMaritalStatuses(string filter = default(string), string orderby = default(string), string expand = default(string), int? top = default(int?), int? skip = default(int?), bool? count = default(bool?), string format = default(string), string select = default(string), string apply = default(string))
        {
            var uri = new Uri(baseUri, $"MaritalStatuses");
            uri = Radzen.ODataExtensions.GetODataUri(uri: uri, filter:filter, top:top, skip:skip, orderby:orderby, expand:expand, select:select, count:count, apply:apply);

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, uri);

            OnGetMaritalStatuses(httpRequestMessage);

            var response = await httpClient.SendAsync(httpRequestMessage);

            return await Radzen.HttpResponseMessageExtensions.ReadAsync<Radzen.ODataServiceResult<SmartClinic.Server.Models.SmartClinicDB.MaritalStatus>>(response);
        }

        partial void OnCreateMaritalStatus(HttpRequestMessage requestMessage);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.MaritalStatus> CreateMaritalStatus(SmartClinic.Server.Models.SmartClinicDB.MaritalStatus maritalStatus = default(SmartClinic.Server.Models.SmartClinicDB.MaritalStatus))
        {
            var uri = new Uri(baseUri, $"MaritalStatuses");

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, uri);

            httpRequestMessage.Content = new StringContent(Radzen.ODataJsonSerializer.Serialize(maritalStatus), Encoding.UTF8, "application/json");

            OnCreateMaritalStatus(httpRequestMessage);

            var response = await httpClient.SendAsync(httpRequestMessage);

            return await Radzen.HttpResponseMessageExtensions.ReadAsync<SmartClinic.Server.Models.SmartClinicDB.MaritalStatus>(response);
        }

        partial void OnDeleteMaritalStatus(HttpRequestMessage requestMessage);

        public async Task<HttpResponseMessage> DeleteMaritalStatus(byte maritalStatusId = default(byte))
        {
            var uri = new Uri(baseUri, $"MaritalStatuses({maritalStatusId})");

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Delete, uri);

            OnDeleteMaritalStatus(httpRequestMessage);

            return await httpClient.SendAsync(httpRequestMessage);
        }

        partial void OnGetMaritalStatusByMaritalStatusId(HttpRequestMessage requestMessage);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.MaritalStatus> GetMaritalStatusByMaritalStatusId(string expand = default(string), byte maritalStatusId = default(byte))
        {
            var uri = new Uri(baseUri, $"MaritalStatuses({maritalStatusId})");

            uri = Radzen.ODataExtensions.GetODataUri(uri: uri, filter:null, top:null, skip:null, orderby:null, expand:expand, select:null, count:null);

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, uri);

            OnGetMaritalStatusByMaritalStatusId(httpRequestMessage);

            var response = await httpClient.SendAsync(httpRequestMessage);

            return await Radzen.HttpResponseMessageExtensions.ReadAsync<SmartClinic.Server.Models.SmartClinicDB.MaritalStatus>(response);
        }

        partial void OnUpdateMaritalStatus(HttpRequestMessage requestMessage);
        
        public async Task<HttpResponseMessage> UpdateMaritalStatus(byte maritalStatusId = default(byte), SmartClinic.Server.Models.SmartClinicDB.MaritalStatus maritalStatus = default(SmartClinic.Server.Models.SmartClinicDB.MaritalStatus))
        {
            var uri = new Uri(baseUri, $"MaritalStatuses({maritalStatusId})");

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Patch, uri);

            httpRequestMessage.Headers.Add("If-Match", maritalStatus.ETag);    

            httpRequestMessage.Content = new StringContent(Radzen.ODataJsonSerializer.Serialize(maritalStatus), Encoding.UTF8, "application/json");

            OnUpdateMaritalStatus(httpRequestMessage);

            return await httpClient.SendAsync(httpRequestMessage);
        }

        public async System.Threading.Tasks.Task ExportOccupationsToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/occupations/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/occupations/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async System.Threading.Tasks.Task ExportOccupationsToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/occupations/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/occupations/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnGetOccupations(HttpRequestMessage requestMessage);

        public async Task<Radzen.ODataServiceResult<SmartClinic.Server.Models.SmartClinicDB.Occupation>> GetOccupations(Query query)
        {
            return await GetOccupations(filter:$"{query.Filter}", orderby:$"{query.OrderBy}", top:query.Top, skip:query.Skip, count:query.Top != null && query.Skip != null);
        }

        public async Task<Radzen.ODataServiceResult<SmartClinic.Server.Models.SmartClinicDB.Occupation>> GetOccupations(string filter = default(string), string orderby = default(string), string expand = default(string), int? top = default(int?), int? skip = default(int?), bool? count = default(bool?), string format = default(string), string select = default(string), string apply = default(string))
        {
            var uri = new Uri(baseUri, $"Occupations");
            uri = Radzen.ODataExtensions.GetODataUri(uri: uri, filter:filter, top:top, skip:skip, orderby:orderby, expand:expand, select:select, count:count, apply:apply);

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, uri);

            OnGetOccupations(httpRequestMessage);

            var response = await httpClient.SendAsync(httpRequestMessage);

            return await Radzen.HttpResponseMessageExtensions.ReadAsync<Radzen.ODataServiceResult<SmartClinic.Server.Models.SmartClinicDB.Occupation>>(response);
        }

        partial void OnCreateOccupation(HttpRequestMessage requestMessage);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.Occupation> CreateOccupation(SmartClinic.Server.Models.SmartClinicDB.Occupation occupation = default(SmartClinic.Server.Models.SmartClinicDB.Occupation))
        {
            var uri = new Uri(baseUri, $"Occupations");

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, uri);

            httpRequestMessage.Content = new StringContent(Radzen.ODataJsonSerializer.Serialize(occupation), Encoding.UTF8, "application/json");

            OnCreateOccupation(httpRequestMessage);

            var response = await httpClient.SendAsync(httpRequestMessage);

            return await Radzen.HttpResponseMessageExtensions.ReadAsync<SmartClinic.Server.Models.SmartClinicDB.Occupation>(response);
        }

        partial void OnDeleteOccupation(HttpRequestMessage requestMessage);

        public async Task<HttpResponseMessage> DeleteOccupation(int occupationId = default(int))
        {
            var uri = new Uri(baseUri, $"Occupations({occupationId})");

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Delete, uri);

            OnDeleteOccupation(httpRequestMessage);

            return await httpClient.SendAsync(httpRequestMessage);
        }

        partial void OnGetOccupationByOccupationId(HttpRequestMessage requestMessage);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.Occupation> GetOccupationByOccupationId(string expand = default(string), int occupationId = default(int))
        {
            var uri = new Uri(baseUri, $"Occupations({occupationId})");

            uri = Radzen.ODataExtensions.GetODataUri(uri: uri, filter:null, top:null, skip:null, orderby:null, expand:expand, select:null, count:null);

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, uri);

            OnGetOccupationByOccupationId(httpRequestMessage);

            var response = await httpClient.SendAsync(httpRequestMessage);

            return await Radzen.HttpResponseMessageExtensions.ReadAsync<SmartClinic.Server.Models.SmartClinicDB.Occupation>(response);
        }

        partial void OnUpdateOccupation(HttpRequestMessage requestMessage);
        
        public async Task<HttpResponseMessage> UpdateOccupation(int occupationId = default(int), SmartClinic.Server.Models.SmartClinicDB.Occupation occupation = default(SmartClinic.Server.Models.SmartClinicDB.Occupation))
        {
            var uri = new Uri(baseUri, $"Occupations({occupationId})");

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Patch, uri);

            httpRequestMessage.Headers.Add("If-Match", occupation.ETag);    

            httpRequestMessage.Content = new StringContent(Radzen.ODataJsonSerializer.Serialize(occupation), Encoding.UTF8, "application/json");

            OnUpdateOccupation(httpRequestMessage);

            return await httpClient.SendAsync(httpRequestMessage);
        }

        public async System.Threading.Tasks.Task ExportPatientsToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/patients/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/patients/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async System.Threading.Tasks.Task ExportPatientsToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/patients/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/patients/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnGetPatients(HttpRequestMessage requestMessage);

        public async Task<Radzen.ODataServiceResult<SmartClinic.Server.Models.SmartClinicDB.Patient>> GetPatients(Query query)
        {
            return await GetPatients(filter:$"{query.Filter}", orderby:$"{query.OrderBy}", top:query.Top, skip:query.Skip, count:query.Top != null && query.Skip != null);
        }

        public async Task<Radzen.ODataServiceResult<SmartClinic.Server.Models.SmartClinicDB.Patient>> GetPatients(string filter = default(string), string orderby = default(string), string expand = default(string), int? top = default(int?), int? skip = default(int?), bool? count = default(bool?), string format = default(string), string select = default(string), string apply = default(string))
        {
            var uri = new Uri(baseUri, $"Patients");
            uri = Radzen.ODataExtensions.GetODataUri(uri: uri, filter:filter, top:top, skip:skip, orderby:orderby, expand:expand, select:select, count:count, apply:apply);

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, uri);

            OnGetPatients(httpRequestMessage);

            var response = await httpClient.SendAsync(httpRequestMessage);

            return await Radzen.HttpResponseMessageExtensions.ReadAsync<Radzen.ODataServiceResult<SmartClinic.Server.Models.SmartClinicDB.Patient>>(response);
        }

        partial void OnCreatePatient(HttpRequestMessage requestMessage);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.Patient> CreatePatient(SmartClinic.Server.Models.SmartClinicDB.Patient patient = default(SmartClinic.Server.Models.SmartClinicDB.Patient))
        {
            var uri = new Uri(baseUri, $"Patients");

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, uri);

            httpRequestMessage.Content = new StringContent(Radzen.ODataJsonSerializer.Serialize(patient), Encoding.UTF8, "application/json");

            OnCreatePatient(httpRequestMessage);

            var response = await httpClient.SendAsync(httpRequestMessage);

            return await Radzen.HttpResponseMessageExtensions.ReadAsync<SmartClinic.Server.Models.SmartClinicDB.Patient>(response);
        }

        partial void OnDeletePatient(HttpRequestMessage requestMessage);

        public async Task<HttpResponseMessage> DeletePatient(long patientId = default(long))
        {
            var uri = new Uri(baseUri, $"Patients({patientId})");

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Delete, uri);

            OnDeletePatient(httpRequestMessage);

            return await httpClient.SendAsync(httpRequestMessage);
        }

        partial void OnGetPatientByPatientId(HttpRequestMessage requestMessage);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.Patient> GetPatientByPatientId(string expand = default(string), long patientId = default(long))
        {
            var uri = new Uri(baseUri, $"Patients({patientId})");

            uri = Radzen.ODataExtensions.GetODataUri(uri: uri, filter:null, top:null, skip:null, orderby:null, expand:expand, select:null, count:null);

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, uri);

            OnGetPatientByPatientId(httpRequestMessage);

            var response = await httpClient.SendAsync(httpRequestMessage);

            return await Radzen.HttpResponseMessageExtensions.ReadAsync<SmartClinic.Server.Models.SmartClinicDB.Patient>(response);
        }

        partial void OnUpdatePatient(HttpRequestMessage requestMessage);
        
        public async Task<HttpResponseMessage> UpdatePatient(long patientId = default(long), SmartClinic.Server.Models.SmartClinicDB.Patient patient = default(SmartClinic.Server.Models.SmartClinicDB.Patient))
        {
            var uri = new Uri(baseUri, $"Patients({patientId})");

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Patch, uri);

            httpRequestMessage.Headers.Add("If-Match", patient.ETag);    

            httpRequestMessage.Content = new StringContent(Radzen.ODataJsonSerializer.Serialize(patient), Encoding.UTF8, "application/json");

            OnUpdatePatient(httpRequestMessage);

            return await httpClient.SendAsync(httpRequestMessage);
        }

        public async System.Threading.Tasks.Task ExportStatesToExcel(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/states/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/states/excel(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        public async System.Threading.Tasks.Task ExportStatesToCSV(Query query = null, string fileName = null)
        {
            navigationManager.NavigateTo(query != null ? query.ToUrl($"export/smartclinicdb/states/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')") : $"export/smartclinicdb/states/csv(fileName='{(!string.IsNullOrEmpty(fileName) ? UrlEncoder.Default.Encode(fileName) : "Export")}')", true);
        }

        partial void OnGetStates(HttpRequestMessage requestMessage);

        public async Task<Radzen.ODataServiceResult<SmartClinic.Server.Models.SmartClinicDB.State>> GetStates(Query query)
        {
            return await GetStates(filter:$"{query.Filter}", orderby:$"{query.OrderBy}", top:query.Top, skip:query.Skip, count:query.Top != null && query.Skip != null);
        }

        public async Task<Radzen.ODataServiceResult<SmartClinic.Server.Models.SmartClinicDB.State>> GetStates(string filter = default(string), string orderby = default(string), string expand = default(string), int? top = default(int?), int? skip = default(int?), bool? count = default(bool?), string format = default(string), string select = default(string), string apply = default(string))
        {
            var uri = new Uri(baseUri, $"States");
            uri = Radzen.ODataExtensions.GetODataUri(uri: uri, filter:filter, top:top, skip:skip, orderby:orderby, expand:expand, select:select, count:count, apply:apply);

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, uri);

            OnGetStates(httpRequestMessage);

            var response = await httpClient.SendAsync(httpRequestMessage);

            return await Radzen.HttpResponseMessageExtensions.ReadAsync<Radzen.ODataServiceResult<SmartClinic.Server.Models.SmartClinicDB.State>>(response);
        }

        partial void OnCreateState(HttpRequestMessage requestMessage);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.State> CreateState(SmartClinic.Server.Models.SmartClinicDB.State state = default(SmartClinic.Server.Models.SmartClinicDB.State))
        {
            var uri = new Uri(baseUri, $"States");

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, uri);

            httpRequestMessage.Content = new StringContent(Radzen.ODataJsonSerializer.Serialize(state), Encoding.UTF8, "application/json");

            OnCreateState(httpRequestMessage);

            var response = await httpClient.SendAsync(httpRequestMessage);

            return await Radzen.HttpResponseMessageExtensions.ReadAsync<SmartClinic.Server.Models.SmartClinicDB.State>(response);
        }

        partial void OnDeleteState(HttpRequestMessage requestMessage);

        public async Task<HttpResponseMessage> DeleteState(int stateId = default(int))
        {
            var uri = new Uri(baseUri, $"States({stateId})");

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Delete, uri);

            OnDeleteState(httpRequestMessage);

            return await httpClient.SendAsync(httpRequestMessage);
        }

        partial void OnGetStateByStateId(HttpRequestMessage requestMessage);

        public async Task<SmartClinic.Server.Models.SmartClinicDB.State> GetStateByStateId(string expand = default(string), int stateId = default(int))
        {
            var uri = new Uri(baseUri, $"States({stateId})");

            uri = Radzen.ODataExtensions.GetODataUri(uri: uri, filter:null, top:null, skip:null, orderby:null, expand:expand, select:null, count:null);

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, uri);

            OnGetStateByStateId(httpRequestMessage);

            var response = await httpClient.SendAsync(httpRequestMessage);

            return await Radzen.HttpResponseMessageExtensions.ReadAsync<SmartClinic.Server.Models.SmartClinicDB.State>(response);
        }

        partial void OnUpdateState(HttpRequestMessage requestMessage);
        
        public async Task<HttpResponseMessage> UpdateState(int stateId = default(int), SmartClinic.Server.Models.SmartClinicDB.State state = default(SmartClinic.Server.Models.SmartClinicDB.State))
        {
            var uri = new Uri(baseUri, $"States({stateId})");

            var httpRequestMessage = new HttpRequestMessage(HttpMethod.Patch, uri);

            httpRequestMessage.Headers.Add("If-Match", state.ETag);    

            httpRequestMessage.Content = new StringContent(Radzen.ODataJsonSerializer.Serialize(state), Encoding.UTF8, "application/json");

            OnUpdateState(httpRequestMessage);

            return await httpClient.SendAsync(httpRequestMessage);
        }
    }
}