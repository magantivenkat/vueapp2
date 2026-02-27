using GoRegister.ApplicationCore.Framework.Domain;
using GoRegister.ApplicationCore.Services.FileStorage;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;
using System;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Serilog;
using System.Security.Authentication;
using GoRegister.ApplicationCore.Data;
using GoRegister.ApplicationCore.Data.Models;
using GoRegister.ApplicationCore.Framework.Identity;
using GoRegister.ApplicationCore.Data.Enums;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;
using GoRegister.ApplicationCore.Helpers;
using GoRegister.ApplicationCore.Framework.Multitenancy;

namespace GoRegister.ApplicationCore.Services.Email
{
    public interface IEmailSendingService
    {
        Task<Result> Send(EmailObject emailObject);

        Task<Result> SendWithAttachments(EmailObject emailObject);
    }

    public class SmtpEmailSendingService : IEmailSendingService
    {
        private readonly ILogger<SmtpEmailSendingService> _logger;
        private readonly IConfiguration _configuration;
        private readonly IFileStorage _fileStorage;
        private readonly ApplicationDbContext _db;
        private readonly ICurrentUserAccessor _currentUserAccessor;
        private readonly ITenantAccessor _tenantAccessor;
        public SmtpEmailSendingService(ILogger<SmtpEmailSendingService> logger, IConfiguration configuration, IFileStorage fileStorage, ApplicationDbContext db, ICurrentUserAccessor currentUserAccessor, ITenantAccessor tenantAccessor)
        {
            _logger = logger;
            _configuration = configuration;
            _fileStorage = fileStorage;
            _db = db;
            _currentUserAccessor = currentUserAccessor;
            _tenantAccessor = tenantAccessor;
        }

