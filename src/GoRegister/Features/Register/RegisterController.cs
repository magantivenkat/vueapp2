/* MRF Changes: Clear first 3 entities of on User MRF Registration form
Modified Date: 18th October 2022
Modified By: Mandar.Khade@amexgbt.com
Team member: Harish.Rane@amexgbt.com
JIRA Ticket No: GoRegister / GOR - 238 - New */

using AutoMapper;
using GoRegister.ApplicationCore.Data;
using GoRegister.ApplicationCore.Data.Enums;
using GoRegister.ApplicationCore.Data.Models;
using GoRegister.ApplicationCore.Domain.Auth;
using GoRegister.ApplicationCore.Domain.Countries;
using GoRegister.ApplicationCore.Domain.Registration;
using GoRegister.ApplicationCore.Domain.Registration.Commands;
using GoRegister.ApplicationCore.Domain.Registration.Framework;
using GoRegister.ApplicationCore.Domain.Registration.Framework.Builder;
using GoRegister.ApplicationCore.Domain.Registration.Models;
using GoRegister.ApplicationCore.Domain.Registration.Queries;
using GoRegister.ApplicationCore.Domain.Registration.Services;
using GoRegister.ApplicationCore.Framework.Domain;
using GoRegister.ApplicationCore.Framework.Identity;
using GoRegister.Framework.MVC;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Logical;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;


namespace GoRegister.Features.Register
{
    public class RegisterController : Controller
    {
        private readonly IFormService _formService;
        private readonly ApplicationDbContext _context;
        private readonly IRegistrationService _registrationService;
        private readonly ICurrentUserAccessor _currentUserAccessor;
        private readonly IMediator _mediator;
        private readonly ICountryCacheService _countryCacheService;
        private readonly ITokenizer _tokenizer;
        private readonly IHttpContextAccessor _http;
        public RegisterController(
            ApplicationDbContext context,
            IFormService formService, IRegistrationService registrationService, IMediator mediator, ICurrentUserAccessor currentUserAccessor, ICountryCacheService countryCacheService,
            ITokenizer tokenize, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _formService = formService;
            _registrationService = registrationService;
            _mediator = mediator;
            _currentUserAccessor = currentUserAccessor;
            _countryCacheService = countryCacheService;
            _tokenizer = tokenize;
            _http = httpContextAccessor;
        }

