using GoRegister.ApplicationCore.Data.Models;
using GoRegister.ApplicationCore.Domain.Registration.Framework;
using GoRegister.ApplicationCore.Domain.Registration.Framework.Translators;
using System.Threading.Tasks;
using GoRegister.ApplicationCore.Data.Enums;
using OfficeOpenXml;
using GoRegister.ApplicationCore.Domain.Registration.Fields.Text;
using GoRegister.ApplicationCore.Domain.Registration.Framework.Models;
using System.ComponentModel.DataAnnotations;
using GoRegister.ApplicationCore.Data;
using Microsoft.EntityFrameworkCore;
using GoRegister.ApplicationCore.Domain.Settings.Services;
using Microsoft.CodeAnalysis;
using GoRegister.ApplicationCore.Data.Models.Fields;
using System;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using GoRegister.ApplicationCore.Domain.Auth;
using GoRegister.ApplicationCore.Domain.Countries;
using Microsoft.Extensions.Configuration;
using SendGrid.Helpers.Mail;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Net.Http.Json;
using Microsoft.Extensions.Hosting;
using System.Diagnostics;

namespace GoRegister.ApplicationCore.Domain.Registration.Fields.Budget
{
    public class BudgetFormDriver : InputFormDriverBase<BudgetField, string, TextFieldDisplayModel>
    {
        private readonly ApplicationDbContext _db;
        private readonly IProjectSettingsAccessor _projectSettingsAccessor;
        private readonly IConfiguration _configuration;
        private readonly ITokenizer _tokenizer;
        public BudgetFormDriver(ApplicationDbContext db, IProjectSettingsAccessor projectSettingsAccessor, IConfiguration configuration, ITokenizer tokenize)
        {
            _db = db;
            _projectSettingsAccessor = projectSettingsAccessor;
            _configuration = configuration;
            _tokenizer = tokenize;
        }
        protected override string OverrideName => "Budget";
        protected override string DataTagFixed => "Budget";
        public override FieldTypeEnum FieldType => FieldTypeEnum.Budget;

        public override IFormResponseTranslator<string> FormResponseTranslator => new StringFormResponseTranslator();

