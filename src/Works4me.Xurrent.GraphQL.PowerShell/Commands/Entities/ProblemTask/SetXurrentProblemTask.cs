using System;
using System.Management.Automation;
using Works4me.Xurrent.GraphQL.Mutations;
using Works4me.Xurrent.GraphQL.PowerShell.Client;

namespace Works4me.Xurrent.GraphQL.PowerShell.Commands
{
    /// <summary>
    /// Updates an existing <see cref="ProblemTask"/> through the Xurrent GraphQL API.<br/>
    /// This cmdlet constructs a <see cref="ProblemTaskUpdateInput"/> from the provided parameters, executes the operation, and returns a <see cref="ProblemTaskUpdatePayload"/> describing the result.<br/>
    /// </summary>
    [Cmdlet(VerbsCommon.Set, "XurrentProblemTask")]
    [OutputType(typeof(ProblemTaskUpdatePayload))]
    public class SetXurrentProblemTask : XurrentCmdletBase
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
        /// The reason why the problem task was completed or canceled. Required when the status is completed or canceled.
        /// </summary>
        [Parameter(Mandatory = false, Position = 2, ValueFromPipelineByPropertyName = true)]
        public string? CloseNote { get; set; }

        /// <summary>
        /// The date and time at which the problem task is expected to be completed.
        /// </summary>
        [Parameter(Mandatory = false, Position = 3, ValueFromPipelineByPropertyName = true)]
        public DateTime? DesiredCompletionAt { get; set; }

        /// <summary>
        /// Used to provide instructions for the person to whom the problem task will be assigned.
        /// </summary>
        [Parameter(Mandatory = false, Position = 4, ValueFromPipelineByPropertyName = true)]
        public string? Instructions { get; set; }

        /// <summary>
        /// The attachments used in the instructions field.
        /// </summary>
        [Parameter(Mandatory = false, Position = 5, ValueFromPipelineByPropertyName = true)]
        public AttachmentInput[]? InstructionsAttachments { get; set; }

        /// <summary>
        /// Identifier of the person to whom the problem task is to be assigned. Required unless the status is assigned.
        /// </summary>
        [Parameter(Mandatory = false, Position = 6, ValueFromPipelineByPropertyName = true)]
        public string? MemberId { get; set; }

        /// <summary>
        /// Used to record progress, findings and other information about the work on the problem task.
        /// </summary>
        [Parameter(Mandatory = false, Position = 7, ValueFromPipelineByPropertyName = true)]
        public string? Note { get; set; }

        /// <summary>
        /// The position of the problem task within the list of tasks of the problem. Writing a position moves the task and renumbers the other tasks.
        /// </summary>
        [Parameter(Mandatory = false, Position = 8, ValueFromPipelineByPropertyName = true)]
        public long? Position { get; set; }

        /// <summary>
        /// Used to indicate how important it is that the problem task is completed. Defaults to medium.
        /// </summary>
        [Parameter(Mandatory = false, Position = 9, ValueFromPipelineByPropertyName = true)]
        public ProblemTaskPriority? Priority { get; set; }

        /// <summary>
        /// Identifier of the problem to which the problem task belongs.
        /// </summary>
        [Parameter(Mandatory = false, Position = 10, ValueFromPipelineByPropertyName = true)]
        public string? ProblemId { get; set; }

        /// <summary>
        /// The reference of the problem task type that indicates the kind of work the problem task covers. Defaults to the account default.
        /// </summary>
        [Parameter(Mandatory = false, Position = 11, ValueFromPipelineByPropertyName = true)]
        public string? ProblemTaskType { get; set; }

        /// <summary>
        /// Identifier of the request to link the problem task to.
        /// </summary>
        [Parameter(Mandatory = false, Position = 12, ValueFromPipelineByPropertyName = true)]
        public string? RequestId { get; set; }

        /// <summary>
        /// Identifier of the risk to link the problem task to. Accepted only for accounts in which risk management is enabled.
        /// </summary>
        [Parameter(Mandatory = false, Position = 13, ValueFromPipelineByPropertyName = true)]
        public string? RiskId { get; set; }