        [HttpGet]
        [Route("~/MRF")]
        public async Task<IActionResult> Index(int? typeId)
        {
            var selectedLanguage = _formService.GetPreferredLanguage();
            ViewData["SelectedLanguage"] = selectedLanguage;

            var query = new IndexHandler.Query()
            {
                RegistrationTypeId = typeId,
                userFormResponseId = "",
                selectedLangCode = selectedLanguage
            };

            var result = await _mediator.Send(query);

            if (result.Status == IndexHandler.ResponseStatus.DisplayRegistration)
            {

                string keyId = string.Empty;

                var formModel = await _formService.GetRegistrationForm();

                //Set Company Name
                foreach (var item in formModel.Form.RegistrationPages)
                {
                    keyId = item.Fields.FirstOrDefault(m => m.FieldTypeId == FieldTypeEnum.Textbox && m.DataTag.ToLower() == "companyname").Id.ToString();
                    break;
                }

                result.RegisterModel.User.Model.Clear();


                if (keyId != string.Empty)
                {
                    var project = await _context.Projects.FirstOrDefaultAsync(e => e.Id == formModel.Form.ProjectId);
                    var client = await _context.Clients.FirstOrDefaultAsync(e => e.ClientUuid == project.Prefix);
                    result.RegisterModel.User.Model[keyId] = client.Name;
                }

                //Set Approver1 email ids
                keyId = string.Empty;
                foreach (var item in formModel.Form.RegistrationPages)
                {
                    var approver1 = item.Fields.FirstOrDefault(m => m.FieldTypeId == FieldTypeEnum.Approver1 && m.DataTag.ToLower() == "approver1");
                    if (approver1 != null)
                    {
                        keyId = approver1.Id.ToString();
                    }
                    break;
                }

                // result.RegisterModel.User.Model.Clear();


                if (keyId != string.Empty)
                {
                    var approver1 = await _context.MRFApprovalRuleDetails.Where(e => e.ProjectId == formModel.Form.ProjectId && e.IsActive == true && e.ApprovalFieldId == Convert.ToInt32(keyId)).FirstOrDefaultAsync();
                    if (approver1 != null)
                        result.RegisterModel.User.Model[keyId] = approver1.ApproverEmailIds;
                }

                //Set Approver2 email ids
                keyId = string.Empty;
                foreach (var item in formModel.Form.RegistrationPages)
                {
                    var approver2 = item.Fields.FirstOrDefault(m => m.FieldTypeId == FieldTypeEnum.Approver2 && m.DataTag.ToLower() == "approver2");
                    if (approver2 != null)
                    {
                        keyId = approver2.Id.ToString();
                    }
                    break;
                }

                //result.RegisterModel.User.Model.Clear();


                if (keyId != string.Empty)
                {
                    var approver2 = await _context.MRFApprovalRuleDetails.Where(e => e.ProjectId == formModel.Form.ProjectId && e.IsActive == true && e.ApprovalFieldId == Convert.ToInt32(keyId)).FirstOrDefaultAsync();
                    if (approver2 != null)
                        result.RegisterModel.User.Model[keyId] = approver2.ApproverEmailIds;
                }

                //Set Approver3 email ids
                keyId = string.Empty;
                foreach (var item in formModel.Form.RegistrationPages)
                {
                    var approver3 = item.Fields.FirstOrDefault(m => m.FieldTypeId == FieldTypeEnum.Approver3 && m.DataTag.ToLower() == "approver3");
                    if (approver3 != null)
                    {
                        keyId = approver3.Id.ToString();
                    }
                    break;
                }

                //result.RegisterModel.User.Model.Clear();


                if (keyId != string.Empty)
                {
                    var approver3 = await _context.MRFApprovalRuleDetails.Where(e => e.ProjectId == formModel.Form.ProjectId && e.IsActive == true && e.ApprovalFieldId == Convert.ToInt32(keyId)).FirstOrDefaultAsync();
                    if (approver3 != null)
                        result.RegisterModel.User.Model[keyId] = approver3.ApproverEmailIds;
                }
                //Set Budget Value 0
                keyId= string.Empty;
                foreach (var item in formModel.Form.RegistrationPages)
                {
                    var budget = item.Fields.FirstOrDefault(m => m.FieldTypeId == FieldTypeEnum.Budget && m.DataTag.ToLower() == "budget");
                    if (budget != null)
                        keyId = budget.Id.ToString();
                    break;
                }

                if (keyId != string.Empty)
                {

                    result.RegisterModel.User.Model[keyId] = "0";
                }

                foreach (var item in formModel.Form.RegistrationPages)
                {
                    foreach (var itemField in item.Fields)
                    {
                        if (itemField.FieldTypeId == FieldTypeEnum.MRFDestination)
                        {

                            //formModel.
                            itemField.DefaultValue = _tokenizer.Tokenize();
                            //result.RegisterModel.User.Model

                        }
                        if (itemField.IsHidden == true && itemField.IsStandardField == true)
                        {
                            var keyIdField = itemField.Id.ToString();
                            //result.RegisterModel.User.Model[keyIdField] = "dummy";
                            result.RegisterModel.User.Model[keyIdField] = itemField.DefaultValue ?? "dummy";
                        }
                    }

                }

                return View(result.RegisterModel);
            }

            switch (result.Status)
            {
                case IndexHandler.ResponseStatus.DisplayRegistration:
                    return View("Index", result.RegisterModel);
                case IndexHandler.ResponseStatus.DisplayRegistrationStatusPage:
                    return StatusPageResult(result.RegistrationStatusModel);
                case IndexHandler.ResponseStatus.NotFound:
                    return NotFound();
                case IndexHandler.ResponseStatus.RegistrationClosed:
                    return NotFound();
                default:
                    return NotFound();
            }
        }

        private IActionResult StatusPageResult(IndexHandler.RegistrationStatusModel registrationStatusModel)
        {
            return View("StatusPage", registrationStatusModel);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] FormModel model)
        {
			var selectedLanguage = _formService.GetPreferredLanguage();
            model.User.Language = selectedLanguage;

			var query = new RegisterHandler.Query { Model = model };
            var result = await _mediator.Send(query);

			//Clear language
			//_http.HttpContext.Session.Remove("preferredLanguage");

			return Json(result);
        }

