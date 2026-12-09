using System;
using System.Management.Automation;

namespace Works4me.Xurrent.GraphQL.PowerShell.Commands
{
    /// <summary>
    /// Creates a new <see cref="GoldenSetItemQuery"/> object for building Xurrent <see cref="GoldenSetItem"/> queries.<br/>
    /// This cmdlet is used to define related objects to include when querying <see cref="GoldenSetItem"/> data through the Xurrent GraphQL API.<br/>
    /// </summary>
    [Cmdlet(VerbsCommon.New, "XurrentGoldenSetItemQuery")]
    [OutputType(typeof(GoldenSetItemQuery))]
    public class NewXurrentGoldenSetItemQuery : XurrentCmdletBase
    {
        /// <summary>
        /// Specifies the <see cref="GoldenSetItem"/> fields to include in the query result.<br/>
        /// This parameter is mandatory and determines which <see cref="GoldenSetItem"/> data is returned from the Xurrent GraphQL API.<br/>
        /// </summary>
        [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public GoldenSetItemField[] Properties { get; set; } = Array.Empty<GoldenSetItemField>();

        /// <summary>
        /// Sets the maximum number of <see cref="GoldenSetItem"/> items returned per request in the <see cref="GoldenSetItemQuery"/>.<br/>
        /// Valid range: 1–100; values outside this range are rejected.<br/>
        /// </summary>
        [Parameter(Mandatory = false, Position = 1, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        [ValidateRange(1, 100)]
        public int? ItemsPerRequest { get; set; }

        /// <summary>
        /// Includes a nested <see cref="AccountQuery"/> in the <see cref="GoldenSetItemQuery"/>, allowing related <see cref="Account"/> data to be retrieved as part of the query.
        /// </summary>
        [Parameter(Mandatory = false, Position = 2, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public AccountQuery? Account { get; set; }

        /// <summary>
        /// Includes a nested <see cref="KnowledgeArticleQuery"/> in the <see cref="GoldenSetItemQuery"/>, allowing related ExpectedHit data, cast to <see cref="KnowledgeArticle"/>, to be retrieved as part of the query.
        /// </summary>
        [Parameter(Mandatory = false, Position = 3, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public KnowledgeArticleQuery? ExpectedHitAsKnowledgeArticle { get; set; }

        /// <summary>
        /// Includes a nested <see cref="RequestTemplateQuery"/> in the <see cref="GoldenSetItemQuery"/>, allowing related ExpectedHit data, cast to <see cref="RequestTemplate"/>, to be retrieved as part of the query.
        /// </summary>
        [Parameter(Mandatory = false, Position = 3, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public RequestTemplateQuery? ExpectedHitAsRequestTemplate { get; set; }

        /// <summary>
        /// Includes a nested <see cref="PersonQuery"/> in the <see cref="GoldenSetItemQuery"/>, allowing related <see cref="Person"/> data to be retrieved as part of the query.
        /// </summary>
        [Parameter(Mandatory = false, Position = 4, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public PersonQuery? RunAs { get; set; }

        /// <summary>
        /// Includes a nested <see cref="SeraAiStudioQuery"/> in the <see cref="GoldenSetItemQuery"/>, allowing related <see cref="SeraAiStudio"/> data to be retrieved as part of the query.
        /// </summary>
        [Parameter(Mandatory = false, Position = 5, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public SeraAiStudioQuery? SeraAiStudio { get; set; }

        /// <summary>
        /// Includes a nested <see cref="AccountQuery"/> in the <see cref="GoldenSetItemQuery"/>, allowing related <see cref="Account"/> data to be retrieved as part of the query.
        /// </summary>
        [Parameter(Mandatory = false, Position = 6, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public AccountQuery? SupportDomainAccount { get; set; }

        /// <summary>
        /// Executes the cmdlet processing logic.<br/>
        /// Builds a <see cref="GoldenSetItemQuery"/> based on the provided parameters and writes the configured query object to the pipeline.<br/>
        /// </summary>
        protected override void OnProcessRecord()
        {
            GoldenSetItemQuery query = new();

            if (ItemsPerRequest is not null && MyInvocation.BoundParameters.ContainsKey(nameof(ItemsPerRequest)))
                query.ItemsPerRequest(ItemsPerRequest.Value);

            if (Account is not null && MyInvocation.BoundParameters.ContainsKey(nameof(Account)))
                query.SelectAccount(Account);

            if (ExpectedHitAsKnowledgeArticle is not null && MyInvocation.BoundParameters.ContainsKey(nameof(ExpectedHitAsKnowledgeArticle)))
                query.SelectExpectedHit(ExpectedHitAsKnowledgeArticle);

            if (ExpectedHitAsRequestTemplate is not null && MyInvocation.BoundParameters.ContainsKey(nameof(ExpectedHitAsRequestTemplate)))
                query.SelectExpectedHit(ExpectedHitAsRequestTemplate);

            if (RunAs is not null && MyInvocation.BoundParameters.ContainsKey(nameof(RunAs)))
                query.SelectRunAs(RunAs);

            if (SeraAiStudio is not null && MyInvocation.BoundParameters.ContainsKey(nameof(SeraAiStudio)))
                query.SelectSeraAiStudio(SeraAiStudio);

            if (SupportDomainAccount is not null && MyInvocation.BoundParameters.ContainsKey(nameof(SupportDomainAccount)))
                query.SelectSupportDomainAccount(SupportDomainAccount);

            query.Select(Properties);
            WriteObject(query);
        }
    }
}
