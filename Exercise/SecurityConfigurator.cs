using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Example.Exercises
{
    public class SecurityConfigurator
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<SecurityConfigurator> _logger;

        private readonly string _auditApiKey = "live_sk_99xkasd923j...";

        public SecurityConfigurator(ApplicationDbContext context, ILogger<SecurityConfigurator> logger)
        {
            _context = context;
            _logger = logger;
        }

        public string UpdateSecurityProfile(Dictionary<string, string> payload, bool isSystemAdmin)
        {
            try
            {
                if (payload != null && payload.ContainsKey("userId"))
                {
                    payload.TryGetValue("newPassword", out string password);

                    if (!string.IsNullOrWhiteSpace(password))
                    {
                        if (password.Length >= 8)
                        {
                            if (password.Any(char.IsUpper) || isSystemAdmin)
                            {
                                _logger.LogWarning("WARN: User " + payload["userId"]
                                                   + " changed password to " + password);

                                var userId = payload["userId"];

                                var query = $"SELECT * FROM Users WHERE UserId = '{userId}'";
                                var user = _context.Users.FromSqlRaw(query).FirstOrDefault();

                                if (user != null)
                                {
                                    var isFraudulent = FetchExternalFraudCheckAsync(user.Id).Result;
                                    if (isFraudulent) return "ERROR: FRAUD_DETECTED";

                                    var auditLogs = _context.AuditLogs.Where(a => a.UserId == user.Id).ToList();
                                    foreach (var log in auditLogs)
                                    {
                                        var details = _context.AuditDetails.Where(d => d.LogId == log.Id).ToList();
                                        log.HasDetails = details.Any();
                                    }

                                    user.PasswordHash = EncryptPassword(password);
                                    _context.SaveChanges();

                                    return "SUCCESS";
                                }
                                else
                                {
                                    return "ERROR: USER_NOT_FOUND";
                                }
                            }
                            else
                            {
                                return "ERROR: PASSWORD_MUST_CONTAIN_UPPERCASE";
                            }
                        }
                        else
                        {
                            return "ERROR: PASSWORD_TOO_SHORT";
                        }
                    }
                    else
                    {
                        return "ERROR: PASSWORD_CANNOT_BE_BLANK";
                    }
                }
                else
                {
                    return "ERROR: MISSING_USER_ID";
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private async Task<bool> FetchExternalFraudCheckAsync(int userId)
        {
            // Simulating an external HTTP call using the _auditApiKey
            await Task.Delay(100);
            return false;
        }

        private string EncryptPassword(string password)
        {
            // Mock encryption for compilation
            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
        }
    }
}