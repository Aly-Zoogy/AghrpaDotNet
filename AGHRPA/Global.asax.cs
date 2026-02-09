using System;
using System.IO;
using DevExpress.XtraReports.Web.WebDocumentViewer;

namespace AGHRPA
{
    public class Global : System.Web.HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            try
            {
                // مسار الكاش
                string cachePath = Server.MapPath("~/App_Data/ReportCache");

                // لو الفولدر مش موجود نعمله
                if (!Directory.Exists(cachePath))
                {
                    Directory.CreateDirectory(cachePath);
                    WriteLog("تم إنشاء فولدر الكاش: " + cachePath);
                }

                // إعداد تنظيف الكاش كل فترة
                var dueTime = TimeSpan.FromSeconds(30);
                var period = TimeSpan.FromMinutes(1);
                var reportTimeToLive = TimeSpan.FromSeconds(120);
                var documentTimeToLive = TimeSpan.FromMinutes(1);
                DefaultWebDocumentViewerContainer.RegisterSingleton<CacheCleanerSettings>(
                    new CacheCleanerSettings(dueTime, period, reportTimeToLive, documentTimeToLive)
                );

                // تهيئة مكونات DevExpress
                DevExpress.XtraReports.Web.ASPxWebDocumentViewer.StaticInitialize();
                DevExpress.XtraReports.Web.ASPxReportDesigner.StaticInitialize();

                WriteLog("تم بدء التطبيق وتفعيل تنظيف الكاش بنجاح.");
            }
            catch (Exception ex)
            {
                WriteLog("خطأ في Application_Start: " + ex.Message);
            }
        }

        private void WriteLog(string message)
        {
            try
            {
                string logPath = Server.MapPath("~/App_Data/CacheLog.txt");
                File.AppendAllText(logPath, DateTime.Now + " - " + message + Environment.NewLine);
            }
            catch
            {
                // لو حتى اللوج نفسه فشل، نتجاهل عشان ما يوقفش السيرفر
            }
        }
    }
}
