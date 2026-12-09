using System;
using System.Management.Automation;
using Works4me.Xurrent.GraphQL.PowerShell.Filters;

namespace Works4me.Xurrent.GraphQL.PowerShell.Commands
{
    /// <summary>
    /// Creates a new <see cref="SelfServiceDesignQuery"/> object for building Xurrent <see cref="SelfServiceDesign"/> queries.<br/>
    /// This cmdlet is used to define related objects to include when querying <see cref="SelfServiceDesign"/> data through the Xurrent GraphQL API.<br/>
    /// </summary>
    [Cmdlet(VerbsCommon.New, "XurrentSelfServiceDesignQuery")]
    [OutputType(typeof(SelfServiceDesignQuery))]
    public class NewXurrentSelfServiceDesignQuery : XurrentCmdletBase
    {
        /// <summary>
        /// Specifies the <see cref="SelfServiceDesign"/> fields to include in the query result.<br/>
        /// This parameter is mandatory and determines which <see cref="SelfServiceDesign"/> data is returned from the Xurrent GraphQL API.<br/>
        /// </summary>
        [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public SelfServiceDesignField[] Properties { get; set; } = Array.Empty<SelfServiceDesignField>();

        /// <summary>
        /// Includes a nested <see cref="AccountQuery"/> in the <see cref="SelfServiceDesignQuery"/>, allowing related <see cref="Account"/> data to be retrieved as part of the query.
        /// </summary>
        [Parameter(Mandatory = false, Position = 1, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public AccountQuery? Account { get; set; }

        /// <summary>
        /// Includes a nested <see cref="SelfServiceDesignVersionQuery"/> in the <see cref="SelfServiceDesignQuery"/>, allowing related <see cref="SelfServiceDesignVersion"/> data to be retrieved as part of the query.
        /// </summary>
        [Parameter(Mandatory = false, Position = 2, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public SelfServiceDesignVersionQuery? ActiveVersion { get; set; }

        /// <summary>
        /// Includes a nested <see cref="SelfServiceDesignVersionQuery"/> in the <see cref="SelfServiceDesignQuery"/>, allowing related <see cref="SelfServiceDesignVersion"/> data to be retrieved as part of the query.
        /// </summary>
        [Parameter(Mandatory = false, Position = 3, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public SelfServiceDesignVersionQuery? PreparedVersion { get; set; }

        /// <summary>
        /// Includes a nested <see cref="TranslationQuery"/> in the <see cref="SelfServiceDesignQuery"/>, allowing related <see cref="Translation"/> data to be retrieved as part of the query.
        /// </summary>
        [Parameter(Mandatory = false, Position = 4, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public TranslationQuery? Translations { get; set; }

        /// <summary>
        /// Executes the cmdlet processing logic.<br/>
        /// Builds a <see cref="SelfServiceDesignQuery"/> based on the provided parameters and writes the configured query object to the pipeline.<br/>
        /// </summary>
        protected override void OnProcessRecord()
        {
            SelfServiceDesignQuery query = new();

            if (Account is not null && MyInvocation.BoundParameters.ContainsKey(nameof(Account)))
                query.SelectAccount(Account);

            if (ActiveVersion is not null && MyInvocation.BoundParameters.ContainsKey(nameof(ActiveVersion)))
                query.SelectActiveVersion(ActiveVersion);

            if (PreparedVersion is not null && MyInvocation.BoundParameters.ContainsKey(nameof(PreparedVersion)))
                query.SelectPreparedVersion(PreparedVersion);

            if (Translations is not null && MyInvocation.BoundParameters.ContainsKey(nameof(Translations)))
                query.SelectTranslations(Translations);

            query.Select(Properties);
            WriteObject(query);
        }
    }
}