        /// <summary>
        /// The current status of the problem task. Defaults to assigned.
        /// </summary>
        [Parameter(Mandatory = false, Position = 14, ValueFromPipelineByPropertyName = true)]
        public ProblemTaskStatus? Status { get; set; }

        /// <summary>
        /// A short description of the work that the problem task covers.
        /// </summary>
        [Parameter(Mandatory = false, Position = 15, ValueFromPipelineByPropertyName = true)]
        public string? Subject { get; set; }

        /// <summary>
        /// Identifier of the team to which the problem task is to be assigned. Defaults to the team of the problem.
        /// </summary>
        [Parameter(Mandatory = false, Position = 16, ValueFromPipelineByPropertyName = true)]
        public string? TeamId { get; set; }

        /// <summary>
        /// Specifies the <see cref="ProblemTaskQuery"/> that defines which fields of the <see cref="ProblemTaskUpdatePayload"/> are returned by the mutation.<br/>
        /// If omitted, a default selection is used.<br/>
        /// </summary>
        [Parameter(Mandatory = false, Position = 17, ValueFromPipelineByPropertyName = true)]
        public ProblemTaskQuery ResponseQuery { get; set; } = new();

        /// <summary>
        /// Specifies the <see cref="XurrentPowerShellClient"/> instance to use for execution.<br/>
        /// If omitted, the first created client instance or active connection will be used.<br/>
        /// </summary>
        [Parameter(Mandatory = false, Position = 18, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public XurrentPowerShellClient? Client { get; set; }

        /// <summary>
        /// Executes the mutation by constructing a <see cref="ProblemTaskUpdateInput"/> from the bound parameters, submitting it with the provided or default client, and writing the resulting <see cref="ProblemTaskUpdatePayload"/> to the pipeline.<br/>
        /// Throws a terminating error if the request fails.<br/>
        /// </summary>
        protected override void OnProcessRecord()
        {
            ProblemTaskUpdateInput input = new();

            if (MyInvocation.BoundParameters.ContainsKey(nameof(Id)))
                input.Id = Id;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(ClientMutationId)))
                input.ClientMutationId = ClientMutationId;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(CloseNote)))
                input.CloseNote = CloseNote;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(DesiredCompletionAt)))
                input.DesiredCompletionAt = DesiredCompletionAt;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(Instructions)))
                input.Instructions = Instructions;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(InstructionsAttachments)))
                input.InstructionsAttachments = InstructionsAttachments is null ? new() : new(InstructionsAttachments);

            if (MyInvocation.BoundParameters.ContainsKey(nameof(MemberId)))
                input.MemberId = MemberId;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(Note)))
                input.Note = Note;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(Position)))
                input.Position = Position;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(Priority)))
                input.Priority = Priority;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(ProblemId)))
                input.ProblemId = ProblemId;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(ProblemTaskType)))
                input.ProblemTaskType = ProblemTaskType;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(RequestId)))
                input.RequestId = RequestId;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(RiskId)))
                input.RiskId = RiskId;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(Status)))
                input.Status = Status;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(Subject)))
                input.Subject = Subject;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(TeamId)))
                input.TeamId = TeamId;

            try
            {
                XurrentPowerShellClient client = Client ?? XurrentPowerShellClientManager.GetClient();
                ProblemTaskUpdatePayload result = client.Client.MutationAsync(input, ResponseQuery).GetAwaiter().GetResult();
                WriteObject(result, false);
            }
            catch (XurrentException ex)
            {
                ThrowTerminatingError(new ErrorRecord(ex, nameof(SetXurrentProblemTask), ErrorCategory.NotSpecified, this));
            }
            catch (Exception ex)
            {
                ThrowTerminatingError(new ErrorRecord(ex, nameof(SetXurrentProblemTask), ErrorCategory.NotSpecified, this));
            }
        }
    }
}
