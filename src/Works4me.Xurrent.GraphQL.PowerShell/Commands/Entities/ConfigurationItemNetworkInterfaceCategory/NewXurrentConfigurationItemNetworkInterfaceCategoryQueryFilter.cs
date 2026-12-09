using System.Management.Automation;
using Works4me.Xurrent.GraphQL.PowerShell.Filters;

namespace Works4me.Xurrent.GraphQL.PowerShell.Commands
{
    /// <summary>
    /// Creates a new filter object for building Xurrent <see cref="ConfigurationItemNetworkInterfaceCategory"/> queries.<br/>
    /// This cmdlet is used to define filter conditions that can be applied when querying <see cref="ConfigurationItemNetworkInterfaceCategory"/> data through the Xurrent GraphQL API.<br/>
    /// </summary>
    [Cmdlet(VerbsCommon.New, "XurrentConfigurationItemNetworkInterfaceCategoryQueryFilter", DefaultParameterSetName = "None")]
    [OutputType(typeof(QueryFilter<CiNetworkInterfaceCategoryFilterField>))]
    public class NewXurrentConfigurationItemNetworkInterfaceCategoryQueryFilter : XurrentQueryFilterCmdletBase<CiNetworkInterfaceCategoryFilterField>
    {
    }
}