        [Authorize]
        public async Task<IActionResult> Decline()
        {
            var result = await _mediator.Send(new DeclineHandler.Query());
            if (result.Failed)
            {
                return Content(((Error.Invalid)result.Error).Message);
            }

            return View(result.Value.Model);
        }

        [HttpPost, Authorize]
        public async Task<IActionResult> Decline([FromBody] FormModel model)
        {
            var query = new DeclineRegistration.Command { Model = model };
            var result = await _mediator.Send(query);
            return result.ToJsonResult();
        }

        [Authorize]
        public async Task<IActionResult> Cancel()
        {
            var result = await _mediator.Send(new CancelHandler.Query());
            if (result.Failed)
            {
                return Content(((Error.Invalid)result.Error).Message);
            }

            return View(result.Value.Model);
        }

        [HttpPost, Authorize]
        public async Task<IActionResult> Cancel([FromBody] FormModel model)
        {
            var query = new CancelRegistration.Command { Model = model };
            var result = await _mediator.Send(query);
            return result.ToJsonResult();
        }

        public IActionResult Preview()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> PreviewModel(int id, [FromBody] FormEditorUpdateModel vm)
        {
            var previewResult = await _registrationService.SaveForm(id, vm);

            var regTypeId = (await _context.RegistrationTypes.FirstAsync()).Id;
            // build reg model
            var model = await _formService.GenerateFormSchema(regTypeId, previewResult);
            var dict = new Dictionary<int, FormSchema>();
            dict.Add(regTypeId, model);
            return Ok(dict);
        }

