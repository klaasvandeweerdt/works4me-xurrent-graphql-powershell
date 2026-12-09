using System;
using System.Management.Automation;
using Works4me.Xurrent.GraphQL.Mutations;
using Works4me.Xurrent.GraphQL.PowerShell.Client;

namespace Works4me.Xurrent.GraphQL.PowerShell.Commands
{
    /// <summary>
    /// Updates an existing <see cref="AccountDesign"/> through the Xurrent GraphQL API.<br/>
    /// This cmdlet constructs a <see cref="AccountDesignUpdateInput"/> from the provided parameters, executes the operation, and returns a <see cref="AccountDesignUpdatePayload"/> describing the result.<br/>
    /// </summary>
    [Cmdlet(VerbsCommon.Set, "XurrentAccountDesign")]
    [OutputType(typeof(AccountDesignUpdatePayload))]
    public class SetXurrentAccountDesign : XurrentCmdletBase
    {
        /// <summary>
        /// A unique identifier for the client performing the mutation.
        /// </summary>
        [Parameter(Mandatory = false, Position = 0, ValueFromPipelineByPropertyName = true)]
        public string? ClientMutationId { get; set; }

        /// <summary>
        /// Identifier of the color palette that the reports and dashboards of the account use, unless a dashboard selects a color palette of its own.
        /// </summary>
        [Parameter(Mandatory = false, Position = 1, ValueFromPipelineByPropertyName = true)]
        public string? ColorPaletteId { get; set; }

        /// <summary>
        /// The description that is displayed when this account can be selected for a new request.
        /// </summary>
        [Parameter(Mandatory = false, Position = 2, ValueFromPipelineByPropertyName = true)]
        public string? Description { get; set; }

        /// <summary>
        /// The hyperlink to the image file for the favicon of the account. This may be a 'data URL'.
        /// </summary>
        [Parameter(Mandatory = false, Position = 3, ValueFromPipelineByPropertyName = true)]
        public Uri? FaviconUri { get; set; }

        /// <summary>
        /// The hyperlink to the image file for the logo of the account. This may be a 'data URL'.
        /// </summary>
        [Parameter(Mandatory = false, Position = 4, ValueFromPipelineByPropertyName = true)]
        public Uri? LogoUri { get; set; }

        /// <summary>
        /// The hyperlink to the image file for the record. This may be a 'data URL', allowing the image to be supplied directly without requiring a separate upload first.
        /// </summary>
        [Parameter(Mandatory = false, Position = 5, ValueFromPipelineByPropertyName = true)]
        public Uri? PictureUri { get; set; }

        /// <summary>
        /// Background color of the sign-in page, as a hex color such as #7800d3. Applied only on domains the account owns.
        /// </summary>
        [Parameter(Mandatory = false, Position = 6, ValueFromPipelineByPropertyName = true)]
        public string? SignInBackgroundColor { get; set; }

        /// <summary>
        /// Button color of the sign-in page, as a hex color. Applied only on domains the account owns.
        /// </summary>
        [Parameter(Mandatory = false, Position = 7, ValueFromPipelineByPropertyName = true)]
        public string? SignInButtonColor { get; set; }

        /// <summary>
        /// Button text color of the sign-in page, as a hex color. Applied only on domains the account owns.
        /// </summary>
        [Parameter(Mandatory = false, Position = 8, ValueFromPipelineByPropertyName = true)]
        public string? SignInButtonTextColor { get; set; }

        /// <summary>
        /// Footer text color of the sign-in page, as a hex color. Applied only on domains the account owns.
        /// </summary>
        [Parameter(Mandatory = false, Position = 9, ValueFromPipelineByPropertyName = true)]
        public string? SignInFooterTextColor { get; set; }

        /// <summary>
        /// The title that is displayed when this account can be selected for a new request.
        /// </summary>
        [Parameter(Mandatory = false, Position = 10, ValueFromPipelineByPropertyName = true)]
        public string? Title { get; set; }

        /// <summary>
        /// The link target of the logo on the sign-in page.
        /// </summary>
        [Parameter(Mandatory = false, Position = 11, ValueFromPipelineByPropertyName = true)]
        public Uri? WebsiteUrl { get; set; }

        /// <summary>
        /// Specifies the <see cref="AccountDesignQuery"/> that defines which fields of the <see cref="AccountDesignUpdatePayload"/> are returned by the mutation.<br/>
        /// If omitted, a default selection is used.<br/>
        /// </summary>
        [Parameter(Mandatory = false, Position = 12, ValueFromPipelineByPropertyName = true)]
        public AccountDesignQuery ResponseQuery { get; set; } = new();

        /// <summary>
        /// Specifies the <see cref="XurrentPowerShellClient"/> instance to use for execution.<br/>
        /// If omitted, the first created client instance or active connection will be used.<br/>
        /// </summary>
        [Parameter(Mandatory = false, Position = 13, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public XurrentPowerShellClient? Client { get; set; }

        /// <summary>
        /// Executes the mutation by constructing a <see cref="AccountDesignUpdateInput"/> from the bound parameters, submitting it with the provided or default client, and writing the resulting <see cref="AccountDesignUpdatePayload"/> to the pipeline.<br/>
        /// Throws a terminating error if the request fails.<br/>
        /// </summary>
        protected override void OnProcessRecord()
        {
            AccountDesignUpdateInput input = new();

            if (MyInvocation.BoundParameters.ContainsKey(nameof(ClientMutationId)))
                input.ClientMutationId = ClientMutationId;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(ColorPaletteId)))
                input.ColorPaletteId = ColorPaletteId;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(Description)))
                input.Description = Description;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(FaviconUri)))
                input.FaviconUri = FaviconUri;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(LogoUri)))
                input.LogoUri = LogoUri;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(PictureUri)))
                input.PictureUri = PictureUri;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(SignInBackgroundColor)))
                input.SignInBackgroundColor = SignInBackgroundColor;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(SignInButtonColor)))
                input.SignInButtonColor = SignInButtonColor;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(SignInButtonTextColor)))
                input.SignInButtonTextColor = SignInButtonTextColor;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(SignInFooterTextColor)))
                input.SignInFooterTextColor = SignInFooterTextColor;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(Title)))
                input.Title = Title;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(WebsiteUrl)))
                input.WebsiteUrl = WebsiteUrl;

            try
            {
                XurrentPowerShellClient client = Client ?? XurrentPowerShellClientManager.GetClient();
                AccountDesignUpdatePayload result = client.Client.MutationAsync(input, ResponseQuery).GetAwaiter().GetResult();
                WriteObject(result, false);
            }
            catch (XurrentException ex)
            {
                ThrowTerminatingError(new ErrorRecord(ex, nameof(SetXurrentAccountDesign), ErrorCategory.NotSpecified, this));
            }
            catch (Exception ex)
            {
                ThrowTerminatingError(new ErrorRecord(ex, nameof(SetXurrentAccountDesign), ErrorCategory.NotSpecified, this));
            }
        }
    }
}
