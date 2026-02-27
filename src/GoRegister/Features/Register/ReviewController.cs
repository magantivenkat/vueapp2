using Fluid.Filters;
using GoRegister.ApplicationCore.Data;
using GoRegister.ApplicationCore.Data.Models;
using GoRegister.ApplicationCore.Domain.Auth;
using GoRegister.ApplicationCore.Domain.Countries;
using GoRegister.ApplicationCore.Domain.Registration.Models;
using GoRegister.ApplicationCore.Domain.Registration.Services;
using GoRegister.ApplicationCore.Framework.Identity;
using GoRegister.ApplicationCore.Services.Email;
using GoRegister.Areas.Admin.Models;
using GoRegister.Migrations;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using NuGet.Common;
using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace GoRegister.Features.Register
{
    public class ReviewController : Controller
    {
        private readonly IFormService _formService;
        private readonly ApplicationDbContext _context;
        private readonly IRegistrationService _registrationService;
        private readonly ICurrentUserAccessor _currentUserAccessor;
        private readonly IMediator _mediator;
        private readonly ICountryCacheService _countryCacheService;
        private readonly ITokenizer _tokenizer;
        private readonly IConfiguration _configuration;
        private readonly IEmailSendingService _emailSendingService;
        public ReviewController(IFormService formService, ApplicationDbContext context, IRegistrationService registrationService, ICurrentUserAccessor currentUserAccessor, IMediator mediator, ICountryCacheService countryCacheService, ITokenizer tokenizer, IConfiguration configuration, IEmailSendingService emailSendingService)
        {
            _formService = formService;
            _context = context;
            _registrationService = registrationService;
            _currentUserAccessor = currentUserAccessor;
            _mediator = mediator;
            _countryCacheService = countryCacheService;
            _tokenizer = tokenizer;
            _configuration = configuration;
            _emailSendingService = emailSendingService;
        }
        [HttpPost]
        public async Task<IActionResult> Post(ReviewDetails model)
        {
                var em = model;
                var ProjectId = await _context.Forms.Where(f => f.Id == em.FormId).Select(p => p.ProjectId).SingleOrDefaultAsync();
                var ApprovalEmails = await _context.MRFApprovalRuleDetails.Where(p => p.ProjectId == ProjectId).Select(a => a.ApproverEmailIds).ToListAsync();
                bool validEmail = false;
                foreach (var emailid in ApprovalEmails)
                {
                    if (emailid.Contains(';'))
                    {
                        var emailsplit = emailid.Split(';', StringSplitOptions.RemoveEmptyEntries);
                        foreach (var e in emailsplit)
                        {
                            if (e == em.ApproverEmail)
                            {
                                validEmail = true;
                                break;
                            }
                        }
                        if (validEmail)
                        {
                            break;
                        }

                    }
                    else if (emailid == em.ApproverEmail)
                    {
                        validEmail = true;
                        break;
                    }
                }
                if (validEmail)
                {
                    try
                    {
                        var mapper = await _context.MRFApprvalMAPWithUFR.Where(m => m.ProjectId == ProjectId && m.UserFormResponseId == model.UserFormResponseId && m.UserId == model.UserId).SingleOrDefaultAsync();
                        MRFApprovalActionDetails aad = new MRFApprovalActionDetails();
                        EmailTemplate emailTemplate = new EmailTemplate();
                        string subjct;
                        //var approver = em.ApproverEmail.Split('@', StringSplitOptions.RemoveEmptyEntries);
                        var approver = await _context.MRFApproverDetails.Where(a => a.IsActive == true && a.ProjectId == ProjectId && a.ApproverEmail == model.ApproverEmail.Trim()).FirstOrDefaultAsync();
                        ApplicationCore.Data.Models.Email emailnotification = new ApplicationCore.Data.Models.Email();
                        var mrfFromEmailId = this._configuration.GetSection("MRFNotifications")["MRFSubmisionFromEmailId"];
                        var cl = await _context.Clients.SingleOrDefaultAsync(c => c.ClientUuid == mapper.ClientGUID);
                        string clientName = cl.Name;
                        if (model.Status == "Approve")
                        {
                            emailTemplate = await _context.EmailTemplates.Include(e => e.Email).Where(e => e.ProjectId == ProjectId && e.LanguageCode==mapper.LanguageCode && e.Email.Name == "MRF Requestor Approved Email").FirstOrDefaultAsync();
                            emailnotification = await _context.Emails.SingleOrDefaultAsync(x => x.ProjectId == ProjectId && x.LanguageCode==mapper.LanguageCode && x.Name == "MRF Requestor Approved Email");
                            aad.Status = "approved";
                            subjct = emailnotification.Subject.Replace("[client name]", clientName);
                        }
                        else
                        {
                            emailTemplate = await _context.EmailTemplates.Include(e => e.Email).Where(e => e.ProjectId == ProjectId && e.LanguageCode==mapper.LanguageCode && e.Email.Name == "MRF Requestor Declined Email").FirstOrDefaultAsync();
                            emailnotification = await _context.Emails.SingleOrDefaultAsync(x => x.ProjectId == ProjectId && x.LanguageCode==mapper.LanguageCode && x.Name == "MRF Requestor Declined Email");
                            aad.Status = "rejected";
                            subjct = emailnotification.Subject.Replace("[clientname]", clientName);
                        }
                        aad.Comments = model.Comments;
                        aad.ApproverEmailId = model.ApproverEmail;
                        aad.UserGUID = mapper.UserGUID;
                        aad.ClientGUID = mapper.ClientGUID;
                        aad.ProjectId = ProjectId;
                        aad.MRFClinetResponseId = await _context.MRFClientResponseDetails.Where(m => m.FormId == model.FormId && m.UserGUID == aad.UserGUID && m.ClientGUID == aad.ClientGUID && m.ProjectId == ProjectId).Select(r => r.Id).SingleOrDefaultAsync();
                        aad.FormId = model.FormId;
                        aad.DateCreated = DateTime.UtcNow;
                        aad.UserFormResponseId = model.UserFormResponseId;

                        if (model.isTPNCountry == false)
                        {
                            //MC Api Obj
                            MRFApprovalObj mcObj = new MRFApprovalObj();
                            mcObj.ApproverActionAt = DateTime.UtcNow;
                            mcObj.ApproverEmail = model.ApproverEmail;
                            mcObj.ApproverComment = model.Comments;
                            mcObj.State = aad.Status;
                            mcObj.ApproverName = approver.FirstName + " " + approver.LastName;
                            var accessToken = _tokenizer.Tokenize();
                            var mrfApprovalAPI = this._configuration.GetSection("APIDetails")["MRFApprovalAPI"];
                            var data = new StringContent(JsonConvert.SerializeObject(mcObj), Encoding.UTF8, "application/json");
                            HttpClient client = new HttpClient();
                            client.BaseAddress = new Uri(mrfApprovalAPI + "/" + mapper.UserGUID);
                            client.DefaultRequestHeaders.Add("Authorization", accessToken);
                            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                            var result = await client.PostAsync(client.BaseAddress, data);
                            string resultContent = await result.Content.ReadAsStringAsync();
                            if (result.StatusCode == System.Net.HttpStatusCode.OK)
                            {
                                await _context.MRFApprovalActionDetails.AddAsync(aad);
                                mapper.Status = aad.Status;
                                _context.MRFApprvalMAPWithUFR.Update(mapper);
                                _context.SaveChanges();

                                StringBuilder emailBody = new StringBuilder(emailTemplate.BodyHtml);

                                emailBody.Replace("[UserName]", mapper.FirstName + " " + mapper.LastName);
                                emailBody.Replace("[MRFEventName]", model.EventName.ToString());
                                emailBody.Replace("[approvername]", approver.FirstName + " " + approver.LastName);
                                emailBody.Replace("[approvaldate]", DateTime.UtcNow.Date.ToString("dd-MMM-yyyy"));
                                emailBody.Replace("[companyname]", clientName);
                                emailBody.Replace("[reasonforrejection]", model.Comments);
                                emailBody.Replace("&lt;", "<");
                                emailBody.Replace("&gt;", ">");
                                emailBody.Replace("<br>", "");
                                emailBody.Replace("&nbsp;", "");

                                var emailObject = new EmailObject
                                {
                                    Subject = subjct,
                                    //Bcc = "",
                                    //Cc = "",
                                    Bcc = emailnotification.Bcc,
                                    Cc = emailnotification.Cc,
                                    Body = emailBody.ToString(),
                                    FromEmail = mrfFromEmailId.ToString(),
                                    FromEmailDisplayName = "MRF",
                                    To = mapper.Email
                                };
                                await _emailSendingService.Send(emailObject);
                           // var selectedLanguage = _formService.GetPreferredLanguage();
                            var successmsg = await _context.LanguageResource.Where(l => l.DataTag == "MRFApproveMSG" && l.LanguageCode == mapper.LanguageCode).Select(l => l.LanguageResourceText).FirstOrDefaultAsync();
                            HttpContext.Session.SetString("successmsg", successmsg);
                            return View("Success");
                            }
                            else
                            {
                                Serilog.Log.Error("Error Message in ReviewController: {Message}", result.ReasonPhrase + " [StatusCode]:" + result.StatusCode);
                                return View("Error");

                            }
                        }
                        else
                        {

                            await _context.MRFApprovalActionDetails.AddAsync(aad);
                            mapper.Status= aad.Status;
                            _context.MRFApprvalMAPWithUFR.Update(mapper);
                            _context.SaveChanges();
                            StringBuilder emailBody = new StringBuilder(emailTemplate.BodyHtml);

                            emailBody.Replace("[UserName]", mapper.FirstName + " " + mapper.LastName);
                            emailBody.Replace("[MRFEventName]", model.EventName.ToString());
                            emailBody.Replace("[approvername]", approver.FirstName + " " + approver.LastName);
                            emailBody.Replace("[approvaldate]", DateTime.UtcNow.Date.ToString("dd-MMM-yyyy"));
                            emailBody.Replace("[companyname]", clientName);
                            emailBody.Replace("[reasonforrejection]", model.Comments);
                            emailBody.Replace("&lt;", "<");
                            emailBody.Replace("&gt;", ">");
                            emailBody.Replace("<br>", "");
                            emailBody.Replace("&nbsp;", "");

                            var emailObject = new EmailObject
                            {
                                Subject = subjct,
                                //Bcc = "",
                                //Cc = "",
                                Bcc = emailnotification.Bcc,
                                Cc = model.TPNClientEmails,
                                Body = emailBody.ToString(),
                                FromEmail = mrfFromEmailId.ToString(),
                                FromEmailDisplayName = "MRF",
                                To = mapper.Email
                            };
                            await _emailSendingService.Send(emailObject);
                           
                            var successmsg = await _context.LanguageResource.Where(l => l.DataTag == "MRFApproveMSG" && l.LanguageCode == mapper.LanguageCode).Select(l=>l.LanguageResourceText).FirstOrDefaultAsync();
                            HttpContext.Session.SetString("successmsg", successmsg);
                            return View("Success");
                        }
                    }
                    catch (Exception ex)
                    {
                        Serilog.Log.Error(ex, "Error Message in ReviewController: {Message}", ex.Message);
                        throw;
                    }
                }
                else
                {
                    return View("Denied");
                }
        }
    }
}
public class MRFApprovalObj
{
    public string ApproverComment { get; set; }
    public DateTime ApproverActionAt { get; set; }
    public string State { get; set; }
    public string ApproverEmail { get; set; }
    public string ApproverName { get; set; }
}
