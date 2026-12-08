using System;
using System.Collections.Generic;
using System.Linq;
using BikeStore;

namespace BikeStoreDO
{
    public static class ErrorDO
    {
        public static void AddError(string userName, int errorNumber,
            string operation, string message, int? severity = null,
            int? state = null, int? line = null)
        {
            using (var db = new BikeStoreEntities())
            {
                db.ErrorLogs.Add(new ErrorLog
                {
                    ErrorTime = DateTime.Now,
                    UserName = userName,
                    ErrorNumber = errorNumber,
                    ErrorSeverity = severity,
                    ErrorState = state,
                    ErrorLine = line,
                    ErrorProcedure = operation,
                    ErrorMessage = message
                });
                db.SaveChanges();
            }
        }

        public static List<ErrorLog> GetErrorLogs(
            DateTime? startTime = null,
            DateTime? endTime = null)
        {
            using (BikeStoreEntities db = new BikeStoreEntities())
            {
                IQueryable<ErrorLog> query =
                    db.ErrorLogs.AsNoTracking();

                if (startTime.HasValue)
                {
                    query = query.Where(log =>
                        log.ErrorTime >= startTime.Value);
                }

                if (endTime.HasValue)
                {
                    query = query.Where(log =>
                        log.ErrorTime <= endTime.Value);
                }

                return query
                    .OrderByDescending(log => log.ErrorTime)
                    .ToList();
            }
        }
    }
}