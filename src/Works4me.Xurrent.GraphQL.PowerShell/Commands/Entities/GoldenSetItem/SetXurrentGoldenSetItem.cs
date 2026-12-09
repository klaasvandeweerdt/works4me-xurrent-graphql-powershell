using System;
using System.Management.Automation;
using Works4me.Xurrent.GraphQL.Mutations;
using Works4me.Xurrent.GraphQL.PowerShell.Client;

namespace Works4me.Xurrent.GraphQL.PowerShell.Commands
{
    /// <summary>
    /// Updates an existing <see cref="GoldenSetItem"/> through the Xurrent GraphQL API.<br/>
    /// This cmdlet constructs a <see cref="GoldenSetItemUpdateInput"/> from the provided parameters, executes the operation, and returns a <see cref="GoldenSetItemUpdatePayload"/> describing the result.<br/>
    /// </summary>
    [Cmdlet(VerbsCommon.Set, "XurrentGoldenSetItem")]
    [OutputType(typeof(GoldenSetItemUpdatePayload))]
    public class SetXurrentGoldenSetItem : XurrentCmdletBase
    {
        /// <summary>
        /// The node ID of the record to update.
        /// </summary>
        [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNullOrEmpty]
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// A unique identifier for the client performing the mutation.
        /// </summary>
        [Parameter(Mandatory = false, Position = 1, ValueFromPipelineByPropertyName = true)]
        public string? ClientMutationId { get; set; }

        /// <summary>
        /// Global node ID of the Knowledge Article or Request Template the agent is expected to surface. The node ID encodes both the type and the record ID, so no separate expected_hit_type argument is required.
        /// </summary>
        [Parameter(Mandatory = false, Position = 2, ValueFromPipelineByPropertyName = true)]
        public string? ExpectedHitId { get; set; }

        /// <summary>
        /// Free-text search prompt sent to the virtual agent during evaluation.
        /// </summary>
        [Parameter(Mandatory = false, Position = 3, ValueFromPipelineByPropertyName = true)]
        public string? PromptQuery { get; set; }

        /// <summary>
        /// ID of the person whose role and locale the evaluation impersonates.
        /// </summary>
        [Parameter(Mandatory = false, Position = 4, ValueFromPipelineByPropertyName = true)]
        public string? RunAsId { get; set; }

        /// <summary>
        /// ID of the support domain this item tests. Leave empty and a run settles the domain from the run-as person's coverage, as a live conversation does. Only a domain that person is covered by, with Sera AI turned on, is accepted.
        /// </summary>
        [Parameter(Mandatory = false, Position = 5, ValueFromPipelineByPropertyName = true)]
        public string? SupportDomainAccountId { get; set; }

        /// <summary>
        /// Specifies the <see cref="GoldenSetItemQuery"/> that defines which fields of the <see cref="GoldenSetItemUpdatePayload"/> are returned by the mutation.<br/>
        /// If omitted, a default selection is used.<br/>
        /// </summary>
        [Parameter(Mandatory = false, Position = 6, ValueFromPipelineByPropertyName = true)]
        public GoldenSetItemQuery ResponseQuery { get; set; } = new();

        /// <summary>
        /// Specifies the <see cref="XurrentPowerShellClient"/> instance to use for execution.<br/>
        /// If omitted, the first created client instance or active connection will be used.<br/>
        /// </summary>
        [Parameter(Mandatory = false, Position = 7, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public XurrentPowerShellClient? Client { get; set; }

        /// <summary>
        /// Executes the mutation by constructing a <see cref="GoldenSetItemUpdateInput"/> from the bound parameters, submitting it with the provided or default client, and writing the resulting <see cref="GoldenSetItemUpdatePayload"/> to the pipeline.<br/>
        /// Throws a terminating error if the request fails.<br/>
        /// </summary>
        protected override void OnProcessRecord()
        {
            GoldenSetItemUpdateInput input = new();

            if (MyInvocation.BoundParameters.ContainsKey(nameof(Id)))
                input.Id = Id;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(ClientMutationId)))
                input.ClientMutationId = ClientMutationId;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(ExpectedHitId)))
                input.ExpectedHitId = ExpectedHitId;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(PromptQuery)))
                input.PromptQuery = PromptQuery;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(RunAsId)))
                input.RunAsId = RunAsId;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(SupportDomainAccountId)))
                input.SupportDomainAccountId = SupportDomainAccountId;

            try
            {
                XurrentPowerShellClient client = Client ?? XurrentPowerShellClientManager.GetClient();
                GoldenSetItemUpdatePayload result = client.Client.MutationAsync(input, ResponseQuery).GetAwaiter().GetResult();
                WriteObject(result, false);
            }
            catch (XurrentException ex)
            {
                ThrowTerminatingError(new ErrorRecord(ex, nameof(SetXurrentGoldenSetItem), ErrorCategory.NotSpecified, this));
            }
            catch (Exception ex)
            {
                ThrowTerminatingError(new ErrorRecord(ex, nameof(SetXurrentGoldenSetItem), ErrorCategory.NotSpecified, this));
            }
        }
    }
}