        public bool AwsSesCertificateValidationCallback(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
        {
            Log.Information("AwsSesCertificateValidationCallback:1");
            if (sslPolicyErrors == SslPolicyErrors.None)
                return true;

            Log.Information("SSL Policy Errors: {errors}", sslPolicyErrors);
            Log.Information("AwsSesCertificateValidationCallback:2");
            // Note: The following code casts to an X509Certificate2 because it's easier to get the
            // values for comparison, but it's possible to get them from an X509Certificate as well.
            if (certificate is X509Certificate2 certificate2)
            {
                Log.Information("AwsSesCertificateValidationCallback:3");
                var cn = certificate2.GetNameInfo(X509NameType.SimpleName, false);
                var fingerprint = certificate2.Thumbprint;
                var serial = certificate2.SerialNumber;
                var issuer = certificate2.Issuer;
                string[] issuerComponents = Regex.Split(issuer, @"\s*,\s*");
                Array.Sort(issuerComponents);
                issuer = String.Join(',', issuerComponents);

                byte[] rawCertData = certificate2.RawData;
                var encoded = PemEncoding.Write(
                    "CERTIFICATE",
                    rawCertData);

                // The result is a Char array, so convert to a string
                string pemCertificate = new string(encoded);

                Log.Information(
                    "Custom SSL certificate verification process invoked:\n" +
                    "CN: {cn}\n" +
                    "Issuer: {issuer}\n" +
                    "Serial: {serial}\n" +
                    "Fingerprint: {fingerprint}\n" +
                    "Not Before: {notBefore}\n" +
                    "Not After: {notAfter}\n\n" +
                    "{cert}",
                    cn, issuer, serial, fingerprint,
                    certificate2.NotBefore.ToString(),
                    certificate2.NotAfter.ToString(),
                    pemCertificate
                );
                Log.Information("Certificate Chain:");



                foreach (X509ChainElement element in chain.ChainElements)
                {
                    var certificateElement = element.Certificate;

                    byte[] rawCertData2 = certificateElement.RawData;
                    var encoded2 = PemEncoding.Write(
                        "CERTIFICATE",
                        rawCertData2);

                    // The result is a Char array, so convert to a string
                    string pemCertificate2 = new string(encoded2);

                    Log.Information(
                        "CN: {cn}\n" +
                        "Issuer: {issuer}\n" +
                        "Serial: {serial}\n" +
                        "Fingerprint: {fingerprint}\n" +
                        "Not Before: {notBefore}\n" +
                        "Not After: {notAfter}\n\n" +
                        "{cert}",
                        certificateElement.GetNameInfo(X509NameType.SimpleName, false),
                        certificateElement.Issuer,
                        certificateElement.SerialNumber,
                        certificateElement.Thumbprint,
                        certificateElement.NotBefore.ToString(),
                        certificateElement.NotAfter.ToString(),
                        pemCertificate2
                    );
                }

                if (
                    cn == "email-smtp.eu-west-1.amazonaws.com" &&
                    issuer == "C=US,CN=Amazon RSA 2048 M01,O=Amazon" &&
                    serial == "08621FE6C362F5C2CCDF352FE8C1B8F2" &&
                    fingerprint == "DA0388E0EA7DE19F4C24CE2B70579B82FC8ED234"
                )
                {
                    return true;
                }

                if (
                    cn == "email-smtp.eu-west-1.amazonaws.com" &&
                    issuer == "C=US,CN=Amazon RSA 2048 M04,O=Amazon" &&
                    serial == "023531A658BBC6AAC3FCC4C10FAAA1FF" &&
                    fingerprint == "EA57EBB9EE66E980B0D354F4D1E8FCCBBC51D85F"
                )
                {
                    return true;
                }

				if (
					 cn == "email-smtp.eu-west-1.amazonaws.com" &&
					 issuer == "C=US,CN=Amazon RSA 2048 M01,O=Amazon" &&
					 serial == "077784B840C10C1D04A4F37EE6602BAB" &&
					 fingerprint == "95BE94BB1FB33EED6D8466DE24D98C77A2F873CA"
			   )
				{
					return true;
				}

				return false;
            }
            Log.Information("AwsSesCertificateValidationCallback:4");

            return false;
        }

        //public async Task<Result> Send(EmailObject emailObject)
        //{
        //    var message = new MimeMessage();
        //    message.From.Add(new MailboxAddress(emailObject.FromEmailDisplayName, emailObject.FromEmail));

        //    string[] toEmails = emailObject.To.Split(";");

        //    foreach (var item in toEmails)
        //    {
        //        //message.To.Add(new MailboxAddress(item));
        //        message.To.Add(MailboxAddress.Parse(item));
        //    }

        //    if (!string.IsNullOrEmpty(emailObject.Cc))
        //    {
        //        string[] cCEmails = emailObject.Cc.Split(";");

        //        foreach (var itemcc in cCEmails)
        //        {
        //            message.Cc.Add(MailboxAddress.Parse(itemcc));
        //        }
        //    }
        //    if (!string.IsNullOrEmpty(emailObject.Bcc))
        //    {
        //        string[] bcCEmails = emailObject.Bcc.Split(";");

        //        foreach (var itembcc in bcCEmails)
        //        {
        //            message.Bcc.Add(MailboxAddress.Parse(itembcc));
        //        }
        //    }

        //    message.Subject = emailObject.Subject;

        //    var bodyBuilder = new BodyBuilder();
        //    bodyBuilder.HtmlBody = emailObject.Body; // currently only support html body

        //    message.Body = bodyBuilder.ToMessageBody();

        //    var smtpSettings = _configuration.GetSection("SmtpSettings").Get<SmtpSettings>();

        //    try
        //    {
        //        using (var client = new SmtpClient())
        //        {
        //            await client.ConnectAsync(smtpSettings.Host, smtpSettings.Port, smtpSettings.UseSsl);

        //            if (smtpSettings.UseAuthentication)
        //            {
        //                await client.AuthenticateAsync(smtpSettings.UserName, smtpSettings.Password);
        //            }

        //            await client.SendAsync(message);
        //            client.Disconnect(true);
        //            return Result.Ok();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, ex.Message);

        //        return Result.Fail();
        //    }
        //}

        public async Task<Result> Send(EmailObject emailObject)
        {
            EmailAudit audit = new EmailAudit();
            try
            {
                audit.DelegateUserId = _currentUserAccessor.GetUserId().Value;
            }catch(Exception ex)
            {
                //var defaulProject=await _db.Projects.SingleOrDefaultAsync(p => p.Name.Trim()==Constants.DefaultEmailTemplateProjectName);                
                var defaultUser= await _db.Delegates.SingleOrDefaultAsync(u => u.ProjectId==_tenantAccessor.Get.Id);
                audit.DelegateUserId = defaultUser.Id;
            }
            audit.FromEmailDisplayName = emailObject.FromEmailDisplayName;
            audit.To = emailObject.To;
            audit.Subject = emailObject.Subject;
            audit.Body = emailObject.Body;
            audit.Bcc = emailObject.Bcc;
            audit.Cc = emailObject.Cc;
            audit.DateCreatedUtc = DateTime.UtcNow;
            audit.FromEmail = emailObject.FromEmail;
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(emailObject.FromEmailDisplayName, emailObject.FromEmail));

            string[] toEmails = emailObject.To.Split(";");

            foreach (var item in toEmails)
            {
                //message.To.Add(new MailboxAddress(item));
                message.To.Add(MailboxAddress.Parse(item));
            }

            if (!string.IsNullOrEmpty(emailObject.Cc))
            {
                string[] cCEmails = emailObject.Cc.Split(";");

                foreach (var itemcc in cCEmails)
                {
                    message.Cc.Add(MailboxAddress.Parse(itemcc));
                }
            }
            if (!string.IsNullOrEmpty(emailObject.Bcc))
            {
                string[] bcCEmails = emailObject.Bcc.Split(";");

                foreach (var itembcc in bcCEmails)
                {
                    message.Bcc.Add(MailboxAddress.Parse(itembcc));
                }
            }

            message.Subject = emailObject.Subject;

            var bodyBuilder = new BodyBuilder();
            bodyBuilder.HtmlBody = emailObject.Body; // currently only support html body

            message.Body = bodyBuilder.ToMessageBody();

            var smtpSettings = _configuration.GetSection("SmtpSettings").Get<SmtpSettings>();

            try
            {
                Log.Information("SMTPSetting Host: {Host}", smtpSettings.Host);
                Log.Information("SMTPSetting Port: {Port} ", smtpSettings.Port);
                Log.Information("SMTPSetting UseSsl: {UseSsl}", smtpSettings.UseSsl);
                Log.Information("SMTPSetting User Authenticate: {Authrnticate}", smtpSettings.UseAuthentication);
                using (var client = new SmtpClient())
                {
                    Log.Information("SMTPSetting SslProtocols");
                    client.SslProtocols = SslProtocols.Tls12 | SslProtocols.Tls13;

                    Log.Information("SMTPSetting Callback");
                    client.ServerCertificateValidationCallback = AwsSesCertificateValidationCallback;
                    Log.Information("SMTPSetting clinet.ConnectAsync");
                    Random rand = new Random();
                    MailKit.Security.SecureSocketOptions opts = MailKit.Security.SecureSocketOptions.StartTls;
                    if (rand.Next(2) == 0)
                    {
                        opts = MailKit.Security.SecureSocketOptions.StartTlsWhenAvailable;
                    }
                    Log.Information("TLS Opts: {opts}", opts);

                    await client.ConnectAsync(smtpSettings.Host, smtpSettings.Port, opts);

                    if (smtpSettings.UseAuthentication)
                    {
                        Log.Information("SMTPSetting UseAuthentication");
                        await client.AuthenticateAsync(smtpSettings.UserName, smtpSettings.Password);
                    }

                    await client.SendAsync(message);
                    client.Disconnect(true);
                    audit.StatusId = EmailAuditStatus.Success;
                    return Result.Ok();
                }
            }
            catch (Exception ex)
            {
                Log.Information("SMTPSetting Error: {error}", ex.Message);
                _logger.LogError(ex, ex.Message);
                audit.StatusId = EmailAuditStatus.Failed;
                return Result.Fail();
            }
            finally
            {
                await _db.EmailAudits.AddAsync(audit);
                _db.SaveChanges();
            }
        }

