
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
    }
}