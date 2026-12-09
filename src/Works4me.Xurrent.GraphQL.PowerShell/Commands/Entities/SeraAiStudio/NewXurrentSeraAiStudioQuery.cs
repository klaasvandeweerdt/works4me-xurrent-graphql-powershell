using System;
using System.Management.Automation;
using Works4me.Xurrent.GraphQL.PowerShell.Filters;

namespace Works4me.Xurrent.GraphQL.PowerShell.Commands
{
    /// <summary>
    /// Creates a new <see cref="SeraAiStudioQuery"/> object for building Xurrent <see cref="SeraAiStudio"/> queries.<br/>
    /// This cmdlet is used to define related objects to include when querying <see cref="SeraAiStudio"/> data through the Xurrent GraphQL API.<br/>
    /// </summary>
    [Cmdlet(VerbsCommon.New, "XurrentSeraAiStudioQuery")]
    [OutputType(typeof(SeraAiStudioQuery))]
    public class NewXurrentSeraAiStudioQuery : XurrentCmdletBase
    {
        /// <summary>
        /// Specifies the <see cref="SeraAiStudio"/> fields to include in the query result.<br/>
        /// This parameter is mandatory and determines which <see cref="SeraAiStudio"/> data is returned from the Xurrent GraphQL API.<br/>
        /// </summary>
        [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public SeraAiStudioField[] Properties { get; set; } = Array.Empty<SeraAiStudioField>();

        /// <summary>
        /// Includes a nested <see cref="AccountQuery"/> in the <see cref="SeraAiStudioQuery"/>, allowing related <see cref="Account"/> data to be retrieved as part of the query.
        /// </summary>
        [Parameter(Mandatory = false, Position = 1, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public AccountQuery? Account { get; set; }

        /// <summary>
        /// Includes a nested <see cref="AccountQuery"/> in the <see cref="SeraAiStudioQuery"/>, allowing related <see cref="Account"/> data to be retrieved as part of the query.
        /// </summary>
        [Parameter(Mandatory = false, Position = 2, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public AccountQuery? DefaultSupportDomain { get; set; }

        /// <summary>
        /// Includes a nested <see cref="RequestTemplateQuery"/> in the <see cref="SeraAiStudioQuery"/>, allowing related <see cref="RequestTemplate"/> data to be retrieved as part of the query.
        /// </summary>
        [Parameter(Mandatory = false, Position = 3, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public RequestTemplateQuery? FallbackRequestTemplate { get; set; }

        /// <summary>
        /// Includes a nested <see cref="GoldenSetItemQuery"/> in the <see cref="SeraAiStudioQuery"/>, allowing related <see cref="GoldenSetItem"/> data to be retrieved as part of the query.
        /// </summary>
        [Parameter(Mandatory = false, Position = 4, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public GoldenSetItemQuery? GoldenSetItems { get; set; }

        /// <summary>
        /// Includes a nested <see cref="SeraAiStudioProposedChangeQuery"/> in the <see cref="SeraAiStudioQuery"/>, allowing related <see cref="SeraAiStudioProposedChange"/> data to be retrieved as part of the query.
        /// </summary>
        [Parameter(Mandatory = false, Position = 5, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public SeraAiStudioProposedChangeQuery? ProposedChanges { get; set; }

        /// <summary>
        /// Includes a nested <see cref="PersonQuery"/> in the <see cref="SeraAiStudioQuery"/>, allowing related <see cref="Person"/> data to be retrieved as part of the query.
        /// </summary>
        [Parameter(Mandatory = false, Position = 6, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public PersonQuery? RunAs { get; set; }

        /// <summary>
        /// Executes the cmdlet processing logic.<br/>
        /// Builds a <see cref="SeraAiStudioQuery"/> based on the provided parameters and writes the configured query object to the pipeline.<br/>
        /// </summary>
        protected override void OnProcessRecord()
        {
            SeraAiStudioQuery query = new();

            if (Account is not null && MyInvocation.BoundParameters.ContainsKey(nameof(Account)))
                query.SelectAccount(Account);

            if (DefaultSupportDomain is not null && MyInvocation.BoundParameters.ContainsKey(nameof(DefaultSupportDomain)))
                query.SelectDefaultSupportDomain(DefaultSupportDomain);

            if (FallbackRequestTemplate is not null && MyInvocation.BoundParameters.ContainsKey(nameof(FallbackRequestTemplate)))
                query.SelectFallbackRequestTemplate(FallbackRequestTemplate);

            if (GoldenSetItems is not null && MyInvocation.BoundParameters.ContainsKey(nameof(GoldenSetItems)))
                query.SelectGoldenSetItems(GoldenSetItems);

            if (ProposedChanges is not null && MyInvocation.BoundParameters.ContainsKey(nameof(ProposedChanges)))
                query.SelectProposedChanges(ProposedChanges);

            if (RunAs is not null && MyInvocation.BoundParameters.ContainsKey(nameof(RunAs)))
                query.SelectRunAs(RunAs);

            query.Select(Properties);
            WriteObject(query);
        }
    }
}
