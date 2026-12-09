using System;
using System.Management.Automation;

namespace Works4me.Xurrent.GraphQL.PowerShell.Commands
{
    /// <summary>
    /// Creates a new <see cref="SelfServiceDesignVersionQuery"/> object for building Xurrent <see cref="SelfServiceDesignVersion"/> queries.<br/>
    /// This cmdlet is used to define related objects to include when querying <see cref="SelfServiceDesignVersion"/> data through the Xurrent GraphQL API.<br/>
    /// </summary>
    [Cmdlet(VerbsCommon.New, "XurrentSelfServiceDesignVersionQuery")]
    [OutputType(typeof(SelfServiceDesignVersionQuery))]
    public class NewXurrentSelfServiceDesignVersionQuery : XurrentCmdletBase
    {
        /// <summary>
        /// Specifies the <see cref="SelfServiceDesignVersion"/> fields to include in the query result.<br/>
        /// This parameter is mandatory and determines which <see cref="SelfServiceDesignVersion"/> data is returned from the Xurrent GraphQL API.<br/>
        /// </summary>
        [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public SelfServiceDesignVersionField[] Properties { get; set; } = Array.Empty<SelfServiceDesignVersionField>();

        /// <summary>
        /// Includes a nested <see cref="PersonQuery"/> in the <see cref="SelfServiceDesignVersionQuery"/>, allowing related <see cref="Person"/> data to be retrieved as part of the query.
        /// </summary>
        [Parameter(Mandatory = false, Position = 1, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public PersonQuery? ActivatedBy { get; set; }

        /// <summary>
        /// Executes the cmdlet processing logic.<br/>
        /// Builds a <see cref="SelfServiceDesignVersionQuery"/> based on the provided parameters and writes the configured query object to the pipeline.<br/>
        /// </summary>
        protected override void OnProcessRecord()
        {
            SelfServiceDesignVersionQuery query = new();

            if (ActivatedBy is not null && MyInvocation.BoundParameters.ContainsKey(nameof(ActivatedBy)))
                query.SelectActivatedBy(ActivatedBy);

            query.Select(Properties);
            WriteObject(query);
        }
    }
}