        public async Task<Result> SendWithAttachments(EmailObject emailObject)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(emailObject.FromEmailDisplayName, emailObject.FromEmail));

            string[] toEmails = emailObject.To.Split(";");

            foreach (var item in toEmails)
            {
                message.To.Add(new MailboxAddress(item));
            }

            if (!string.IsNullOrEmpty(emailObject.Cc))
            {
                string[] cCEmails = emailObject.Cc.Split(";");

                foreach (var itemcc in cCEmails)
                {
                    message.Cc.Add(MailboxAddress.Parse(itemcc));
                }
            }
            if (!string.IsNullOrEmpty(emailObject.Bcc))
            {
                string[] bcCEmails = emailObject.Bcc.Split(";");

                foreach (var itembcc in bcCEmails)
                {
                    message.Bcc.Add(MailboxAddress.Parse(itembcc));
                }
            }

            message.Subject = emailObject.Subject;

            var bodyBuilder = new BodyBuilder();
            bodyBuilder.HtmlBody = emailObject.Body; // currently only support html body

            if (emailObject.AttachmentFilePaths != null)
            {
                if (emailObject.AttachmentFilePaths.Length > 0)
                {
                    foreach (string attachmentPath in emailObject.AttachmentFilePaths)
                    {
                        bodyBuilder.Attachments.Add(attachmentPath);
                    }
                }
            }

            message.Body = bodyBuilder.ToMessageBody();

            var smtpSettings = _configuration.GetSection("SmtpSettings").Get<SmtpSettings>();

            try
            {
                using (var client = new SmtpClient())
                {
                    await client.ConnectAsync(smtpSettings.Host, smtpSettings.Port, smtpSettings.UseSsl);

                    if (smtpSettings.UseAuthentication)
                    {
                        await client.AuthenticateAsync(smtpSettings.UserName, smtpSettings.Password);
                    }

                    await client.SendAsync(message);
                    client.Disconnect(true);
                    return Result.Ok();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);

                return Result.Fail();
            }
        }


    }
}