        [HttpGet]
        [Route("~/MRFApproval")]
        public async Task<IActionResult> Approve(int? typeId, string info)
        {
            try
            {
                var infos = info.Split(':', StringSplitOptions.RemoveEmptyEntries);
                string email = infos[0];
                string formresId = infos[1];
                var userId = _currentUserAccessor.GetUserId().Value;
                StringBuilder tpnEmailIds = new StringBuilder();
                var dUser = await _context.Delegates.FirstOrDefaultAsync(u => u.Id == userId);
                var formModel = await _formService.GetRegistrationForm();
                var formResponse = await _formService.GetUserResponseModelbyId(formModel.Form.Id, userId, formresId);
                int checkIfCancelled = _context.MRFApprvalMAPWithUFR.Where(a => a.UserFormResponseId == Convert.ToInt32(formresId) && a.Status == "Cancelled").Count();
                if (checkIfCancelled == 0)
                {
                    var mapper = await _context.MRFApprvalMAPWithUFR.Where(a => a.UserFormResponseId == Convert.ToInt32(formresId)).SingleOrDefaultAsync();
                    var srvuuid = await _context.UserFieldResponses.Include(f => f.Field).Where(r => r.UserFormResponseId == Convert.ToInt32(formresId) && r.Field.DataTag == "ServicingCountry").SingleOrDefaultAsync();
                    var serv = await _context.MRFServiceCountryMapping.Where(e => e.ProjectId == mapper.ProjectId && e.ServiceCountryUuid == srvuuid.StringValue).FirstOrDefaultAsync();
                    var TPNClientList = await _context.TPNCountryClientEmails.Where(e => e.ClientUuid == mapper.ClientGUID && e.TPNCountry == serv.ServiceCountry && e.IsDeleted == false).ToListAsync();
                    var query = new IndexHandler.Query()
                    {
                        RegistrationTypeId = typeId,
                        userFormResponseId = formresId,
                        selectedLangCode=mapper.LanguageCode
                    };
                    var result = await _mediator.Send(query);
                    int checkIfApproved = _context.MRFApprovalActionDetails.Where(a => a.UserFormResponseId == Convert.ToInt32(formresId) && a.FormId == formModel.Form.Id).Count();
                    if (checkIfApproved == 0)
                    {
                        var regTypeId = formResponse.Value.GetRegistrationTypeIds();
                        ReviewDetails details = new ReviewDetails();
                        details.FormId = formModel.Form.Id;
                        details.UserId = userId;
                        details.ApproverEmail = email;
                        details.UserFormResponseId = Convert.ToInt32(formresId);
                        if (TPNClientList.Count > 0)
                        {
                            details.isTPNCountry = true;
                            foreach (var tpnEmail in TPNClientList)
                            {
                                tpnEmailIds.Append(tpnEmail.TPNEmail + ";");
                            }
                            details.TPNClientEmails = tpnEmailIds.ToString().TrimEnd(';');
                        }
                        else
                        {
                            details.isTPNCountry = false;
                            details.TPNClientEmails = "";
                        }
                        List<ReviewModel> data = new List<ReviewModel>();
                        var FormFields = result.RegisterModel.FormSchemas[regTypeId.First()];
                        foreach (var item in formModel.Form.RegistrationPages)
                        {
                            foreach (var field in item.Fields)
                            {
                                ReviewModel review = new ReviewModel();
                                review.Id = field.Id;
                                review.DataTag = field.DataTag;
                                review.SortOrder = field.SortOrder;
                                review.FieldTypeId = field.FieldTypeId;
                                review.Name = FormFields.Fields.Where(l=>Convert.ToInt32(l.Id)==field.Id).Select(e=>e.Label).FirstOrDefault();
                                if (review.Name==null|| review.Name.Trim() == String.Empty )
                                {
                                    review.Name = field.Name;
                                }
                                try
                                {
                                    if (review.DataTag == "FirstName")
                                    {
                                        review.Value = mapper.FirstName;
                                    }
                                    else if (review.DataTag == "LastName")
                                    {
                                        review.Value = mapper.LastName;
                                    }
                                    else if (review.DataTag == "Email")
                                    {
                                        review.Value = mapper.Email;
                                    }
                                    else
                                    {
                                        review.Value = result.RegisterModel.User.Model[field.Id.ToString()].ToString();
                                        if (field.DataTag == "EventName")
                                        {
                                            details.EventName = review.Value;
                                        }
                                    }
                                    if (field.DataTag == "Budget")
                                    {
                                        string[] bval = review.Value.Split('/', StringSplitOptions.RemoveEmptyEntries);
                                        review.Value = "$" + (Math.Round(Convert.ToDouble(bval[0]) * Convert.ToDouble(bval[1]), 2)).ToString();
                                    }
                                    else if (field.DataTag == "RequestorCountry")
                                    {
                                        var countries = await _countryCacheService.GetCountries();
                                        review.Value = countries.FirstOrDefault(i => i.ISO == review.Value).Name.ToString();
                                    }
                                    else if (field.DataTag == "DestinationExternalId")
                                    {
                                        string[] dest = review.Value.Split("|^|", StringSplitOptions.RemoveEmptyEntries);
                                        review.Value = dest[1];
                                    }
                                    else if (field.FieldTypeId == FieldTypeEnum.Checkbox || field.FieldTypeId == FieldTypeEnum.RadioButton)
                                    {
                                        if (mapper.LanguageCode == "en")
                                        {
                                            var txtVal = await _context.FieldOptions.Where(f => f.FieldId == review.Id && f.Id == Convert.ToInt32(review.Value)).Select(r => r.Description).FirstOrDefaultAsync();
                                            review.Value = txtVal;
                                        }
                                        else
                                        {
                                            var txtVal = await _context.FieldOptionResource.Where(f => f.FieldId == review.Id && f.FieldOptionId == Convert.ToInt32(review.Value) && f.LanguageCode==mapper.LanguageCode).Select(r => r.LanguageResourceText).FirstOrDefaultAsync();
                                            review.Value = txtVal;
                                        }
                                        
                                    }
                                    else if (field.DataTag.Contains("Date") || field.DataTag.Contains("date"))
                                    {
                                        DateTime date = new DateTime();
                                        date = Convert.ToDateTime(review.Value);
                                        //DateTime.TryParseExact(review.Value, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
                                        review.Value = date.ToString("dd-MM-yyyy");
                                    }
                                }
                                catch (Exception ex)
                                {
                                    review.Value = field.DefaultValue;
                                }
                                if (field.DataTag != "ServicingCountry")
                                {
                                    data.Add(review);
                                }

                            }


                        }
                        details.Response = data;
                        var approvalsection =await _context.LanguageResource.Where(l => l.DataTag == "MRFAPPROVALSELECT" && l.LanguageCode == mapper.LanguageCode).Select(l => l.LanguageResourceText).FirstOrDefaultAsync();
                        ViewData["ApprovalSection"] = approvalsection;
                        var comments = await _context.LanguageResource.Where(l => l.DataTag == "MRFAPPROVALComm" && l.LanguageCode == mapper.LanguageCode).Select(l => l.LanguageResourceText).FirstOrDefaultAsync();
                        ViewData["comments"] = comments;
                        var apprv = await _context.LanguageResource.Where(l => l.DataTag == "MRFAPPROVALAPPBTN" && l.LanguageCode == mapper.LanguageCode).Select(l => l.LanguageResourceText).FirstOrDefaultAsync();
                        ViewData["apprv"] = apprv;
                        var reject = await _context.LanguageResource.Where(l => l.DataTag == "MRFAPPROVALREJBTN" && l.LanguageCode == mapper.LanguageCode).Select(l => l.LanguageResourceText).FirstOrDefaultAsync();
                        ViewData["reject"] = reject;
                        var MRFAPPROVALCOMMVALIDMSG = await _context.LanguageResource.Where(l => l.DataTag == "MRFAPPROVALCOMMVALIDMSG" && l.LanguageCode == mapper.LanguageCode).Select(l => l.LanguageResourceText).FirstOrDefaultAsync();
                        ViewData["MRFAPPROVALCOMMVALIDMSG"] = MRFAPPROVALCOMMVALIDMSG;
                        return View("Approve", details);
                    }
                    else
                    {
                        var Approvedmsg = await _context.LanguageResource.Where(l => l.DataTag == "MRFREVIEWALREADY" && l.LanguageCode == mapper.LanguageCode).Select(l => l.LanguageResourceText).FirstOrDefaultAsync();
                        HttpContext.Session.SetString("MRFREVIEWALREADY", Approvedmsg);
                        return View("Approve", null);
                    }
                }
                else
                {
                    ReviewDetails details = new ReviewDetails();
                    details.Status = "Cancelled";
                    return View("Approve", details);
                }
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "Error Message in RegisterController: {Message}", ex.Message);
                throw;
            }
        }

        [HttpPost]
        [Route("~/ChangeLanguage")]
        public async Task<IActionResult> ChangeLanguage([FromBody] FormModel model)
        {
            var query = new RegisterHandler.Query { Model = model };
            var result = await _mediator.Send(query);
            return Json(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SetLanguage(string languageCode, string returnUrl)
        {
            if (string.IsNullOrWhiteSpace(languageCode))
                return BadRequest("Language is required.");

            //_http.HttpContext.Session.SetString("preferredLanguage", languageCode);
            _formService.SetPreferredLanguage(languageCode);

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction(nameof(Index));
        }

    }

    public class ControllerModelUpdater : IUpdateModel
    {
        private readonly Controller _controller;
        private readonly IFormCollection _formCollection;

        public ControllerModelUpdater(Controller controller)
        {
            _controller = controller;
        }

        public ControllerModelUpdater(Controller controller, IFormCollection formCollection) : this(controller)
        {
            _formCollection = formCollection;
        }

        public ModelStateDictionary ModelState => _controller.ModelState;
        public IFormCollection Form => _formCollection ?? _controller.HttpContext.Request.Form;

        public Task<bool> TryUpdateModelAsync<TModel>(TModel model) where TModel : class
        {
            return _controller.TryUpdateModelAsync<TModel>(model);
        }

        public Task<bool> TryUpdateModelAsync<TModel>(TModel model, string prefix) where TModel : class
        {
            return _controller.TryUpdateModelAsync<TModel>(model, prefix);
        }

        public Task<bool> TryUpdateModelAsync<TModel>(TModel model, string prefix, params Expression<Func<TModel, object>>[] includeExpressions) where TModel : class
        {
            return _controller.TryUpdateModelAsync<TModel>(model, prefix, includeExpressions);
        }

        public bool TryValidateModel(object model)
        {
            return _controller.TryValidateModel(model);
        }

        public bool TryValidateModel(object model, string prefix)
        {
            return _controller.TryValidateModel(model, prefix);
        }
    }


    public class UpdateModel
    {
        public IFormCollection FormCollection { get; set; }

    }
}