using System;
using System.Management.Automation;

namespace Works4me.Xurrent.GraphQL.PowerShell.Commands
{
    /// <summary>
    /// Creates a new <see cref="SeraAiStudioProposedChangeQuery"/> object for building Xurrent <see cref="SeraAiStudioProposedChange"/> queries.<br/>
    /// This cmdlet is used to define related objects to include when querying <see cref="SeraAiStudioProposedChange"/> data through the Xurrent GraphQL API.<br/>
    /// </summary>
    [Cmdlet(VerbsCommon.New, "XurrentSeraAiStudioProposedChangeQuery")]
    [OutputType(typeof(SeraAiStudioProposedChangeQuery))]
    public class NewXurrentSeraAiStudioProposedChangeQuery : XurrentCmdletBase
    {
        /// <summary>
        /// Specifies the <see cref="SeraAiStudioProposedChange"/> fields to include in the query result.<br/>
        /// This parameter is mandatory and determines which <see cref="SeraAiStudioProposedChange"/> data is returned from the Xurrent GraphQL API.<br/>
        /// </summary>
        [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public SeraAiStudioProposedChangeField[] Properties { get; set; } = Array.Empty<SeraAiStudioProposedChangeField>();

        /// <summary>
        /// Executes the cmdlet processing logic.<br/>
        /// Builds a <see cref="SeraAiStudioProposedChangeQuery"/> based on the provided parameters and writes the configured query object to the pipeline.<br/>
        /// </summary>
        protected override void OnProcessRecord()
        {
            SeraAiStudioProposedChangeQuery query = new();

            query.Select(Properties);
            WriteObject(query);
        }
    }
}
