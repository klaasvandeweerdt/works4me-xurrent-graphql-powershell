using System;
using System.Management.Automation;

namespace Works4me.Xurrent.GraphQL.PowerShell.Commands
{
    /// <summary>
    /// Creates a new <see cref="TranslationProvenanceQuery"/> object for building Xurrent <see cref="TranslationProvenance"/> queries.<br/>
    /// This cmdlet is used to define related objects to include when querying <see cref="TranslationProvenance"/> data through the Xurrent GraphQL API.<br/>
    /// </summary>
    [Cmdlet(VerbsCommon.New, "XurrentTranslationProvenanceQuery")]
    [OutputType(typeof(TranslationProvenanceQuery))]
    public class NewXurrentTranslationProvenanceQuery : XurrentCmdletBase
    {
        /// <summary>
        /// Specifies the <see cref="TranslationProvenance"/> fields to include in the query result.<br/>
        /// This parameter is mandatory and determines which <see cref="TranslationProvenance"/> data is returned from the Xurrent GraphQL API.<br/>
        /// </summary>
        [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public TranslationProvenanceField[] Properties { get; set; } = Array.Empty<TranslationProvenanceField>();

        /// <summary>
        /// Executes the cmdlet processing logic.<br/>
        /// Builds a <see cref="TranslationProvenanceQuery"/> based on the provided parameters and writes the configured query object to the pipeline.<br/>
        /// </summary>
        protected override void OnProcessRecord()
        {
            TranslationProvenanceQuery query = new();

            query.Select(Properties);
            WriteObject(query);
        }
    }
}
