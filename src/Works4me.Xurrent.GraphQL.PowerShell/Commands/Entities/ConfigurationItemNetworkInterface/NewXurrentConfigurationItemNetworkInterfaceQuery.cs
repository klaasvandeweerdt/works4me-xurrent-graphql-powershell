using System;
using System.Management.Automation;

namespace Works4me.Xurrent.GraphQL.PowerShell.Commands
{
    /// <summary>
    /// Creates a new <see cref="ConfigurationItemNetworkInterfaceQuery"/> object for building Xurrent <see cref="ConfigurationItemNetworkInterface"/> queries.<br/>
    /// This cmdlet is used to define related objects to include when querying <see cref="ConfigurationItemNetworkInterface"/> data through the Xurrent GraphQL API.<br/>
    /// </summary>
    [Cmdlet(VerbsCommon.New, "XurrentConfigurationItemNetworkInterfaceQuery")]
    [OutputType(typeof(ConfigurationItemNetworkInterfaceQuery))]
    public class NewXurrentConfigurationItemNetworkInterfaceQuery : XurrentCmdletBase
    {
        /// <summary>
        /// Specifies the <see cref="ConfigurationItemNetworkInterface"/> fields to include in the query result.<br/>
        /// This parameter is mandatory and determines which <see cref="ConfigurationItemNetworkInterface"/> data is returned from the Xurrent GraphQL API.<br/>
        /// </summary>
        [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public ConfigurationItemNetworkInterfaceField[] Properties { get; set; } = Array.Empty<ConfigurationItemNetworkInterfaceField>();

        /// <summary>
        /// Sets the maximum number of <see cref="ConfigurationItemNetworkInterface"/> items returned per request in the <see cref="ConfigurationItemNetworkInterfaceQuery"/>.<br/>
        /// Valid range: 1–100; values outside this range are rejected.<br/>
        /// </summary>
        [Parameter(Mandatory = false, Position = 1, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        [ValidateRange(1, 100)]
        public int? ItemsPerRequest { get; set; }

        /// <summary>
        /// Includes a nested <see cref="ConfigurationItemQuery"/> in the <see cref="ConfigurationItemNetworkInterfaceQuery"/>, allowing related <see cref="ConfigurationItem"/> data to be retrieved as part of the query.
        /// </summary>
        [Parameter(Mandatory = false, Position = 2, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public ConfigurationItemQuery? Ci { get; set; }

        /// <summary>
        /// Includes a nested <see cref="ConfigurationItemNetworkInterfaceLinkQuery"/> in the <see cref="ConfigurationItemNetworkInterfaceQuery"/>, allowing related <see cref="ConfigurationItemNetworkInterfaceLink"/> data to be retrieved as part of the query.
        /// </summary>
        [Parameter(Mandatory = false, Position = 3, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public ConfigurationItemNetworkInterfaceLinkQuery? InboundLinks { get; set; }

        /// <summary>
        /// Includes a nested <see cref="ConfigurationItemNetworkInterfaceCategoryQuery"/> in the <see cref="ConfigurationItemNetworkInterfaceQuery"/>, allowing related <see cref="ConfigurationItemNetworkInterfaceCategory"/> data to be retrieved as part of the query.
        /// </summary>
        [Parameter(Mandatory = false, Position = 4, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public ConfigurationItemNetworkInterfaceCategoryQuery? InterfaceCategory { get; set; }

        /// <summary>
        /// Includes a nested <see cref="ConfigurationItemNetworkInterfaceLinkQuery"/> in the <see cref="ConfigurationItemNetworkInterfaceQuery"/>, allowing related <see cref="ConfigurationItemNetworkInterfaceLink"/> data to be retrieved as part of the query.
        /// </summary>
        [Parameter(Mandatory = false, Position = 5, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public ConfigurationItemNetworkInterfaceLinkQuery? OutboundLinks { get; set; }

        /// <summary>
        /// Executes the cmdlet processing logic.<br/>
        /// Builds a <see cref="ConfigurationItemNetworkInterfaceQuery"/> based on the provided parameters and writes the configured query object to the pipeline.<br/>
        /// </summary>
        protected override void OnProcessRecord()
        {
            ConfigurationItemNetworkInterfaceQuery query = new();

            if (ItemsPerRequest is not null && MyInvocation.BoundParameters.ContainsKey(nameof(ItemsPerRequest)))
                query.ItemsPerRequest(ItemsPerRequest.Value);

            if (Ci is not null && MyInvocation.BoundParameters.ContainsKey(nameof(Ci)))
                query.SelectCi(Ci);

            if (InboundLinks is not null && MyInvocation.BoundParameters.ContainsKey(nameof(InboundLinks)))
                query.SelectInboundLinks(InboundLinks);

            if (InterfaceCategory is not null && MyInvocation.BoundParameters.ContainsKey(nameof(InterfaceCategory)))
                query.SelectInterfaceCategory(InterfaceCategory);

            if (OutboundLinks is not null && MyInvocation.BoundParameters.ContainsKey(nameof(OutboundLinks)))
                query.SelectOutboundLinks(OutboundLinks);

            query.Select(Properties);
            WriteObject(query);
        }
    }
}