        public override DataStorageStrategyEnum StorageStrategy => DataStorageStrategyEnum.String;
        public override async Task<TextFieldDisplayModel> Display(TextFieldDisplayModel model, BudgetField field, FieldDisplayContext fieldDisplayContextMRF, int projectId = 0, string LangCode = null)
        {
            //var model = new TextFieldDisplayModel();
            var langTranslation = await _db.LanguageResource.Where(t => t.DataTag == "MRFSELCURR" && t.LanguageCode == LangCode).Select(l => l.LanguageResourceText).FirstOrDefaultAsync();
            model.Type = "text-input";
            model.InputType = "number";
            rate er = new rate();
            if (Debugger.IsAttached)
            {
                //string result = "{exchange_rates:[{base_currency:\"USD\",transaction_currency:\"INR\",currency_rate:\"0.0120127\"},{base_currency:\"USD\",transaction_currency:\"GBP\",currency_rate:\"0.0120127\"},{base_currency:\"USD\",transaction_currency:\"EUR\",currency_rate:\"0.0120127\"}]}";
                string result = "{\"exchange_rates\":[{\"base_currency\":\"USD\",\"transaction_currency\":\"INR\",\"currency_rate\":\"0.0112026\"},{\"base_currency\":\"USD\",\"transaction_currency\":\"INR\",\"currency_rate\":\"1.15735\"},{\"base_currency\":\"USD\",\"transaction_currency\":\"INR\",\"currency_rate\":\"1.31619\"}]}";
                var exr = JsonConvert.DeserializeObject<rate>(result);
                List<currencyrates> rates = new List<currencyrates>();
                currencyrates curdef = new currencyrates();
                curdef.id = -1;
                curdef.name = langTranslation;
                rates.Add(curdef);
                foreach (var r in exr.exchange_rates)
                {
                    currencyrates cur = new currencyrates();
                    cur.id = Convert.ToDecimal(r.currency_rate);
                    cur.name = r.transaction_currency;
                    var duprate = rates.Where(r => r.name == cur.name).SingleOrDefault();
                    if (duprate == null)
                        rates.Add(cur);
                }
                model.rates = JsonConvert.SerializeObject(rates);
            }
            else
            {
                try
                {
                    var requestorCountries = await _db.MRFServiceCountryMapping.Where(e => e.ProjectId == projectId && e.IsActive == true).ToListAsync();
                    PostCurrency para = new PostCurrency();
                    para.countries_iso = requestorCountries.Select(x => x.RequestCountryId).ToList();
                    var mrfSubsidiariesDetailsAPI = this._configuration.GetSection("APIDetails")["MRFCurrencyAPI"];
                    var accessToken = _tokenizer.Tokenize();
                    var project = await _db.Projects.FirstOrDefaultAsync(p => p.Id == projectId);
                    HttpClient client = new HttpClient();
                    client.BaseAddress = new Uri(mrfSubsidiariesDetailsAPI);
                    client.DefaultRequestHeaders.Add("Authorization", accessToken);
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    HttpResponseMessage response = await client.PostAsJsonAsync(client.BaseAddress, para);
                    if (response.IsSuccessStatusCode)
                    {
                        er = await response.Content.ReadFromJsonAsync<rate>();
                        //string result = "{exchange_rates:[{base_currency:\"USD\",transaction_currency:\"INR\",\"transaction_country\":\"IND\",currency_rate:\"0.0120127\"},{base_currency:\"USD\",\"transaction_country\":\"GBP\",transaction_currency:\"GBP\",currency_rate:\"0.0120127\"},{base_currency:\"USD\",\"transaction_country\":\"FIN\",transaction_currency:\"EUR\",currency_rate:\"0.0120127\"}]}"; //var er = JsonConvert.DeserializeObject<rate>(result);
                        List<currencyrates> rates = new List<currencyrates>();
                        currencyrates curdef = new currencyrates();
                        curdef.id = -1;
                        curdef.name = langTranslation;
                        rates.Add(curdef);
                        foreach (var r in er.exchange_rates)
                        {
                            currencyrates cur = new currencyrates();
                            cur.id = Convert.ToDecimal(r.currency_rate);
                            cur.name = r.transaction_currency;
                            var duprate = rates.Where(r => r.name == cur.name).SingleOrDefault();
                            if (duprate == null)
                                rates.Add(cur);
                        }
                        model.rates = JsonConvert.SerializeObject(rates);
                    }
                    else
                    {
                        model.rates = "";
                    }
                }
                catch(Exception ex)
                {
                    Serilog.Log.Error(ex, "Error Message in BudgetDriver: {Message}", ex.Message);
                    throw;
                }
            }
            model.Build(field);
            return await Task.FromResult(model);
        }
        protected override void Process(BudgetField field, ResponseResult<string> response, FieldResponseContext context)
        {
            if (response.HasValue)
                context.SetStringValue(response.Value);
            else
                context.ClearStringValue();
        }
        public override ResponseResult<string> GetExcelResponse(BudgetField field, ExcelRange excelRange)
        {
            if (string.IsNullOrWhiteSpace(excelRange.Text))
            {
                return ResponseResult.Empty<string>();
            }

            return ResponseResult.Ok(excelRange.Text?.Trim());
        }
        public override object BuildUserResponses(UserResponseContext userResponseContextMRF)
        {
            var foResult = userResponseContextMRF.UserFormResponseMRF.GetStringValue(userResponseContextMRF.FieldId);
            if (foResult)
                return foResult.Value;

            return null;
        }
        public async override Task ValidateAsync(BudgetField field, ResponseResult<string> responseMRF, FormValidationContext formValidationContextMRF, FieldResponseContext responseContext)
        {
            // generally this should be redundant as we'll always make the email field mandatory but that property could be manually changed in the db
            if (!responseMRF || string.IsNullOrWhiteSpace(responseMRF.Value))
            {
                formValidationContextMRF.AddError("Please provide Budget amount");
                return;
            }
            
            //try
            //{
            //    var budget = Convert.ToDouble(responseMRF.Value);
            //}
            //catch(Exception ex)
            //{
            //    formValidationContextMRF.AddError("Please provide Budget amount");
            //}
            
        }

    }
}
