using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BikeStore.Classes
{
    public static class ErrorLogRepository
    {
        public static List<global::BikeStore.ErrorLog> GetErrorLogs(
            DateTime? startTime = null, DateTime? endTime = null)
        {
            using (var db = new BikeStoreEntities())
            {
                IQueryable<global::BikeStore.ErrorLog> query =
                    db.ErrorLogs.AsNoTracking();

                if (startTime.HasValue)
                    query = query.Where(log => log.ErrorTime >= startTime.Value);

                if (endTime.HasValue)
                    query = query.Where(log => log.ErrorTime <= endTime.Value);

                return query.OrderByDescending(log => log.ErrorTime).ToList();
            }
        }
    }
}
