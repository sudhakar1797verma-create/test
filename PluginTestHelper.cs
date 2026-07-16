using Microsoft.Xrm.Sdk;
using System; 
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PluginTestHelper
{
    public class ServiceProvider : IServiceProvider
    {
        private PluginExecutionContext _pluginExecutionContext;
        private Tracer _tracer;
        private OrganizationServiceFactory _organizationServiceFactory;

        public ServiceProvider(PluginExecutionContext pluginExecutionContext, Tracer tracer, OrganizationServiceFactory organizationServiceFactory)
        {
            _pluginExecutionContext = pluginExecutionContext;
            _tracer = tracer;
            _organizationServiceFactory = organizationServiceFactory;
        }
        public object GetService(Type serviceType)
        {
            if (serviceType == typeof(IPluginExecutionContext))
            {
                return _pluginExecutionContext;
            }
            if (serviceType == typeof(ITracingService))
            {
                return _tracer;
            }
            if (serviceType == typeof(ITracingService))
            {
                return new Tracer();
            }
            if (serviceType == typeof(IOrganizationServiceFactory))
            {
                return _organizationServiceFactory;
            }
            return null;
        }

    }
    public class Tracer : ITracingService
    {
        public void Trace(string format, params object[] args)
        {
            try
            {
                Console.WriteLine(format, args);

            }
            catch (Exception ex)
            {

                Console.WriteLine("Unable to Log");
            }
        }
    }
    public class PluginExecutionContext : IPluginExecutionContext
    {

        public int Stage { get; set; }

        public IPluginExecutionContext ParentContext { get; set; }

        public int Mode { get; set; }

        public int IsolationMode { get; set; }

        public int Depth { get; set; }

        public string MessageName { get; set; }

        public string PrimaryEntityName { get; set; }

        public Guid? RequestId { get; set; }

        public string SecondaryEntityName { get; set; }

        public ParameterCollection InputParameters { get; set; }

        public ParameterCollection OutputParameters { get; set; }

        public ParameterCollection SharedVariables { get; set; }

        public Guid UserId { get; set; }

        public Guid InitiatingUserId { get; set; }

        public Guid BusinessUnitId { get; set; }

        public Guid OrganizationId { get; set; }

        public string OrganizationName { get; set; }

        public Guid PrimaryEntityId { get; set; }

        public EntityImageCollection PreEntityImages { get; set; }

        public EntityImageCollection PostEntityImages { get; set; }

        public EntityReference OwningExtension { get; set; }

        public Guid CorrelationId { get; set; }

        public bool IsExecutingOffline { get; set; }

        public bool IsOfflinePlayback { get; set; }

        public bool IsInTransaction { get; set; }

        public Guid OperationId { get; set; }

        public DateTime OperationCreatedOn { get; set; }
    }
    public class OrganizationServiceFactory : IOrganizationServiceFactory
    {
        private IOrganizationService _organizationService;

        public OrganizationServiceFactory(IOrganizationService organizationService)
        {
            _organizationService = organizationService;
        }
        public IOrganizationService CreateOrganizationService(Guid? userId)
        {
            return _organizationService;
        }

    } 
    public enum Stage
    {
        PreValidation = 10,
        PreOperation = 20,
        MainOperation = 30,
        PostOperation = 40
    }

}
