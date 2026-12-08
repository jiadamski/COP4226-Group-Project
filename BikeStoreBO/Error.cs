using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
using System.Diagnostics;
using BikeStoreDO;

namespace BikeStore.Classes
{
    public static class ErrorLogRepository
    {
        // Logging must never hide the original application error.
        public static bool LogException(Exception exception, string operation)
        {
            if (exception == null) return false;
            try
            {
                string userName = User.LoggedUser?.Username ?? Environment.UserName;
                var cause = exception.GetBaseException();
                int number = cause.HResult;
                int? severity = null;
                int? state = null;
                int? line = null;
                string procedure = operation;
                SqlException sql = null;
                for (Exception current = exception; current != null; current = current.InnerException)
                {
                    sql = current as SqlException;
                    if (sql != null) break;
                }
                if (sql != null)
                {
                    number = sql.Number;
                    severity = sql.Class;
                    state = sql.State;
                    line = sql.LineNumber > 0 ? (int?)sql.LineNumber : null;
                    if (!string.IsNullOrWhiteSpace(sql.Procedure))
                        procedure = sql.Procedure;
                }
                else
                {
                    int sourceLine = new StackTrace(cause, true).GetFrame(0)?.GetFileLineNumber() ?? 0;
                    if (sourceLine > 0) line = sourceLine;
                }
                // Avoid persisting raw messages that may contain sensitive data.
                string message = exception.GetType().FullName + ": " +
                    cause.GetType().FullName + " (Error " + number + ")";
                ErrorDO.AddError(Limit(userName, 128), number,
                    Limit(procedure, 126), Limit(message, 4000), severity, state, line);
                return true;
            }
            catch (Exception loggingError)
            {
                try
                {
                    string folder = System.IO.Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                        "BikeStore");
                    System.IO.Directory.CreateDirectory(folder);
                    System.IO.File.AppendAllText(System.IO.Path.Combine(folder, "ErrorFallback.log"),
                        DateTime.Now.ToString("o") + " | " + operation + " | " +
                        exception.GetType().FullName + " | Database logging failed: " +
                        loggingError.GetType().FullName + Environment.NewLine);
                }
                catch { /* Preserve the original error even if fallback logging fails. */ }
                return false;
            }
        }

        private static string Limit(string value, int length)
        {
            value = value ?? "Unknown";
            return value.Length <= length ? value : value.Substring(0, length);
        }

        public static List<ErrorLogInfo> GetErrorLogs(
            DateTime? startTime = null,
            DateTime? endTime = null)
        {
            if (startTime.HasValue &&
                endTime.HasValue &&
                startTime.Value > endTime.Value)
            {
                throw new ArgumentException(
                    "Start date/time cannot be later than end date/time.");
            }

            return ErrorDO.GetErrorLogs(startTime, endTime).Select(log => new ErrorLogInfo
            {
                ErrorLogID = log.ErrorLogID,
                ErrorTime = log.ErrorTime,
                UserName = log.UserName,
                ErrorNumber = log.ErrorNumber,
                ErrorSeverity = log.ErrorSeverity,
                ErrorState = log.ErrorState,
                ErrorProcedure = log.ErrorProcedure,
                ErrorLine = log.ErrorLine,
                ErrorMessage = log.ErrorMessage
            }).ToList();
        }
    }
    public class ErrorLogInfo
    {
        public int ErrorLogID { get; set; }
        public DateTime ErrorTime { get; set; }
        public string UserName { get; set; }
        public int ErrorNumber { get; set; }
        public int? ErrorSeverity { get; set; }
        public int? ErrorState { get; set; }
        public string ErrorProcedure { get; set; }
        public int? ErrorLine { get; set; }
        public string ErrorMessage { get; set; }
    }
}