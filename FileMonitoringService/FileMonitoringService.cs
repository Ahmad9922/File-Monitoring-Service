using System;
using Dotools;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Configuration;
using System.Threading;

namespace FileMonitoringService
{
    public partial class FileMonitoringService : ServiceBase
    {
        #region Properties

        private FileSystemWatcher _watcher {  get; set; }

        private string SourceFolder { get; set; }
        private string DestinationFolder { get; set; }
        private string LogFolder { get; set; }
        private string LogFileName { get; set; }

        #endregion


        #region Initializing Methods

        private void InitializeFodlersAndFilesPaths()
        {
            SourceFolder = ConfigurationManager.AppSettings["SourceFolder"];
            DestinationFolder = ConfigurationManager.AppSettings["DestinationFolder"];
            LogFolder = ConfigurationManager.AppSettings["LogFolder"];
            LogFileName = ConfigurationManager.AppSettings["LogFileName"];

            if (string.IsNullOrEmpty(SourceFolder))
            {
                SourceFolder = @"C:\FileMonitoring\Source";
                LogEvent("SourceFolder is missing in App.config. Using default: " + SourceFolder);
            }

            if (string.IsNullOrEmpty(DestinationFolder))
            {
                DestinationFolder = @"C:\FileMonitoring\Destination";
                LogEvent("DestinationFolder is missing in App.config. Using default: " + DestinationFolder);
            }

            if (string.IsNullOrEmpty(LogFolder))
            {
                LogFolder = @"C:\FileMonitoring\Logs";
                LogEvent("LogFolder is missing in App.config. Using default: " + LogFolder);
            }

            try
            {
                Directory.CreateDirectory(SourceFolder);

                Directory.CreateDirectory(DestinationFolder);

                Directory.CreateDirectory(LogFolder);
            }
            catch (Exception ex)
            {
                clsEventLogger.WriteEntryInApplicationLog(ex.Message, EventLogEntryType.Error);
                LogEvent($"Folder creation verification failed. - Exception: {ex.Message}");
            }
        }

        private void InitializeFileSystemWatcher()
        {
            _watcher = new FileSystemWatcher();
            _watcher.Path = SourceFolder;
            _watcher.Created += _watcher_Created;
            _watcher.Filter = "*.*";
            _watcher.IncludeSubdirectories = false;
        }
       
        #endregion


        public FileMonitoringService()
        {
            InitializeComponent();
            InitializeFodlersAndFilesPaths();
            InitializeFileSystemWatcher();
        }

        private void LogEvent(string Message)
        {
            string LogMesssage = $"[{DateTime.Now}] {Message}\n";

            string LogFilePath = Path.Combine(LogFolder, LogFileName);

            clsFileExplorer.Append(LogFilePath, LogMesssage);

            if (Environment.UserInteractive)
            {
                Console.WriteLine(LogMesssage);
            }
        }

        #region Events

        private void _watcher_Created(object sender, FileSystemEventArgs e)
        {
            try
            {
                string PathOfTheDetectedFile = e.FullPath;
                string DestinationFileName = $"{Guid.NewGuid().ToString()}{Path.GetExtension(e.Name)}";
                string DestinationFilePath = Path.Combine(DestinationFolder, DestinationFileName);

                LogEvent($"File detected: {PathOfTheDetectedFile}");

                File.Move(PathOfTheDetectedFile, DestinationFilePath);

                LogEvent($"File moved: {PathOfTheDetectedFile} -> {DestinationFilePath}");
            }
            catch (Exception ex) 
            {
                clsEventLogger.WriteEntryInApplicationLog(ex.Message, EventLogEntryType.Error);
                LogEvent($"Error processing file: {e.FullPath}. Exception: {ex.Message}");
            }
        }

        protected override void OnStart(string[] args)
        {
            LogEvent("Service Started.");

            _watcher.EnableRaisingEvents = true;

            LogEvent("File monitoring started on folder: " + SourceFolder);

        }

        protected override void OnStop()
        {
            _watcher.EnableRaisingEvents = false;
            _watcher.Dispose();

            LogEvent("Service Stopped.");
        }

        protected override void OnContinue()
        {
            _watcher.EnableRaisingEvents = true;

            LogEvent("Service resumed.");
        }

        protected override void OnPause()
        {
            _watcher.EnableRaisingEvents = false;

            LogEvent("Service paused.");
        }

        #endregion

        public void StartInConsole()
        {
            OnStart(null);

            // Paste here the method you want to debug
        }
    }
}
