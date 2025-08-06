using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration.Install;
using System.Linq;
using System.ServiceProcess;
using System.Threading.Tasks;

namespace FileMonitoringService
{
    [RunInstaller(true)]
    public partial class ProjectInstaller : System.Configuration.Install.Installer
    {
        ServiceProcessInstaller serviceProcessInstaller;
        ServiceInstaller serviceInstaller;

        public ProjectInstaller()
        {
            InitializeComponent();

            serviceProcessInstaller = new ServiceProcessInstaller()
            {
                Account = ServiceAccount.LocalSystem,
                 
            };

            serviceInstaller = new ServiceInstaller()
            {
                ServiceName = "FileMonitoringService",
                DisplayName = "File Monitoring Service",
                Description = "The source folder is monitored for any added files. The service renames the files to a GUID and moves them to the destination folder.",
                StartType = ServiceStartMode.Automatic,
                ServicesDependedOn = new string[] { "RPCSS", "LanmanWorkstation", "EventLog" }
            };

            Installers.Add(serviceProcessInstaller);
            Installers.Add(serviceInstaller);
        }
    }
}
