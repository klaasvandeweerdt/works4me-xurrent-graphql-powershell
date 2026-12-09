using System;
using System.Management.Automation;

namespace Works4me.Xurrent.GraphQL.PowerShell.Commands
{
    /// <summary>
    /// Creates a new <see cref="ConfigurationItemNetworkInterfaceLinkQuery"/> object for building Xurrent <see cref="ConfigurationItemNetworkInterfaceLink"/> queries.<br/>
    /// This cmdlet is used to define related objects to include when querying <see cref="ConfigurationItemNetworkInterfaceLink"/> data through the Xurrent GraphQL API.<br/>
    /// </summary>
    [Cmdlet(VerbsCommon.New, "XurrentConfigurationItemNetworkInterfaceLinkQuery")]
    [OutputType(typeof(ConfigurationItemNetworkInterfaceLinkQuery))]
    public class NewXurrentConfigurationItemNetworkInterfaceLinkQuery : XurrentCmdletBase
    {
        /// <summary>
        /// Specifies the <see cref="ConfigurationItemNetworkInterfaceLink"/> fields to include in the query result.<br/>
        /// This parameter is mandatory and determines which <see cref="ConfigurationItemNetworkInterfaceLink"/> data is returned from the Xurrent GraphQL API.<br/>
        /// </summary>
        [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public ConfigurationItemNetworkInterfaceLinkField[] Properties { get; set; } = Array.Empty<ConfigurationItemNetworkInterfaceLinkField>();

        /// <summary>
        /// Sets the maximum number of <see cref="ConfigurationItemNetworkInterfaceLink"/> items returned per request in the <see cref="ConfigurationItemNetworkInterfaceLinkQuery"/>.<br/>
        /// Valid range: 1–100; values outside this range are rejected.<br/>
        /// </summary>
        [Parameter(Mandatory = false, Position = 1, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        [ValidateRange(1, 100)]
        public int? ItemsPerRequest { get; set; }

        /// <summary>
        /// Includes a nested <see cref="ConfigurationItemQuery"/> in the <see cref="ConfigurationItemNetworkInterfaceLinkQuery"/>, allowing related <see cref="ConfigurationItem"/> data to be retrieved as part of the query.
        /// </summary>
        [Parameter(Mandatory = false, Position = 2, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public ConfigurationItemQuery? Ci { get; set; }

        /// <summary>
        /// Includes a nested <see cref="ConfigurationItemNetworkInterfaceQuery"/> in the <see cref="ConfigurationItemNetworkInterfaceLinkQuery"/>, allowing related <see cref="ConfigurationItemNetworkInterface"/> data to be retrieved as part of the query.
        /// </summary>
        [Parameter(Mandatory = false, Position = 3, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public ConfigurationItemNetworkInterfaceQuery? LocalInterface { get; set; }

        /// <summary>
        /// Includes a nested <see cref="ConfigurationItemNetworkInterfaceQuery"/> in the <see cref="ConfigurationItemNetworkInterfaceLinkQuery"/>, allowing related <see cref="ConfigurationItemNetworkInterface"/> data to be retrieved as part of the query.
        /// </summary>
        [Parameter(Mandatory = false, Position = 4, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public ConfigurationItemNetworkInterfaceQuery? RemoteInterface { get; set; }

        /// <summary>
        /// Executes the cmdlet processing logic.<br/>
        /// Builds a <see cref="ConfigurationItemNetworkInterfaceLinkQuery"/> based on the provided parameters and writes the configured query object to the pipeline.<br/>
        /// </summary>
        protected override void OnProcessRecord()
        {
            ConfigurationItemNetworkInterfaceLinkQuery query = new();

            if (ItemsPerRequest is not null && MyInvocation.BoundParameters.ContainsKey(nameof(ItemsPerRequest)))
                query.ItemsPerRequest(ItemsPerRequest.Value);

            if (Ci is not null && MyInvocation.BoundParameters.ContainsKey(nameof(Ci)))
                query.SelectCi(Ci);

            if (LocalInterface is not null && MyInvocation.BoundParameters.ContainsKey(nameof(LocalInterface)))
                query.SelectLocalInterface(LocalInterface);

            if (RemoteInterface is not null && MyInvocation.BoundParameters.ContainsKey(nameof(RemoteInterface)))
                query.SelectRemoteInterface(RemoteInterface);

            query.Select(Properties);
            WriteObject(query);
        }
    }
}
